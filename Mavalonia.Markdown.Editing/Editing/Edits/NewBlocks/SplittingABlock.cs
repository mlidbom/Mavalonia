using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Makes two blocks of one. The second is a paragraph, or, when the block is the first in a list item, the next item of that list: a new task after a task.<br/>
/// An empty line inside a paragraph becomes an empty paragraph between the two.</summary>
class SplittingABlock
{
   readonly Caret _caret;
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;
   readonly TextSplit _split;

   internal SplittingABlock(Caret caret) : this(caret, new TextSplit(caret)) {}

   SplittingABlock(Caret caret, TextSplit split)
   {
      _caret = caret;
      _rendered = caret.Rendered;
      _block = caret.Block;
      _split = split;
   }

   ///<summary>The least change that looks right, or, when none does, the least that does without the formats of the text, or else the least there is.</summary>
   internal SourceChange Change() => WithTheCaretAfterTheFirst(ThatLooksRight() ?? WithoutFormats.ThatLooksRight() ?? Changes().First());

   SplittingABlock WithoutFormats => new(_caret, _split.WithoutFormats);

   SourceChange? ThatLooksRight()
   {
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, _block, _block, [BlockLooks.Of(_block, _split.First.WithoutWhiteSpaceThatIsNotShownIn(_block)), ..EmptyParagraphBetweenThem, LooksOfTheSecond]);
      return Changes().FirstOrDefault(it => expectedLooks.AreThoseOf(it.After));
   }

   BlockLooks LooksOfTheSecond => _block is TaskParagraph ? BlockLooks.OfANewTask(ContainersOfTheSecond, _split.Second) : BlockLooks.OfAParagraph(ContainersOfTheSecond, _split.Second);

   IEnumerable<SourceChange> Changes() => [..Splits(), ..SplitsAfterABlankLine()];

   IEnumerable<SourceChange> Splits() => new[] { Separator, Separator + LineBreaks.BlankLine }.SelectMany(it => _split.With(it, caret: it.Length));

   ///<summary>With nothing left in the first, such as when it's an empty list item, it's shown right under text only after a blank line.</summary>
   IEnumerable<SourceChange> SplitsAfterABlankLine() =>
      _split.First.Length == 0 && _rendered.BlockBefore(_block) is {} previous && _rendered.IsFollowedByABlockOnTheNextLine(previous)
         ? Splits().Select(it => it.FollowedBy(SourceChange.Insert(it.After, previous.Source.End, new LineBreaksInside(_rendered, _block.Containers.SharedWith(previous.Containers)).BlankLine)))
         : [];

   LineBreaksInside LineBreaks => new(_rendered, _block.Containers);

   bool LeavesAnEmptyParagraphBetweenThem => _caret.IsAtAnEmptyLineInsideItsBlock && ItemToFollow is null;
   IReadOnlyList<BlockLooks> EmptyParagraphBetweenThem => LeavesAnEmptyParagraphBetweenThem ? [BlockLooks.OfAParagraph(_block.Containers, FormattedText.Empty)] : [];

   string Separator => LeavesAnEmptyParagraphBetweenThem ? LineBreaks.BetweenParagraphs + LineBreaks.BetweenParagraphs : ItemToFollow is null ? LineBreaks.BetweenParagraphs : _rendered.Source.LineBreak + StartOfTheNextItem;

   string StartOfTheNextItem => ContainersOfTheSecond.PrefixOfTheFirstLineOfTheInnermost + (_block is TaskParagraph ? TaskParagraph.MarksOfANewOne : "");

   BlockContainers ContainersOfTheSecond => ItemToFollow is {} item ? _block.Containers.WithoutTheInnermost.Inside(item.NewItemAfter()) : _block.Containers;

   ListItem? ItemToFollow => _block.Containers.Innermost as ListItem is {} item && _rendered.IsTheFirstBlockInside(item, _block) ? item : null;

   SourceChange WithTheCaretAfterTheFirst(SourceChange change) =>
      _rendered.NumberOf(_block) + 1 is var numberOfTheNext && numberOfTheNext < change.After.Blocks.Count ? change.WithTheCaretAt(PositionByNumbers.AtTheStartOf(numberOfTheNext)) : change;
}
