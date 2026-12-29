using System.ComponentModel;
using System.IO;
using System.Threading;

namespace Mavalonia.EditorPlugins.VisualStudio.ReSharperSettings;

///<summary>Notices when a <see cref="SettingsFile"/> changes in the folders that it's to watch, until it's disposed.</summary>
sealed class SettingsFolderWatcher : IDisposable
{
   ///<summary>For what is still being written to be complete, and for several changes at a time to be told as one.</summary>
   static readonly TimeSpan Delay = TimeSpan.FromMilliseconds(300);

   readonly Action<string> _logWarning;
   readonly Timer _timer;
   readonly Dictionary<string, FileSystemWatcher> _watchersByFolder = new(StringComparer.OrdinalIgnoreCase);

   ///<summary>Those that it has logged that they can't be watched. It tries again each time, and logs that once.</summary>
   readonly HashSet<string> _unwatchableFolders = new(StringComparer.OrdinalIgnoreCase);

   ///<summary>Changes are noticed on other threads, also while this is being disposed.</summary>
   readonly object _lock = new();

   bool _isDisposed;

   ///<param name="onChanged">To be done after changes, on any thread. It may still be done once just after this is disposed.</param>
   ///<param name="logWarning">Logs that a folder can't be watched, and why, on the thread that calls <see cref="Watch(IEnumerable{SettingsFile})"/>.</param>
   internal SettingsFolderWatcher(Action onChanged, Action<string> logWarning)
   {
      _logWarning = logWarning;
      _timer = new Timer(_ => onChanged());
   }

   public void Dispose()
   {
      lock(_lock)
      {
         _isDisposed = true;
         _timer.Dispose();
         foreach(var watcher in _watchersByFolder.Values) watcher.Dispose();
      }
   }

   ///<summary>Watches the folders of <paramref name="files"/> too, those that there are. One that can't be watched, as may be on a share, is only logged.</summary>
   internal void Watch(IEnumerable<SettingsFile> files)
   {
      foreach(var folder in files.Select(it => Path.GetDirectoryName(it.Path)).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists))
         try
         {
            Watch(folder);
         }
         catch(Exception unwatchable) when(unwatchable is IOException or Win32Exception or ArgumentException) // ArgumentException when the folder is gone by now.
         {
            if(IsFirstFailure(folder)) _logWarning($"Changes of the settings in {folder} aren't noticed: {unwatchable.Message}");
         }
   }

   bool IsFirstFailure(string folder)
   {
      lock(_lock) return _unwatchableFolders.Add(folder);
   }

   void Watch(string folder)
   {
      lock(_lock)
      {
         if(_isDisposed || _watchersByFolder.ContainsKey(folder)) return;

         var watcher = new FileSystemWatcher(folder, "*.DotSettings*") { NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size };
         watcher.Changed += StartTimer;
         watcher.Created += StartTimer;
         watcher.Deleted += StartTimer;
         watcher.Renamed += StartTimer;
         try
         {
            watcher.EnableRaisingEvents = true;
         }
         catch
         {
            watcher.Dispose();
            throw;
         }

         _watchersByFolder.Add(folder, watcher);
      }
   }

   void StartTimer(object sender, FileSystemEventArgs change)
   {
      lock(_lock)
         if(!_isDisposed) _timer.Change(Delay, Timeout.InfiniteTimeSpan);
   }
}
