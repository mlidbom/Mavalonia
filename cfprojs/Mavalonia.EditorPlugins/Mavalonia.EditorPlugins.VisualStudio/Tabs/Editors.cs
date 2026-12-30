using System.Windows.Media;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.VisualStudio.Appearance;
using Mavalonia.EditorPlugins.VisualStudio.EditorProcess;
using Mavalonia.EditorPlugins.VisualStudio.Shortcuts;
using Mavalonia.EditorPlugins.VisualStudio.Spelling;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Threading;
using Task = System.Threading.Tasks.Task;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>The editors in all the tabs of Visual Studio, which one process shows.</summary>
sealed class Editors : IDisposable
{
   static readonly TimeSpan LongEnoughToTryAgain = TimeSpan.FromSeconds(10);

   readonly JoinableTaskFactory _joinableTaskFactory;
   readonly TextEditorAppearance _appearance;
   readonly KeyBindings _keyBindings;
   readonly Dictionary<int, MarkdownTab> _tabs = [];
   int? _maxLineLength;

   ///<summary>Null until the settings are read. Until then, the process has the limit that an editor has when nothing is said.</summary>
   MessageFromIde.MaxDiffLines? _maxDiffLines;

   RunningEditorProcess? _process;
   int _lastNumber;

   internal Editors(JoinableTaskFactory joinableTaskFactory, TextEditorAppearance appearance, SpellChecker spellChecker)
   {
      _joinableTaskFactory = joinableTaskFactory;
      _appearance = appearance;
      _keyBindings = new KeyBindings(Send);
      _appearance.Changed += TellTheAppearance;
      SpellChecker = spellChecker;
      SpellChecker.Changed += NotifyDictionariesChanged;
   }

   public void Dispose()
   {
      SpellChecker.Changed -= NotifyDictionariesChanged;
      _appearance.Changed -= TellTheAppearance;
      _process?.End();
      _process = null;
   }

   internal SpellChecker SpellChecker { get; }

   ///<summary>On whatever thread the spell checker says so.</summary>
   void NotifyDictionariesChanged() => _joinableTaskFactory.RunAsync(async () =>
   {
      await _joinableTaskFactory.SwitchToMainThreadAsync();
      foreach(var tab in _tabs.Values) tab.NotifyDictionariesChanged();
   }).FileAndForget("mavalonia/spelling/changed");

   ///<summary>That of the text editors, which the editors have too.</summary>
   internal Color Background => _appearance.Background;

   ///<summary>About how many characters long a line of text may be in the rendered view of every editor. Null when there is no limit.</summary>
   internal int? MaxLineLength
   {
      get => _maxLineLength;
      set
      {
         if(value == _maxLineLength) return;

         _maxLineLength = value;
         TellTheMaxLineLength();
      }
   }

   ///<summary>As many lines as a diff that is shown side by side is high at most, in every editor: one with more is scrolled. Null when there is no limit.</summary>
   internal int? MaxDiffLines
   {
      set
      {
         var limit = new MessageFromIde.MaxDiffLines(value);
         if(limit == _maxDiffLines) return;

         _maxDiffLines = limit;
         TellTheMaxDiffLines();
      }
   }

   ///<returns>The number of the editor, by which it and the process tell each other of it.</returns>
   internal int Add(MarkdownTab tab)
   {
      StartAProcessIfThereIsNone();
      var number = ++_lastNumber;
      _tabs.Add(number, tab);
      return number;
   }

   internal void Remove(int number)
   {
      if(_tabs.Remove(number)) Send(new MessageFromIde.Close(number));
   }

   internal void Send(MessageFromIde message) => _process?.Send(message);

   ///<summary>It shows the editors of the tabs that there are, whose process has ended.</summary>
   internal void StartAProcessIfThereIsNone()
   {
      if(_process is not null) return;

      StartAProcess();
      foreach(var tab in _tabs.Values) tab.OpenAgain();
   }

   void StartAProcess()
   {
      var process = _process = new RunningEditorProcess(RunningEditorProcess.Program, errors => ActivityLog.LogError("Mavalonia's editor process", errors));
      process.ServeAsync().FileAndForget("mavalonia/editorprocess/serve");
      TellTheAppearance();
      TellTheMaxLineLength();
      TellTheMaxDiffLines();
      _keyBindings.TellTheFirstStrokes();
      _joinableTaskFactory.RunAsync(() => TakeInAllAsync(process)).FileAndForget("mavalonia/editorprocess/receive");
   }

   void TellTheAppearance()
   {
      Send(_appearance.Current);
      foreach(var tab in _tabs.Values) tab.ShowTheBackground();
   }

   void TellTheMaxLineLength() => Send(new MessageFromIde.MaxLineLength(_maxLineLength));

   void TellTheMaxDiffLines()
   {
      if(_maxDiffLines is {} limit) Send(limit);
   }

   ///<summary>
   /// Takes in what the process tells, in order. Each message waits until Visual Studio has done what the one before it is for:<br/>
   /// Ctrl+S is to save what was typed before it, and Ctrl+Z not to undo what was typed after it.
   ///</summary>
   async Task TakeInAllAsync(RunningEditorProcess process)
   {
      try
      {
         while(await process.ReceiveAsync() is {} message)
         {
            await _joinableTaskFactory.SwitchToMainThreadAsync();
            if(_tabs.TryGetValue(message.Editor, out var tab)) tab.TakeIn(message, _keyBindings);
         }
      }
      finally
      {
         await _joinableTaskFactory.SwitchToMainThreadAsync();
         process.End();
         if(process == _process) Ended(process);
      }
   }

   ///<summary>The text is Visual Studio's, so all that is lost is what was typed in the last moment, and where the caret was. A process that ended soon may do so again, so then the user decides.</summary>
   void Ended(RunningEditorProcess process)
   {
      _process = null;
      if(process.Age > LongEnoughToTryAgain) StartAProcessIfThereIsNone();
      else
         foreach(var tab in _tabs.Values)
            tab.ShowThatTheProcessEnded();
   }
}
