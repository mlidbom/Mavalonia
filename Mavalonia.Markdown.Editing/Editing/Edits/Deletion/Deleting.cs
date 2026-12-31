using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Nesting;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits.Deletion;

///<summary>Deletes what is before or after the caret.</summary>
class Deleting
{
   readonly Caret _caret;

   internal Deleting(Caret caret) => _caret = caret;

   RenderedMarkdown Rendered => _caret.Rendered;
   RenderedPosition Position => _caret.Position;
   RenderedBlock Block => _caret.Block;
   TextBoundaries Boundaries => Block.Text.Boundaries;

   internal SourceChange TheCharacterBefore() => CountOfSpacesThatAreNotShown > 0 ? TheSpacesThatAreNotShown(count: 1) : Position.IsAtTheStartOfItsBlock ? WhatIsBeforeTheBlock() : TheTextFrom(Boundaries.StartOfCharacterBefore(Position.Index));
   internal SourceChange TheWordBefore() => CountOfSpacesThatAreNotShown > 0 ? TheWordAndTheSpacesThatAreNotShown() : Position.IsAtTheStartOfItsBlock ? WhatIsBeforeTheBlock() : TheTextFrom(Boundaries.StartOfWordBefore(Position.Index));
   internal SourceChange TheCharacterAfter() => Position.IsAtTheEndOfItsBlock ? WhatIsAfterTheBlock() : TheTextUpTo(Boundaries.EndOfCharacterAfter(Position.Index));
   internal SourceChange TheWordAfter() => Position.IsAtTheEndOfItsBlock ? WhatIsAfterTheBlock() : TheTextUpTo(Boundaries.EndOfWordAfter(Position.Index));

   int CountOfSpacesThatAreNotShown => _caret.SpacesBeforeItThatAreNotShown.Length;

   ///<summary>Deletes the last <paramref name="count"/> of the <see cref="Caret.SpacesBeforeItThatAreNotShown"/>.</summary>
   SourceChange TheSpacesThatAreNotShown(int count)
   {
      var deletion = SourceChange.Remove(Rendered, new SourceRange(_caret.Offset - count, _caret.Offset));
      return count == CountOfSpacesThatAreNotShown ? deletion.WithTheCaretAt(Position.Offset) : deletion;
   }

   SourceChange TheWordAndTheSpacesThatAreNotShown()
   {
      var deletionOfTheSpaces = TheSpacesThatAreNotShown(CountOfSpacesThatAreNotShown);
      return Block.Text.IsEmpty ? deletionOfTheSpaces : deletionOfTheSpaces.FollowedBy(new Deleting(new Caret(deletionOfTheSpaces.After, deletionOfTheSpaces.Caret)).TheWordBefore());
   }

   SourceChange TheTextFrom(int start) => TextBetween(Position with { Index = start }, Position);
   SourceChange TheTextUpTo(int end) => TextBetween(Position, Position with { Index = end });
   SourceChange TextBetween(RenderedPosition start, RenderedPosition end) => new DeletingText(new RenderedRange(Rendered, start, end)).Change();

   SourceChange WhatIsBeforeTheBlock() => Block switch
   {
      Heading { Text.IsEmpty: true } heading => new LeavingAnEmptyParagraph(Rendered, inPlaceOf: heading).ByRemoving(heading.Marks),
      //bug: What is left is markup when the text starts with what would be a marker there: "# - a" becomes a list item, and "- [ ] - a" a list in one. It should be escaped, as DeletingText does.
      Heading heading => SourceChange.Remove(Rendered, heading.Marks),
      TaskParagraph task => TheBoxOf(task),
      CodeBlock { Text.IsEmpty: true } code => new LeavingAnEmptyParagraph(Rendered, inPlaceOf: code).ByRemoving(code.Source),
      TableCell cell => GoToTheCellBefore(cell),
      CodeBlock or SourceBlock => GoToTheEndOfTheBlockBefore(),
      _ when Rendered.StartsAListItem(Block) => TheMarkerOfTheListItem(),
      _ when Block.Containers.Innermost is {} container && Rendered.IsTheFirstBlockInside(container, Block) => new LeavingAContainer(_caret).Change(),
      _ when Rendered.BlockBefore(Block) is ThematicBreak thematicBreak => Remove(thematicBreak),
      _ => Rendered.BlockBefore(Block) is {} previous ? Join(previous, Block) : Nothing()
   };

   ///<summary>With nothing on the first line of the task but its box, the text starts on the line below once that is gone, and so does the caret.</summary>
   SourceChange TheBoxOf(TaskParagraph task) => SourceChange.Remove(Rendered, task.Marks).WithTheCaretAt(NumbersOfTheStartOf(task));

   ///<summary>Without it, the text of the item goes on the line above, when that is one of the same list or of the item that the list is in. Otherwise it becomes a paragraph where the item was.</summary>
   SourceChange TheMarkerOfTheListItem()
   {
      if(Rendered.BlockBefore(Block) is not {} previous || !IsInAListItemAbove(previous)) return ChangeToAParagraph();
      if(Block.Text.IsEmpty) return RemoveTheEmptyParagraphAfter(previous, Block);

      return CanHaveTextJoined(previous) ? JoinTheTextsOf(previous, Block) : ChangeToAParagraph();

      SourceChange ChangeToAParagraph() => new LeavingAContainer(_caret).ChangeToAParagraph();
      bool IsInAListItemAbove(RenderedBlock block) => Rendered.ItemBeforeTheOneStartedBy(Block) is not null || (Block.Containers.WithoutTheInnermost.Innermost is ListItem itemAroundTheList && block.IsInside(itemAroundTheList));
   }

   SourceChange WhatIsAfterTheBlock() => Rendered.BlockAfter(Block) is {} next ? Join(Block, next) : Nothing();

   SourceChange Nothing() => SourceChange.Nothing(_caret);

   SourceChange GoToTheCellBefore(TableCell cell) => cell == cell.Table.FirstCell ? Nothing() : GoToTheEndOfTheBlockBefore();

   SourceChange GoToTheEndOfTheBlockBefore() => Rendered.BlockBefore(Block) is {} previous ? SourceChange.OnlyMoveTheCaretTo(Rendered, RenderedPosition.AtTheEndOf(previous)) : Nothing();

   SourceChange Join(RenderedBlock first, RenderedBlock second)
   {
      if(second is Paragraph { Text.IsEmpty: true }) return RemoveTheEmptyParagraphAfter(first, second);
      if(first is ThematicBreak) return Remove(first);
      if(first is Paragraph { Text.IsEmpty: true } && RemoveTheEmptyParagraphBefore(second, first) is {} removal) return removal;
      if(!CanHaveTextJoined(first) || !CanHaveTextJoined(second)) return GoAcrossTheBorderBetween(first, second);

      return JoinTheTextsOf(first, second);
   }

   SourceChange Remove(RenderedBlock block) => new RemovingBlocks(RenderedRange.OfAll(Rendered, block, block)).Change().WithTheCaretAt(NumbersOfTheStartOf(block));

   SourceChange RemoveTheEmptyParagraphAfter(RenderedBlock block, RenderedBlock paragraph)
   {
      if(RestOfAListItem.After(paragraph, Rendered) is not null) return JoinTheTextsOf(block, paragraph);

      var removal = new RemovingBlocks(RenderedRange.OfAll(Rendered, paragraph, paragraph)).Change();
      return removal.WithTheCaretAt(removal.After.OffsetWhereTypingCanContinue(RenderedPosition.AtTheEndOf(block).Offset));
   }

   ///<summary>Null when the paragraph can't be removed without changing how what is left looks.</summary>
   SourceChange? RemoveTheEmptyParagraphBefore(RenderedBlock block, RenderedBlock paragraph)
   {
      var removal = SourceChange.Remove(Rendered, new SourceRange(Rendered.Source.StartOfLineAt(paragraph.Source.Start), Rendered.Source.StartOfLineAt(block.Source.Start)));

      return ExpectedLooks.OfReplacing(Rendered, paragraph, paragraph).AreThoseOf(removal.After) ? removal.WithTheCaretAt(NumbersOfTheStartOf(paragraph)) : null;
   }

   PositionByNumbers NumbersOfTheStartOf(RenderedBlock block) => Rendered.NumbersOf(RenderedPosition.AtTheStartOf(block));

   static bool CanHaveTextJoined(RenderedBlock block) => block is Paragraph or Heading;

   SourceChange JoinTheTextsOf(RenderedBlock first, RenderedBlock second) => new JoiningABlockWithTheOneBefore(Rendered, first, second).Change();

   SourceChange GoAcrossTheBorderBetween(RenderedBlock first, RenderedBlock second) =>
      SourceChange.OnlyMoveTheCaretTo(Rendered, Block == first ? RenderedPosition.AtTheStartOf(second) : RenderedPosition.AtTheEndOf(first));
}
