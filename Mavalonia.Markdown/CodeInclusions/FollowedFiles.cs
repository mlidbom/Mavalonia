using System.Collections.Concurrent;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Files whose changes are told of, whether or not they exist, until this is disposed.</summary>
sealed class FollowedFiles : IDisposable
{
   readonly Action _whenChanged;

   ///<summary>By their full paths. The values say nothing.</summary>
   readonly ConcurrentDictionary<string, bool> _files = new(StringComparer.OrdinalIgnoreCase);

   ///<summary>By the folder that each watches. Null for a folder that doesn't exist, or that isn't the user's to read.</summary>
   readonly ConcurrentDictionary<string, Lazy<FileSystemWatcher?>> _watchers = new(StringComparer.OrdinalIgnoreCase);

   volatile bool _isDisposed;

   ///<param name="whenChanged">Done each time that some of the files may have changed, on any thread. It may still be done once right after this is disposed, when a change is being told of then.</param>
   internal FollowedFiles(Action whenChanged) => _whenChanged = whenChanged;

   ///<param name="file">The full path of the file.</param>
   internal void Add(string file)
   {
      _files[file] = true;
      _ = _watchers.GetOrAdd(Path.GetDirectoryName(file)!, it => new Lazy<FileSystemWatcher?>(() => WatcherOf(it))).Value;
      if(_isDisposed) DisposeTheWatchers(); // It was disposed meanwhile.
   }

   FileSystemWatcher? WatcherOf(string folder)
   {
      if(!Directory.Exists(folder)) return null;

      var watcher = new FileSystemWatcher(folder);
      watcher.Changed += TellOf;
      watcher.Created += TellOf;
      watcher.Deleted += TellOf;
      watcher.Renamed += TellOf;
      watcher.Error += (_, _) => Tell(); // There were more changes than it could keep. Any file may have changed.

      try
      {
         watcher.EnableRaisingEvents = true;
         return watcher;
      }
      catch(FileNotFoundException) // What it throws of a folder that the user may not read.
      {
         watcher.Dispose();
         return null;
      }
   }

   void TellOf(object sender, FileSystemEventArgs change)
   {
      if(_files.ContainsKey(change.FullPath)) Tell();
   }

   void TellOf(object sender, RenamedEventArgs renaming)
   {
      if(_files.ContainsKey(renaming.OldFullPath) || _files.ContainsKey(renaming.FullPath)) Tell();
   }

   void Tell()
   {
      if(!_isDisposed) _whenChanged();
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
