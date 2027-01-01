using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Breaks the line where the caret is, inside the block: what Shift and the Enter key usually do.</summary>
class BreakingTheLine
{
   readonly Caret _caret;

   internal BreakingTheLine(Caret caret) => _caret = caret;

   internal SourceChange Change() => _caret.Block switch
   {
      TableCell => SourceChange.Nothing(_caret), // A cell has a single line.
      CodeBlock and not VisualizedCodeBlock or Paragraph { Text.IsEmpty: false } => Break(),
      _ => new StartingANewBlock(_caret).Change() // Where a line break would not be shown.
   };

   SourceChange Break()
   {
      var newLine = new LineBreaksInside(_caret.Rendered, _caret.Block.Containers).NewLine;
      var inserted = SourceChange.Insert(_caret.Rendered, _caret.Offset, newLine);
      var replacement = new TextReplacement(_caret.EmptyRange, new FormattedText([new FormattedChar('\n', FormattingOfTheLineBreak, newLine)]));

      var change = replacement.ThatLooksRight(tryFirst: inserted) ?? replacement.WithTheBlockMarkerBeforeItEscaped?.ThatLooksRight() ?? replacement.ThatShowsAllTextInOtherFormatting() ?? inserted;
      var withTheCaret = change.WithTheCaretAt(change.After.SkipWhiteSpaceToTheStartOfALine(change.Caret)); // A line shows no spaces at its start.
      return withTheCaret.PutsTheCaretOnALineThatIsShown ? withTheCaret : new StartingANewBlock(_caret).Change();
   }

   ///<summary>Code in a line of text shows a line break as a space. So the code ends before it, and starts again after it.</summary>
   TextFormatting FormattingOfTheLineBreak => _caret.Block is CodeBlock ? _caret.Formatting : _caret.Formatting.Without(TextFormats.Code);
}
