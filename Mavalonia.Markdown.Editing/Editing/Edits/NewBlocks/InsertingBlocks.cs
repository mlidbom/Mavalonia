using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Inserts blocks where the caret is in a paragraph or a heading. The text before and after the caret become blocks of their own.</summary>
class InsertingBlocks
{
   readonly Caret _caret;
   readonly string _markdown;

   internal InsertingBlocks(Caret caret, string markdown)
   {
      _caret = caret;
      _markdown = markdown;
   }

   RenderedMarkdown Rendered => _caret.Rendered;
   RenderedBlock Block => _caret.Block;
   LineBreaksInside LineBreaks => new(Rendered, Block.Containers);

   ///<summary>Inserts the blocks, and puts the caret at the end of them.</summary>
   internal SourceChange WithTheCaretAtTheirEnd() => Insert(upToTheCaret: LinesOfTheBlocks, SeparatorFromTextAfter);

   ///<summary>Inserts the blocks, which end with a table, and puts the caret in the first cell of that. Where the table is no table, such as after a comment that isn't ended, the caret is at their end.</summary>
   internal SourceChange WithCaretInFirstCell()
   {
      var insertion = WithTheCaretAtTheirEnd();
      return insertion.After.PositionAt(insertion.Caret).Block is TableCell { Table.FirstCell: var firstCell }
                ? insertion.WithTheCaretAt(RenderedPosition.AtTheStartOf(firstCell).Offset)
                : insertion;
   }

   ///<summary>Inserts the blocks, and puts the caret after them: in what was the text after the caret, or else in an empty paragraph.</summary>
   internal SourceChange WithTheCaretAfterThem()
   {
      var insertion = Insert(upToTheCaret: LinesOfTheBlocks + LineBreaks.BetweenParagraphs, _caret.IsAtTheEndOfItsBlock ? SeparatorFromNext : "");
      if(insertion.PutsTheCaretOnALineThatIsShown) return insertion;

      // One of the blank lines that were there is now the empty last line of the blocks, so that the empty paragraph after them is a line further on.
      var endOfTheBlocks = insertion.After.PositionAt(insertion.Caret);
      return insertion.WithTheCaretAt(PositionByNumbers.AtTheStartOf(insertion.After.NumberOf(endOfTheBlocks.Block) + 1));
   }

   SourceChange Insert(string upToTheCaret, string afterTheCaret)
   {
      var insertion = InsertRightThere(upToTheCaret, afterTheCaret);
      return HasExpectedText(insertion) || InsertAfterABlankLine(upToTheCaret, afterTheCaret) is not {} separated || !HasExpectedText(separated) ? insertion : separated;
   }

   ///<summary>Right under another block, a table may be read as something else: as more rows of the table there, or, first in a list item, as text. Null when there is no block on the line before.</summary>
   SourceChange? InsertAfterABlankLine(string upToTheCaret, string afterTheCaret)
   {
      if(Rendered.BlockOnTheLineBefore(Block) is not {} previous) return null;

      var blankLine = SourceChange.Insert(Rendered, previous.Source.End, new LineBreaksInside(Rendered, Block.Containers.SharedWith(previous.Containers)).BlankLine);
      var caret = new Caret(blankLine.After, blankLine.Move(_caret.Offset));
      return blankLine.FollowedBy(new InsertingBlocks(caret, _markdown).InsertRightThere(upToTheCaret, afterTheCaret));
   }

   SourceChange InsertRightThere(string upToTheCaret, string afterTheCaret) => _caret switch
   {
      { Block: Heading { Text.IsEmpty: true } heading } => Replace(heading.Marks, upToTheCaret, afterTheCaret),
      { Block: TaskParagraph { Text.IsEmpty: true } task } when !StartsWithAParagraph => Replace(task.Marks, upToTheCaret, afterTheCaret),
      { Block.Text.IsEmpty: true } => Replace(SourceRange.EmptyAt(_caret.Offset), upToTheCaret, afterTheCaret),
      { Block: Heading heading, IsAtTheStartOfItsBlock: true } => InsertBefore(heading, upToTheCaret, afterTheCaret),
      { Block: Heading heading, IsAtTheEndOfItsBlock: true } => Replace(SourceRange.EmptyAt(heading.Source.End), LineBreaks.BetweenParagraphs + upToTheCaret, afterTheCaret),
      _ => InsertIntoTheText(upToTheCaret, afterTheCaret)
   };

   ///<summary>Whether the first of the blocks is text that a task may have.</summary>
   bool StartsWithAParagraph => RenderedMarkdown.Of(_markdown).Blocks is [Paragraph { Containers.Count: 0 }, ..];

   SourceChange Replace(SourceRange range, string upToTheCaret, string afterTheCaret) => SourceChange.Replace(Rendered, range, upToTheCaret + afterTheCaret).WithTheCaretAt(range.Start + upToTheCaret.Length);

   ///<summary>The caret can't be before the marks of a heading, only before its text.</summary>
   SourceChange InsertBefore(Heading heading, string upToTheCaret, string afterTheCaret)
   {
      var insertion = Replace(SourceRange.EmptyAt(heading.Source.Start), upToTheCaret, afterTheCaret);
      return afterTheCaret.Length == 0 ? insertion.WithTheCaretAt(insertion.Caret + heading.Marks.Length) : insertion;
   }

   SourceChange InsertIntoTheText(string upToTheCaret, string afterTheCaret)
   {
      var split = new TextSplit(_caret);
      var separatorFromTextBefore = _caret.IsAtTheStartOfItsBlock && Block is not TaskParagraph ? "" : LineBreaks.BetweenParagraphs; // What is on the line of a box is the text of its task.
      var changes = split.With(separatorFromTextBefore + upToTheCaret + afterTheCaret, caret: separatorFromTextBefore.Length + upToTheCaret.Length).ToList();

      return changes.FirstOrDefault(HasExpectedText) ?? changes[0];
   }

   ///<summary>Markup that is split without being written anew is shown as text.</summary>
   bool HasExpectedText(SourceChange insertion) => insertion.After.Text == ExpectedText;

   ///<summary>All the text that is to be shown afterwards.</summary>
   string ExpectedText => field ??= GetExpectedText();

   string GetExpectedText()
   {
      var split = new TextSplit(_caret);
      var number = Rendered.NumberOf(Block);
      return RenderedMarkdown.TextOf(Rendered.Blocks.Take(number)) + split.First.Value + RenderedMarkdown.Of(_markdown, Rendered.Dialect.OfAPart).Text + split.Second.Value + RenderedMarkdown.TextOf(Rendered.Blocks.Skip(number + 1));
   }

   string LinesOfTheBlocks => LineBreaks.Between(_markdown.Trim('\r', '\n').ReplaceLineEndings("\n").Split('\n'));

   string SeparatorFromTextAfter => _caret.IsAtTheEndOfItsBlock ? SeparatorFromNext : LineBreaks.BetweenParagraphs;

   string SeparatorFromNext
   {
      get
      {
         if(Rendered.IsFollowedByABlockOnTheSameLine(Block)) return LineBreaks.BetweenParagraphs;
         return Rendered.IsFollowedByABlockOnTheNextLine(Block) ? LineBreaks.BlankLine : "";
      }
   }
}
