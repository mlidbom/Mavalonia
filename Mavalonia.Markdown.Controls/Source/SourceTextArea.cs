using Avalonia.Input;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>
/// The text that a person edits in a <see cref="SourceTextEditor"/>. It takes Tab and Shift+Tab, to indent, and leaves Tab to the application with any other modifier key held down, such as Ctrl.<br/>
/// An application may show its next tab with Ctrl+Tab. Where it has no use for the key, Avalonia moves the focus.
///</summary>
///<remarks>Any other <see cref="TextArea"/> types a tab, or indents, whatever other modifier key is held down, unless its <see cref="TextEditorOptions.AcceptsTab"/> is false, and then it doesn't indent either.</remarks>
class SourceTextArea : TextArea
{
   internal SourceTextArea() => DocumentChanged += (_, change) => SaveTheSelectionBeforeEachEditOf(change.NewDocument);

   protected override Type StyleKeyOverride => typeof(TextArea);

   //hack: At each edit, TextArea puts its Selection in the undo stack of the document, which keeps the whole editor alive for as long as the document lives. We put a SelectionBeforeAnEdit there instead.
   //   The handler that does it in TextArea is private, but removing one of our own removes that: AvaloniaEdit tells handlers apart by their target alone (WeakEventManagerBase.WeakHandler.Matches).
   //   Should it no longer do so, both are there, and all that is wrong is that editors are kept alive again. A_released_markdown_editor tells. This can go once RestoreCaretAndSelectionUndoAction of AvaloniaEdit doesn't hold a Selection.
   void SaveTheSelectionBeforeEachEditOf(TextDocument? document)
   {
      if(document is null) return;

      TextDocumentWeakEventManager.UpdateStarted.RemoveHandler(document, SaveTheSelection);
      TextDocumentWeakEventManager.UpdateStarted.AddHandler(document, SaveTheSelection);
   }

   void SaveTheSelection(object? sender, EventArgs e) => Document.UndoStack.PushOptional(new SelectionBeforeAnEdit(this));

   protected override void OnKeyDown(KeyEventArgs e)
   {
      if(IsTabForTheApplication(e)) return;

      base.OnKeyDown(e);
   }

   static bool IsTabForTheApplication(KeyEventArgs e) => e is { Key: Key.Tab, KeyModifiers: not (KeyModifiers.None or KeyModifiers.Shift) };
}
