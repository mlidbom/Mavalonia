using System.Collections.Concurrent;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Files whose changes are told of, whether or not they exist, until this is disposed. The folder of each has to exist when it's added.</summary>
sealed class FollowedFiles : IDisposable
{
   readonly Action _whenChanged;

   ///<summary>By their full paths. The values say nothing.</summary>
   readonly ConcurrentDictionary<string, bool> _files = new(StringComparer.OrdinalIgnoreCase);

   ///<summary>By the folder that each watches.</summary>
   readonly ConcurrentDictionary<string, FileSystemWatcher> _watchers = new(StringComparer.OrdinalIgnoreCase);

   volatile bool _isDisposed;

   ///<param name="whenChanged">Done each time that some of the files may have changed, on any thread. It may still be done once right after this is disposed, when a change is being told of then.</param>
   internal FollowedFiles(Action whenChanged) => _whenChanged = whenChanged;

   ///<summary>Follows <paramref name="file"/> from now on. It may be added again, such as for its folder to be watched that didn't exist before.</summary>
   ///<param name="file">The full path of the file.</param>
   internal void Add(string file)
   {
      _files[file] = true;
      Watch(Path.GetDirectoryName(file)!);
      if(_isDisposed) DisposeTheWatchers(); // It was disposed meanwhile.
   }

   void Watch(string folder)
   {
      if(_watchers.ContainsKey(folder)) return;

#pragma warning disable CA2000 //review: The dictionary keeps it, and it's disposed as it's taken out of that.
      var watcher = WatcherOf(folder);
#pragma warning restore CA2000
      if(watcher is not null && !_watchers.TryAdd(folder, watcher)) watcher.Dispose(); // Another thread has added one meanwhile.
   }

   ///<summary>Null when there is no such folder, or it isn't the user's to read.</summary>
   FileSystemWatcher? WatcherOf(string folder)
   {
      if(!Directory.Exists(folder)) return null;

      var watcher = new FileSystemWatcher(folder);
      watcher.Changed += TellOf;
      watcher.Created += TellOf;
      watcher.Deleted += TellOf;
      watcher.Renamed += TellOf;
      watcher.Error += (_, _) => TellOfAFailureIn(folder);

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

   ///<summary>The folder is deleted, or more has changed in it than the watcher could keep, so any file in it may have changed. A folder that is made again is watched again, once a file in it is added.</summary>
   ///<remarks>The watcher of a folder that exists is kept, whatever is wrong: were one that can never be watched watched anew each time that this is told of, there would be no end to it.</remarks>
   void TellOfAFailureIn(string folder)
   {
      if(!Directory.Exists(folder)) DisposeTheWatcherOf(folder);
      Tell();
   }

   void DisposeTheWatchers()
   {
      foreach(var folder in _watchers.Keys) DisposeTheWatcherOf(folder);
   }

   void DisposeTheWatcherOf(string folder)
   {
      if(_watchers.TryRemove(folder, out var watcher)) watcher.Dispose();
   }
}
