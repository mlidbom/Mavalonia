using Mavalonia.EditorPlugins.EditorProcess.Texts;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;

namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<summary>The document that Visual Studio has in a text buffer, with the undo that all its tabs share.</summary>
sealed class TextBufferDocument : IDocument, IDisposable
{
   readonly ITextBuffer _textBuffer;
   readonly ITextUndoHistory _undoHistory;
   readonly IEditorOptions _options;

   internal TextBufferDocument(ITextBuffer textBuffer, string? folder, ITextUndoHistory undoHistory, IEditorOptions options)
   {
      Folder = folder;
      _textBuffer = textBuffer;
      _undoHistory = undoHistory;
      _options = options;
      _textBuffer.Changed += TellOfAnother;
   }

   public void Dispose() => _textBuffer.Changed -= TellOfAnother;

   public string Text => _textBuffer.CurrentSnapshot.GetText();

   ///<summary>That of the first line, or else, in a document of one line, that which Visual Studio itself would write.</summary>
   public string LineBreak => (_textBuffer.CurrentSnapshot.GetLineFromLineNumber(0).GetLineBreakText() is { Length: > 0 } ofTheFirstLine ? ofTheFirstLine : _options.GetOptionValue(DefaultOptions.NewLineCharacterOptionId)) == "\n" ? "\n" : "\r\n";

   public string? Folder { get; }

   public event Action<DocumentChange>? Changed;

   void TellOfAnother(object sender, TextContentChangedEventArgs change)
   {
      if(change.EditTag == this) return;

      var fromTheEnd = change.Changes.Reverse().Select(it => new Replacement(it.OldPosition, it.OldLength, it.NewText)); // So that each is at its offset in the text that those before it have left.
      Changed?.Invoke(new DocumentChange([..fromTheEnd], IsUndo: change.EditTag is IUndoEditTag));
   }

   public bool TryToReplace(IReadOnlyList<Replacement> replacements, UndoStep undoStep)
   {
      using var undoTransaction = _undoHistory.CreateTransaction("Editing Markdown");
      undoTransaction.MergePolicy = new MergingOfUndoSteps(undoStep);
      var areMade = replacements.All(TryToReplace);
      undoTransaction.Complete();
      return areMade;
   }

   bool TryToReplace(Replacement replacement)
   {
      using var edit = _textBuffer.CreateEdit(EditOptions.None, reiteratedVersionNumber: null, editTag: this);
      if(!edit.Replace(replacement.Offset, replacement.RemovedLength, replacement.Inserted)) return false;

      edit.Apply();
      return !edit.Canceled;
   }
}
