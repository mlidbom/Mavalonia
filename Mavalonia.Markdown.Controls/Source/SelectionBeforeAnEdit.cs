using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>What was selected in a <see cref="TextArea"/> before an edit, and where its caret was: selects it again when the edit is undone.</summary>
///<remarks>It's in the undo stack of the document, which may outlive the <see cref="TextArea"/>, and doesn't keep it alive. Any <see cref="Selection"/> would, as it has its <see cref="TextArea"/>.</remarks>
sealed class SelectionBeforeAnEdit : IUndoableOperation
{
   readonly WeakReference<TextArea> _textArea;
   readonly TextViewPosition _caret;
   readonly TextViewPosition _start;
   readonly TextViewPosition _end;
   readonly bool _isEmpty;
   readonly bool _isARectangle;

   internal SelectionBeforeAnEdit(TextArea textArea)
   {
      var selection = textArea.Selection;
      _textArea = new WeakReference<TextArea>(textArea);
      _caret = PositionOfTheCaretIn(textArea);
      (_start, _end) = (selection.StartPosition, selection.EndPosition);
      _isEmpty = selection.IsEmpty;
      _isARectangle = selection is RectangleSelection;
   }

   ///<summary>
   /// Where a line wraps, a caret at the end of a row is at the same place in the text as one at the start of the next, and only its <see cref="Caret.Position"/> tells them apart.<br/>
   /// To tell that, the line of the caret has to be laid out. Where it isn't, as in a source view that isn't shown, nobody sees the caret, and it isn't laid out for this at each edit.
   ///</summary>
   static TextViewPosition PositionOfTheCaretIn(TextArea textArea) =>
      textArea.TextView.GetVisualLine(textArea.Caret.Line) is null ? new TextViewPosition(textArea.Caret.Location) : textArea.Caret.Position;

   public void Undo()
   {
      if(!_textArea.TryGetTarget(out var textArea)) return;

      textArea.Caret.Position = _caret;
      textArea.Selection = SelectionIn(textArea);
   }

   ///<summary>The edit is made after this, and moves the caret then.</summary>
   public void Redo() => Undo();

   Selection SelectionIn(TextArea textArea) => _isARectangle ? new RectangleSelection(textArea, _start, _end)
                                               : _isEmpty ? Selection.Create(textArea, 0, 0)
                                               : Selection.Create(textArea, textArea.Document.GetOffset(_start.Location), textArea.Document.GetOffset(_end.Location));
}
