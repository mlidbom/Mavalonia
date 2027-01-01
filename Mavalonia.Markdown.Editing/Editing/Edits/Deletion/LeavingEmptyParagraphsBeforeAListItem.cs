using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Deletion;

///<summary>Removes the blocks that a list item starts with, where empty paragraphs come after them, and more of the item after those. The item then starts with what is after the empty paragraphs, and those are before it.</summary>
///<remarks>A list item that starts with a blank line ends at the next one, so no markdown shows an empty paragraph at the start of an item that has more in it.</remarks>
class LeavingEmptyParagraphsBeforeAListItem
{
   readonly RenderedRange _removed;
   readonly RenderedBlock _newStart;
   readonly BlockContainers _aroundTheItem;

   ///<param name="removed">The blocks to remove.</param>
   ///<param name="newStart">The block that the item starts with then: the one after the empty paragraphs.</param>
   ///<param name="aroundTheItem">The containers that the item is in.</param>
   LeavingEmptyParagraphsBeforeAListItem(RenderedRange removed, RenderedBlock newStart, BlockContainers aroundTheItem)
   {
      _removed = removed;
      _newStart = newStart;
      _aroundTheItem = aroundTheItem;
   }

   ///<summary>Null when <paramref name="removed"/> doesn't start a list item, or there is no empty paragraph after it, or nothing in the item after that.</summary>
   internal static LeavingEmptyParagraphsBeforeAListItem? ByRemoving(RenderedRange removed)
   {
      var (rendered, first, last) = (removed.Rendered, removed.Start.Block, removed.End.Block);
      var newStart = rendered.Blocks.Skip(rendered.NumberOf(last) + 1).FirstOrDefault(it => it is not Paragraph { Text.IsEmpty: true });
      if(newStart is null || newStart == rendered.BlockAfter(last)) return null;

      var item = first.Containers.SharedWith(newStart.Containers).OutermostFirst.OfType<ListItem>().FirstOrDefault(it => rendered.IsTheFirstBlockInside(it, first));
      return item is null ? null : new LeavingEmptyParagraphsBeforeAListItem(removed, newStart, first.Containers.Around(item));
   }

   RenderedMarkdown Rendered => _removed.Rendered;
   RenderedBlock First => _removed.Start.Block;
   RenderedBlock Last => _removed.End.Block;
   int CountOfEmptyParagraphs => Rendered.NumberOf(_newStart) - Rendered.NumberOf(Last) - 1;

   ///<summary>Null when it doesn't look right.</summary>
   internal SourceChange? Change()
   {
      var emptyParagraphs = Enumerable.Repeat(BlockLooks.OfAParagraph(_aroundTheItem, FormattedText.Empty), CountOfEmptyParagraphs);
      var change = PutTheMarkerBeforeTheNewStart();
      return ExpectedLooks.OfReplacing(Rendered, First, Rendered.BlockBefore(_newStart)!, [..emptyParagraphs]).AreThoseOf(change.After) ? change : null;
   }

   SourceChange PutTheMarkerBeforeTheNewStart()
   {
      var startOfTheFirstLine = Rendered.Source.StartOfLineAt(First.Source.Start);
      var startOfTheNewFirstLine = Rendered.Source.StartOfLineAt(_newStart.Source.Start);
      var (startOfTheMarker, endOfTheMarker) = (WidthOf(_aroundTheItem), WidthOf(First.Containers.SharedWith(_newStart.Containers)));

      return SourceChange.Replace(
         Rendered,
         new SourceRange(Rendered.BlockBefore(First)?.Source.End ?? startOfTheFirstLine, startOfTheNewFirstLine + endOfTheMarker),
         [
            SeparatorFromTheBlockBefore + _aroundTheItem.PrefixOfTheirLines,
            string.Concat(Enumerable.Repeat(new LineBreaksInside(Rendered, _aroundTheItem).BetweenParagraphs, CountOfEmptyParagraphs)),
            new SourceRange(startOfTheFirstLine + startOfTheMarker, startOfTheFirstLine + endOfTheMarker)
         ]);

      int WidthOf(BlockContainers containers) => containers.EndOfTheirPrefixes(Rendered.Source, startOfTheNewFirstLine) - startOfTheNewFirstLine; // The marker of a list item is as wide as the spaces before its other lines.
   }

   string SeparatorFromTheBlockBefore => Rendered.BlockBefore(First) is {} previous ? new LineBreaksInside(Rendered, _aroundTheItem.SharedWith(previous.Containers)).BlankLine + Rendered.Source.LineBreak : "";
}
