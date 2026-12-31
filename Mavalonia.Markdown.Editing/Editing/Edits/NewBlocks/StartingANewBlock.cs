using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Nesting;
using Mavalonia.Markdown.Editing.Edits.Tables;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Starts a new block where the caret is: what the Enter key usually does.</summary>
class StartingANewBlock
{
   readonly Caret _caret;

   internal StartingANewBlock(Caret caret) => _caret = caret;

   RenderedMarkdown Rendered => _caret.Rendered;
   RenderedBlock Block => _caret.Block;

   internal SourceChange Change() => Block switch
   {
      VisualizedCodeBlock => GoingBesideAVisualization.At(_caret)!.Change(),
      CodeBlock code => new StartingANewLineOfCode(_caret, code).Change(),
      TableCell cell => GoToTheCellBelow(cell),
      ThematicBreak or SourceBlock => new GoingToAnEmptyParagraphAfter(Rendered, Block).Change(),
      Heading { Text.IsEmpty: true } heading => new LeavingAnEmptyParagraph(Rendered, inPlaceOf: heading).ByRemoving(heading.Marks),
      Heading when _caret.IsAtTheStartOfItsBlock => InsertAnEmptyParagraphBefore(),
      { Text.IsEmpty: true, Containers.Innermost: not null } => new LeavingAContainer(_caret).Change(),
      TaskParagraph { Containers.Innermost: ListItem item } when _caret.IsAtTheStartOfItsBlock => InsertANewTaskBefore(item),
      _ => MakingATable.Of(_caret)?.Change() ?? AddingAFirstItem.At(_caret)?.Change() ?? new SplittingABlock(_caret).Change()
   };

   SourceChange GoToTheCellBelow(TableCell cell) =>
      cell.Table.CellBelow(cell) is {} below
         ? SourceChange.OnlyMoveTheCaretTo(Rendered, RenderedPosition.AtTheEndOf(below))
         : new LeavingATable(Rendered, cell.Table).Change();

   ///<summary>The box stays with the text, so that a task that is done stays done.</summary>
   SourceChange InsertANewTaskBefore(ListItem item)
   {
      var containersOfTheTask = Block.Containers.WithoutTheInnermost.Inside(item.NewItemAfter());
      return SourceChange.Insert(Rendered, Block.Source.Start, TaskParagraph.MarksOfANewOne + Rendered.Source.LineBreak + containersOfTheTask.PrefixOfTheFirstLineOfTheInnermost)
                         .WithTheCaretAt(PositionByNumbers.AtTheStartOf(Rendered.NumberOf(Block) + 1));
   }

   SourceChange InsertAnEmptyParagraphBefore() =>
      SourceChange.Insert(Rendered, Block.Source.Start, new LineBreaksInside(Rendered, Block.Containers).BetweenParagraphs)
                  .WithTheCaretAt(PositionByNumbers.AtTheStartOf(Rendered.NumberOf(Block) + 1));
}
