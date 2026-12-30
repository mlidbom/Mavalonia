using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;
using Mavalonia.Markdown.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>The editors in all the tabs of the IDE.</summary>
sealed class Editors
{
   readonly Action<MessageToIde> _tellTheIde;
   readonly IWindowsOfTheIde _windowsOfTheIde;
   readonly WindowSizeStore _windowSizes;
   readonly IdeShortcuts _shortcuts = new();
   readonly Dictionary<int, Editor> _editors = [];
   int? _maxLineLength;
   int? _maxDiffLines = MarkdownEditor.MaxDiffLinesProperty.GetDefaultValue(typeof(MarkdownEditor));

   internal Editors(Action<MessageToIde> tellTheIde, IWindowsOfTheIde windowsOfTheIde, WindowSizeStore windowSizes)
   {
      _tellTheIde = tellTheIde;
      _windowsOfTheIde = windowsOfTheIde;
      _windowSizes = windowSizes;
   }

   ///<summary>Does what the IDE says. To be called on the UI thread.</summary>
   internal void Handle(MessageFromIde message)
   {
      switch(message)
      {
         case MessageFromIde.Open open: _editors.Add(open.Editor, new Editor(open, _shortcuts, _tellTheIde, _windowsOfTheIde, _windowSizes) { MaxLineLength = _maxLineLength, MaxDiffLines = _maxDiffLines }); break;
         case MessageFromIde.Close close: Close(close.Editor); break;
         case MessageFromIde.ToAnEditor toAnEditor: _editors[toAnEditor.Editor].Handle(toAnEditor); break;
         case MessageFromIde.Appearance appearance: EditorAppearance.Set(appearance); break;
         case MessageFromIde.MaxLineLength maxLineLength: LimitTheLinesTo(maxLineLength.Characters); break;
         case MessageFromIde.MaxDiffLines maxDiffLines: LimitTheDiffsTo(maxDiffLines.Lines); break;
         case MessageFromIde.FirstStrokes firstStrokes: _shortcuts.FirstStrokes = firstStrokes.Strokes; break;
         case MessageFromIde.AwaitSecondStroke await: _shortcuts.AwaitsASecondStroke = await.IsAwaited; break;
         default: throw new ArgumentOutOfRangeException(nameof(message), message, "Nothing handles it.");
      }
   }

   void LimitTheLinesTo(int? characters)
   {
      _maxLineLength = characters;
      foreach(var editor in _editors.Values) editor.MaxLineLength = characters;
   }

   void LimitTheDiffsTo(int? lines)
   {
      _maxDiffLines = lines;
      foreach(var editor in _editors.Values) editor.MaxDiffLines = lines;
   }

   void Close(int number)
   {
      _editors.Remove(number, out var editor);
      editor!.Dispose();
   }
}
