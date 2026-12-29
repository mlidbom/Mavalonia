using System.IO;
using Mavalonia.EditorPlugins.VisualStudio.ReSharperSettings;

namespace Mavalonia.EditorPlugins.VisualStudio.Spelling;

///<summary>
/// The words that the user has added to the dictionary for a solution, whether in Visual Studio, by ReSharper or in Rider: they're in the files that ReSharper keeps its settings in.<br/>
/// It follows the files as they change, until it's disposed.
///</summary>
sealed class AddedWords : IDisposable
{
   ///<summary>The settings of ReSharper that hold for all solutions of the user.</summary>
   static readonly string GlobalSettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JetBrains", "Shared", "vAny", "GlobalSettingsStorage.DotSettings");

   readonly SettingsFile _target;
   readonly IReadOnlyList<SettingsFile> _files;
   readonly Action _onChanged;
   readonly Action<string> _logWarning;
   readonly SettingsFolderWatcher _watcher;

   ///<summary>Held while the files are read, so that what was read last is what this has.</summary>
   readonly object _lock = new();

   volatile bool _isDisposed;
   volatile HashSet<string> _words = [];

   ///<param name="target">The file that words are added to.</param>
   ///<param name="others">The other files with words of the user.</param>
   ///<param name="onChanged">To be done when there are other words than before, on any thread.</param>
   ///<param name="logWarning">Logs why files can't be read or followed, on any thread. While they can't be read, the words stay those that were read last.</param>
   AddedWords(SettingsFile target, IEnumerable<SettingsFile> others, Action onChanged, Action<string> logWarning)
   {
      _target = target;
      _files = [target, ..others];
      _onChanged = onChanged;
      _logWarning = logWarning;
      _watcher = new SettingsFolderWatcher(Read, logWarning);
      Read();
   }

   ///<summary>Those of <paramref name="solutionFile"/>, such as <c>C:\Dev\Sample\Sample.slnx</c>. New ones go to the file beside it that the team shares, as ReSharper calls that.</summary>
   internal static AddedWords ForSolution(string solutionFile, Action onChanged, Action<string> logWarning) =>
      new(new SettingsFile($"{solutionFile}.DotSettings"), [new SettingsFile($"{solutionFile}.DotSettings.user"), new SettingsFile(GlobalSettingsPath)], onChanged, logWarning);

   ///<summary>Those for files that are opened without a solution. New ones go to <paramref name="file"/>.</summary>
   internal static AddedWords ForNoSolution(string file, Action onChanged, Action<string> logWarning) => new(new SettingsFile(file), [new SettingsFile(GlobalSettingsPath)], onChanged, logWarning);

   public void Dispose()
   {
      _isDisposed = true;
      _watcher.Dispose();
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
         if(!TryReadNewWords()) return;
      }
      catch(Exception unreadable) when(unreadable is IOException or UnauthorizedAccessException or System.Xml.XmlException) // Others write the files, and a person may.
      {
         _logWarning($"The words that were added to the dictionary can't be read: {unreadable.Message}");
         return;
      }

      _onChanged();
   }

   ///<summary>False when the words are the same as before, and once this is disposed.</summary>
   ///<remarks>Each file is watched before it's read, so that no change is missed.</remarks>
   bool TryReadNewWords()
   {
      _watcher.Watch(_files);
      _watcher.Watch(_files.SelectMany(it => it.GetSelfAndIncludedFiles()));
      lock(_lock)
      {
         var words = new HashSet<string>(_files.SelectMany(it => it.ReadWords()), StringComparer.OrdinalIgnoreCase);
         if(_isDisposed || words.SetEquals(_words)) return false;

         _words = words;
         return true;
      }
   }
}
