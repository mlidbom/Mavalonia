using Avalonia;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>The editors in all the tabs of the IDE.</summary>
sealed class Editors
{
   readonly Action<MessageToIde> _tellTheIde;
   readonly IWindowsOfTheIde _windowsOfTheIde;
   readonly IdeShortcuts _shortcuts = new();
   readonly Dictionary<int, Editor> _editors = [];

   internal Editors(Action<MessageToIde> tellTheIde, IWindowsOfTheIde windowsOfTheIde)
   {
      _tellTheIde = tellTheIde;
      _windowsOfTheIde = windowsOfTheIde;
      LeaveUndoingToTheIde();
   }

   ///<summary>Makes Ctrl+Z and Ctrl+Y keys that the editors don't use, which go to the IDE. Its document has the undo of the text, which its text editor and these share.</summary>
   static void LeaveUndoingToTheIde()
   {
      var keys = Application.Current!.PlatformSettings!.HotkeyConfiguration;
      keys.Undo.Clear();
      keys.Redo.Clear();
   }

   ///<summary>Does what the IDE says. To be called on the UI thread.</summary>
   internal void Handle(MessageFromIde message)
   {
      switch(message)
      {
         case MessageFromIde.Open open: _editors.Add(open.Editor, new Editor(open.Editor, open.Text, _shortcuts, _tellTheIde, _windowsOfTheIde)); break;
         case MessageFromIde.Close close: Close(close.Editor); break;
         case MessageFromIde.ToAnEditor toAnEditor: _editors[toAnEditor.Editor].Handle(toAnEditor); break;
         case MessageFromIde.FirstStrokes firstStrokes: _shortcuts.FirstStrokes = firstStrokes.Strokes; break;
         case MessageFromIde.AwaitSecondStroke await: _shortcuts.AwaitsASecondStroke = await.IsAwaited; break;
         default: throw new ArgumentOutOfRangeException(nameof(message), message, "Nothing handles it.");
      }
   }

   void Close(int number)
   {
      _editors.Remove(number, out var editor);
      editor!.Dispose();
   }
}
