using System.Collections.Concurrent;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>
/// The files of this machine that a markdown file in a folder may include code from: a path that isn't a full one goes on from that folder.<br/>
/// It follows the files that it has been asked for, and tells when any of them changes, until it's disposed.
///</summary>
///<remarks>
/// A file of another machine isn't read, since that may give the machine what it takes to log in as the user, unless the folder is on that machine too.<br/>
/// Nor is a file that isn't text, or is longer than <see cref="LongestFile"/> bytes: that isn't code to be read in a document.
///</remarks>
public sealed class LocalCodeFiles : ICodeFiles, IDisposable
{
   const int LongestFile = 1_000_000;

   ///<summary>A program that writes a file may keep others from reading it meanwhile.</summary>
   static readonly TimeSpan[] WaitsForTheWriter = [TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(200), TimeSpan.FromMilliseconds(500)];

   readonly string _folder;

   ///<summary>The files that have been asked for, by their full paths, whether or not they exist.</summary>
   readonly ConcurrentDictionary<string, bool> _askedFor = new(StringComparer.OrdinalIgnoreCase);

   ///<summary>By the folder that each watches. Null for a folder that doesn't exist, or that isn't the user's to read.</summary>
   readonly ConcurrentDictionary<string, Lazy<FileSystemWatcher?>> _watchers = new(StringComparer.OrdinalIgnoreCase);

   volatile bool _isDisposed;

   ///<param name="folder">The folder that the markdown file is in.</param>
   public LocalCodeFiles(string folder) => _folder = Path.GetFullPath(folder);

   ///<inheritdoc/>
   ///<remarks>A change that is being told of on another thread as this is disposed may still be heard after that.</remarks>
   public event EventHandler? Changed;

   ///<inheritdoc/>
   public Task<string?> TextOf(string path) => Task.Run(() => Read(path));

   async Task<string?> Read(string path)
   {
      if(_isDisposed || FullPathOf(path) is not {} file) return null;

      _askedFor[file] = true;
      Watch(Path.GetDirectoryName(file)!); // Before it's read, so that no change after that is missed.

      foreach(var wait in WaitsForTheWriter)
      {
         try
         {
            return TextIn(file);
         }
         catch(IOException e) when(e is not (FileNotFoundException or DirectoryNotFoundException or PathTooLongException))
         {
            await Task.Delay(wait).ConfigureAwait(false);
         }
         catch(Exception e) when(e is IOException or UnauthorizedAccessException) // There's no such file, or it's a folder, or not the user's to read. Anyone may have written the path.
         {
            return null;
         }
      }

      return null;
   }

   ///<summary>Null when it's on another machine, or a device, such as <c>CON</c>, and when it can't be a path at all. Escapes such as <c>%20</c> are read as in a link.</summary>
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

   static string? TextIn(string file)
   {
      using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
      if(stream.Length > LongestFile) return null;

      using var reader = new StreamReader(stream);
      var text = reader.ReadToEnd();
      return text.Contains('\0', StringComparison.Ordinal) ? null : text;
   }

   void Watch(string folder)
   {
      _ = _watchers.GetOrAdd(folder, it => new Lazy<FileSystemWatcher?>(() => WatcherOf(it))).Value;
      if(_isDisposed) DisposeTheWatchers(); // It was disposed meanwhile.
   }

   FileSystemWatcher? WatcherOf(string folder)
   {
      if(!Directory.Exists(folder)) return null;

      var watcher = new FileSystemWatcher(folder);
      watcher.Changed += TellOf;
      watcher.Created += TellOf;
      watcher.Deleted += TellOf;
      watcher.Renamed += (_, renaming) =>
      {
         if(_askedFor.ContainsKey(renaming.OldFullPath) || _askedFor.ContainsKey(renaming.FullPath)) Tell();
      };
      watcher.Error += (_, _) => Tell(); // There were more changes than it could keep. Any file may have changed.

      try
      {
         watcher.EnableRaisingEvents = true;
         return watcher;
      }
      catch(FileNotFoundException) // What it throws of a folder that the user may not read. Anyone may have written the path.
      {
         watcher.Dispose();
         return null;
      }
   }

   void TellOf(object sender, FileSystemEventArgs change)
   {
      if(_askedFor.ContainsKey(change.FullPath)) Tell();
   }

   void Tell()
   {
      if(!_isDisposed) Changed?.Invoke(this, EventArgs.Empty);
   }

   public void Dispose()
   {
      _isDisposed = true;
      DisposeTheWatchers();
   }

   void DisposeTheWatchers()
   {
      foreach(var folder in _watchers.Keys)
         if(_watchers.TryRemove(folder, out var watcher)) watcher.Value?.Dispose();
   }
}
