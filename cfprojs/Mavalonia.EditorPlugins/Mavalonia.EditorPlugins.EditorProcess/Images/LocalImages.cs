using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Mavalonia.EditorPlugins.EditorProcess.Images;

///<summary>The image files of this machine that a Markdown file in a folder may show: a path that isn't a full one goes on from that folder.</summary>
///<remarks>
/// Anyone may have written the Markdown file, such as an AI, and the address of an image can carry what they know to somebody else as soon as it's loaded. So nothing is loaded from the web,<br/>
/// nor from another machine, which may be given what it takes to log in as the user, unless the folder is on that machine too.<br/>
/// It's used on the UI thread only.
///</remarks>
sealed class LocalImages : IDisposable
{
   const int LargestFile = 50_000_000;

   readonly string _folder;
   readonly List<Bitmap> _loaded = [];
   bool _isDisposed;

   ///<param name="folder">The folder that the Markdown file is in.</param>
   internal LocalImages(string folder) => _folder = Path.GetFullPath(folder);

   ///<summary>The image at <paramref name="path"/>, as the Markdown says it. Null when there is none to show.</summary>
   internal async Task<IImage?> Load(string path)
   {
      if(await Task.Run(() => Read(path)) is not {} image) return null;

      if(_isDisposed)
      {
         image.Dispose();
         return null;
      }

      _loaded.Add(image);
      return image;
   }

   ///<summary>To be done once the images aren't shown any more.</summary>
   public void Dispose()
   {
      _isDisposed = true;
      foreach(var image in _loaded) image.Dispose();
      _loaded.Clear();
   }

   Bitmap? Read(string path)
   {
      if(FullPathOf(path) is not {} file) return null;

      try
      {
         using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
         return stream.Length <= LargestFile ? new Bitmap(stream) : null;
      }
      catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException) // There's no such file, or it's a folder, or not the user's to read, or it's no image that Avalonia can read, such as an SVG. Anyone may have written the path.
      {
         return null;
      }
   }

   //refactor: LocalCodeFiles in Mavalonia.Markdown has the same rule for which files may be read, which can't be used from here. One that both use, such as a LocalImages of
   //   Mavalonia.Markdown.Controls beside it, for all applications that show Markdown files, would be a new part of what the package Mavalonia offers, so it's to be agreed first.
   ///<summary>Null when it's on another machine than this one or that of the folder, or a device, or can't be a path at all. Escapes such as <c>%20</c> are read as in a link.</summary>
   string? FullPathOf(string path)
   {
      try
      {
         var file = Path.GetFullPath(Path.Combine(_folder, Uri.UnescapeDataString(path)));
         var root = Path.GetPathRoot(file)!;
         return IsOfADrive(root) || root.Equals(Path.GetPathRoot(_folder), StringComparison.OrdinalIgnoreCase) ? file : null;
      }
      catch(Exception e) when(e is ArgumentException or PathTooLongException) // It has a zero character, or is too long. Anyone may have written it.
      {
         return null;
      }
   }

   static bool IsOfADrive(string root) => root is [var letter, ':', '\\'] && char.IsAsciiLetter(letter);
}
