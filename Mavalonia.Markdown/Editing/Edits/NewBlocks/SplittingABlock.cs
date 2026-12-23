using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Makes two blocks of one. The second is a paragraph, or, when the block is the first in a list item, the next item of that list: a new task after a task.</summary>
class SplittingABlock
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;
   readonly TextSplit _split;

   internal SplittingABlock(Caret caret)
   {
      _rendered = caret.Rendered;
      _block = caret.Block;
      _split = new TextSplit(caret);
   }

   ///<summary>The least change that looks right, or, when none does, the least there is.</summary>
   internal SourceChange Change()
   {
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, _block, _block, BlockLooks.Of(_block, _split.First), LooksOfTheSecond);

      return WithTheCaretInTheSecond(Changes().FirstOrDefault(it => expectedLooks.AreThoseOf(it.After)) ?? Changes().First());
   }

   BlockLooks LooksOfTheSecond => _block is TaskParagraph ? BlockLooks.OfANewTask(ContainersOfTheSecond, _split.Second) : BlockLooks.OfAParagraph(ContainersOfTheSecond, _split.Second);

   IEnumerable<SourceChange> Changes() => new[] { Separator, Separator + LineBreaks.BlankLine }.SelectMany(it => _split.With(it, caret: it.Length));

   LineBreaksInside LineBreaks => new(_rendered, _block.Containers);

   string Separator => ItemToFollow is null ? LineBreaks.BetweenParagraphs : _rendered.Source.LineBreak + ContainersOfTheSecond.PrefixOfTheFirstLineOfTheInnermost + (_block is TaskParagraph ? TaskParagraph.MarksOfANewOne : "");

   BlockContainers ContainersOfTheSecond => ItemToFollow is {} item ? _block.Containers.WithoutTheInnermost.Inside(item.NewItemAfter()) : _block.Containers;

   ListItem? ItemToFollow => _block.Containers.Innermost as ListItem is {} item && _rendered.IsTheFirstBlockInside(item, _block) ? item : null;

   SourceChange WithTheCaretInTheSecond(SourceChange change) =>
      _rendered.NumberOf(_block) + 1 is var numberOfTheSecond && numberOfTheSecond < change.After.Blocks.Count ? change.WithTheCaretAt(PositionByNumbers.AtTheStartOf(numberOfTheSecond)) : change;
}
