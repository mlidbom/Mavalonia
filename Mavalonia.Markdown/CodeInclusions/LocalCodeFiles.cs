namespace Mavalonia.Markdown.CodeInclusions;

///<summary>
/// The files of this machine that a markdown file in a folder may include code from: a path that isn't a full one goes on from that folder.<br/>
/// It follows the files that it has been asked for, and tells when any of them changes, until it's disposed.
///</summary>
///<remarks>
/// A file of another machine isn't read, since that may give the machine what it takes to log in as the user, unless the folder is on that machine too.<br/>
/// Nor is a file that isn't text, or is longer than 1 MB: that isn't code to be read in a document.<br/>
/// A file in a folder that doesn't exist is followed only once it's asked for again after the folder is made.
///</remarks>
public sealed class LocalCodeFiles : ICodeFiles, IDisposable
{
   const int LongestFile = 1_000_000;

   ///<summary>A program that writes a file may keep others from reading it meanwhile.</summary>
   static readonly TimeSpan[] WaitsForTheWriter = [TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(200), TimeSpan.FromMilliseconds(500)];

   readonly string _folder;

   ///<summary>Those that have been asked for.</summary>
   readonly FollowedFiles _followed;

   volatile bool _isDisposed;

   ///<param name="folder">The folder that the markdown file is in.</param>
   public LocalCodeFiles(string folder)
   {
      _folder = Path.GetFullPath(folder);
      _followed = new FollowedFiles(whenChanged: () => Changed?.Invoke(this, EventArgs.Empty));
   }

   ///<inheritdoc/>
   ///<remarks>A change that is being told of on another thread as this is disposed may still be heard after that.</remarks>
   public event EventHandler? Changed;

   ///<inheritdoc/>
   public Task<string?> TextOf(string path) => Task.Run(() => Read(path));

   public void Dispose()
   {
      _isDisposed = true;
      _followed.Dispose();
   }

   async Task<string?> Read(string path)
   {
      if(_isDisposed || FullPathOf(path) is not {} file) return null;

      _followed.Add(file); // Before it's read, so that no change after that is missed.

      for(var time = 0;; time++)
      {
         try
         {
            return TextIn(file);
         }
         catch(IOException e) when(time < WaitsForTheWriter.Length && e is not (FileNotFoundException or DirectoryNotFoundException or PathTooLongException))
         {
            await Task.Delay(WaitsForTheWriter[time]).ConfigureAwait(false);
         }
         catch(Exception e) when(e is IOException or UnauthorizedAccessException) // There's no such file, or it's a folder, or not the user's to read, or its writer isn't done yet. Anyone may have written the path.
         {
            return null;
         }
      }
   }

   ///<summary>Null when it's on another machine, or a device, such as <c>CON</c>, or is a drive itself, and when it can't be a path at all. Escapes such as <c>%20</c> are read as in a link.</summary>
   string? FullPathOf(string path)
   {
      try
      {
         var file = Path.GetFullPath(Path.Combine(_folder, Uri.UnescapeDataString(path)));
         var root = Path.GetPathRoot(file)!;
         var isOfThisMachineOrThatOfTheFolder = IsOfADrive(root) || root.Equals(Path.GetPathRoot(_folder), StringComparison.OrdinalIgnoreCase);
         return isOfThisMachineOrThatOfTheFolder && Path.GetDirectoryName(file) is not null ? file : null;
      }
      catch(Exception e) when(e is ArgumentException or PathTooLongException) // It has a zero character, or is too long. Anyone may have written it.
      {
         return null;
      }
   }

   static bool IsOfADrive(string root) => root is [var letter, ':', '\\'] && char.IsAsciiLetter(letter);

   ///<summary>Null when the file isn't text, or is too long.</summary>
   static string? TextIn(string file)
   {
      using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
      if(stream.Length > LongestFile) return null;

      using var reader = new StreamReader(stream);
      var text = reader.ReadToEnd();
      return text.Contains('\0', StringComparison.Ordinal) ? null : text;
   }
}
