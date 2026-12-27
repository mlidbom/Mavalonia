using Avalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Images;

///<summary>A folder of its own for a Markdown file, with the image <c>shot.png</c> in it, and the same as <c>in here/a shot.png</c>. It's deleted when it's disposed.</summary>
sealed class AFolderWithImages : IDisposable
{
   internal static readonly Size SizeOfTheImages = new(40, 30);

   ///<summary>Orange all over.</summary>
   static readonly byte[] Png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAACgAAAAeCAIAAADRv8uKAAAAKklEQVR42u3NMQ0AAAgDsPn3gU4mA44m/ZudnIhYLBaLxWKxWCwWi//GBQ0QsSpxZbRgAAAAAElFTkSuQmCC");

   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-images-");

   internal AFolderWithImages()
   {
      File.WriteAllBytes(FullPathOf("shot.png"), Png);
      _folder.CreateSubdirectory("in here");
      File.WriteAllBytes(FullPathOf("in here/a shot.png"), Png);
      File.WriteAllText(FullPathOf("text.png"), "This isn't an image.");
      File.WriteAllText(FullPathOf("drawing.svg"), "<svg xmlns='http://www.w3.org/2000/svg' width='10' height='10'><rect width='10' height='10'/></svg>");
   }

   internal string FullPath => _folder.FullName;

   internal string FullPathOf(string path) => Path.GetFullPath(Path.Combine(FullPath, path));

   public void Dispose() => _folder.Delete(recursive: true);
}
