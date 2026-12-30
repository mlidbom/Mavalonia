using Avalonia;
using AvaloniaEdit;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Source;

static class TextEditorEX
{
   extension(TextEditor @this)
   {
      ///<summary>Where the caret is, from the corner of the <see cref="TextArea.TextView"/>.</summary>
      internal Rect CaretRectangle => @this.TextArea.Caret.CalculateCaretRectangle().Translate(-@this.TextArea.TextView.ScrollOffset);

      ///<summary>What is selected, and the caret's end of it.</summary>
      internal TextSelection TextSelection
      {
         get
         {
            if(@this.SelectionLength == 0) return TextSelection.CaretAt(@this.CaretOffset);

            var (start, end) = (@this.SelectionStart, @this.SelectionStart + @this.SelectionLength);
            return new TextSelection(Anchor: @this.CaretOffset == start ? end : start, @this.CaretOffset);
         }
         set
         {
            @this.TextArea.Selection = Selection.Create(@this.TextArea, value.Anchor, value.Caret);
            @this.TextArea.Caret.Offset = value.Caret;
         }
      }

      ///<summary>Scrolls as little as it takes for the lines of <paramref name="range"/> to be seen.</summary>
      internal void BringIntoView(SourceRange range)
      {
         var view = @this.TextArea.TextView;
         var top = view.GetVisualPosition(new TextViewPosition(@this.Document.GetLocation(range.Start)), VisualYPosition.LineTop);
         var bottom = view.GetVisualPosition(new TextViewPosition(@this.Document.GetLocation(range.End)), VisualYPosition.LineBottom);
         view.MakeVisible(new Rect(0, top.Y, 1, bottom.Y - top.Y));
      }
   }
}
