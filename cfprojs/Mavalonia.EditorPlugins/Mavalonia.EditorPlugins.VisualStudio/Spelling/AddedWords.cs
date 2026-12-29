using System.IO;
using System.Threading;
using Mavalonia.EditorPlugins.VisualStudio.ReSharperSettings;

namespace Mavalonia.EditorPlugins.VisualStudio.Spelling;

///<summary>
/// The words that the user has added to the dictionary for a solution, whether in Visual Studio, by ReSharper or in Rider: they're in the files that ReSharper keeps its settings in.<br/>
/// It follows the files as they change, until it's disposed.
///</summary>
sealed class AddedWords : IDisposable
{
   ///<summary>For what is still being written to be complete, and for several changes at a time to be read as one.</summary>
   static readonly TimeSpan BeforeAChangeIsRead = TimeSpan.FromMilliseconds(300);

   ///<summary>The settings of ReSharper that hold for all solutions of the user.</summary>
   static readonly string FileForAllSolutions = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JetBrains", "Shared", "vAny", "GlobalSettingsStorage.DotSettings");

   readonly SettingsFile _target;
   readonly IReadOnlyList<SettingsFile> _files;
   readonly Action _whenChanged;
   readonly Action<Exception> _whenUnreadable;
   readonly Timer _reading;
   readonly List<FileSystemWatcher> _watchers = [];
   volatile HashSet<string> _words = [];

   ///<param name="target">The file that words are added to.</param>
   ///<param name="others">The other files with words of the user.</param>
   ///<param name="whenChanged">To be done when there are other words than before, on any thread.</param>
   ///<param name="whenUnreadable">To be told why the files can't be read, on any thread. The words stay those that were read last.</param>
   AddedWords(SettingsFile target, IEnumerable<SettingsFile> others, Action whenChanged, Action<Exception> whenUnreadable)
   {
      _target = target;
      _files = [target, ..others];
      _whenChanged = whenChanged;
      _whenUnreadable = whenUnreadable;
      _reading = new Timer(_ => Read());
      Read();
   }

   ///<summary>Those of <paramref name="solutionFile"/>, such as <c>C:\Dev\Sample\Sample.slnx</c>. New ones go to the file beside it that the team shares, as ReSharper calls that.</summary>
   internal static AddedWords OfSolution(string solutionFile, Action whenChanged, Action<Exception> whenUnreadable) =>
      new(new SettingsFile($"{solutionFile}.DotSettings"), [new SettingsFile($"{solutionFile}.DotSettings.user"), new SettingsFile(FileForAllSolutions)], whenChanged, whenUnreadable);

   ///<summary>Those for files that are opened without a solution. New ones go to <paramref name="file"/>.</summary>
   internal static AddedWords WithoutASolution(string file, Action whenChanged, Action<Exception> whenUnreadable) => new(new SettingsFile(file), [new SettingsFile(FileForAllSolutions)], whenChanged, whenUnreadable);

   public void Dispose()
   {
      _reading.Dispose();
      foreach(var watcher in _watchers) watcher.Dispose();
   }

   ///<summary>Whether the user has added it, in capitals or not.</summary>
   internal bool Contains(string word) => _words.Contains(word);

   ///<summary>Adds <paramref name="word"/>, as Rider does: a word that only starts with a capital in lower case, so that it's right in both.</summary>
   internal void Add(string word)
   {
      Directory.CreateDirectory(Path.GetDirectoryName(_target.Path)!);
      _target.AddWord(word.Skip(1).Any(char.IsUpper) ? word : char.ToLowerInvariant(word[0]) + word[1..]);
      Read();
   }

   void Read()
   {
      try
      {
         var files = _files.SelectMany(it => it.WithTheIncluded()).ToList();
         Watch(files.Select(it => Path.GetDirectoryName(it.Path)!).Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists));
         var words = new HashSet<string>(_files.SelectMany(it => it.ReadWords()), StringComparer.OrdinalIgnoreCase);
         if(words.SetEquals(_words)) return;

         _words = words;
      }
      catch(Exception unreadable) when(unreadable is IOException or UnauthorizedAccessException or System.Xml.XmlException) // Others write the files, and a person may.
      {
         _whenUnreadable(unreadable);
         return;
      }

      _whenChanged();
   }

   void Watch(IEnumerable<string> folders)
   {
      lock(_watchers)
         foreach(var folder in folders.Where(it => _watchers.All(watcher => !string.Equals(watcher.Path, it, StringComparison.OrdinalIgnoreCase))).ToList())
         {
            var watcher = new FileSystemWatcher(folder, "*.DotSettings*") { NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size };
            watcher.Changed += ReadSoon;
            watcher.Created += ReadSoon;
            watcher.Deleted += ReadSoon;
            watcher.Renamed += ReadSoon;
            watcher.EnableRaisingEvents = true;
            _watchers.Add(watcher);
         }
   }

   void ReadSoon(object sender, FileSystemEventArgs change) => _reading.Change(BeforeAChangeIsRead, Timeout.InfiniteTimeSpan);
}
