using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Goes to the empty paragraph before a block, or adds one when there is none. Before a block that starts a list item, it's in a new item.</summary>
class GoingToAnEmptyParagraphBefore
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;

   internal GoingToAnEmptyParagraphBefore(RenderedMarkdown rendered, RenderedBlock block)
   {
      _rendered = rendered;
      _block = block;
   }

   internal SourceChange Change() =>
      _rendered.BlockBefore(_block) is Paragraph { Text.IsEmpty: true } previous
         ? SourceChange.OnlyMoveTheCaretTo(_rendered, RenderedPosition.AtTheStartOf(previous))
         : Add().WithTheCaretAt(PositionByNumbers.AtTheStartOf(_rendered.NumberOf(_block)));

   ///<summary>Right under other text, the paragraph is shown only with a blank line between them.</summary>
   SourceChange Add()
   {
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, _block, _block, BlockLooks.OfAParagraph(ContainersOfTheParagraph, FormattedText.Empty), BlockLooks.Of(_block, FormattedText.In(RenderedRange.OfAll(_rendered, _block, _block))));
      var ways = new BlankLinesBeside(_rendered, _block, _block).WaysToReplace(SourceRange.EmptyAt(_rendered.StartOfTheIndentationOf(_block)), UpToTheBlock).ToList();
      return ways.FirstOrDefault(it => expectedLooks.AreThoseOf(it.After)) ?? ways[0];
   }

   bool StartsAListItem => _rendered.StartsAListItem(_block);

   string UpToTheBlock => StartsAListItem ? _rendered.Source.LineBreak + ContainersInAnItemOfItsOwn.PrefixOfTheFirstLineOfTheInnermost : new LineBreaksInside(_rendered, _block.Containers).BetweenParagraphs;

   BlockContainers ContainersOfTheParagraph => StartsAListItem ? ContainersInAnItemOfItsOwn : _block.Containers;

   BlockContainers ContainersInAnItemOfItsOwn => field ??= _block.Containers.WithoutTheInnermost.Inside(((ListItem)_block.Containers.Innermost!).NewItemAfter());
}
