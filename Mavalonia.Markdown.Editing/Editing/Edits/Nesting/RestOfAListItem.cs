using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>All that is in a list item after the block that it starts with, such as a list inside it.</summary>
class RestOfAListItem
{
   readonly RenderedMarkdown _rendered;
   readonly BlockContainers _containers;
   readonly int _indentationOfTheItem;
   readonly SourceRange _lines;

   ///<param name="rendered">What the item is in.</param>
   ///<param name="containers">Those that the blocks in the item are inside, the item the innermost.</param>
   ///<param name="indentationOfTheItem">How far in the item's marker is from what its list is in.</param>
   ///<param name="lines">The lines of the rest.</param>
   RestOfAListItem(RenderedMarkdown rendered, BlockContainers containers, int indentationOfTheItem, SourceRange lines)
   {
      _rendered = rendered;
      _containers = containers;
      _indentationOfTheItem = indentationOfTheItem;
      _lines = lines;
   }

   ///<summary>Null when <paramref name="block"/> doesn't start a list item, or is all that is in it.</summary>
   internal static RestOfAListItem? After(RenderedBlock block, RenderedMarkdown rendered)
   {
      if(!rendered.StartsAListItem(block) || rendered.Blocks.Last(it => it.IsInside(block.Containers.Innermost!)) is not {} last || last == block) return null;

      var endOfThePrefixesOfTheList = block.Containers.WithoutTheInnermost.EndOfTheirPrefixes(rendered.Source, rendered.Source.StartOfLineAt(block.Source.Start));
      return new RestOfAListItem(rendered, block.Containers, rendered.Source.SkipSpaces(endOfThePrefixesOfTheList) - endOfThePrefixesOfTheList, new SourceRange(rendered.Source.StartOfLineAt(rendered.BlockAfter(block)!.Source.Start), last.Source.End));
   }

   ///<summary>The ways to make <paramref name="change"/>, which takes the first block out of the item, with the rest going into <paramref name="containers"/>, the best first.<br/>
   /// Where it was, the rest could be further in than what it's in then, and four spaces make code of a list.</summary>
   ///<remarks>In another item, it's as far in from that as it was. Without one, a list in it takes the place of the item, and has to be in line with the items after that to be in one list with them.</remarks>
   internal IEnumerable<SourceChange> WaysToGoInto(BlockContainers containers, SourceChange change)
   {
      var (asFarInAsItWas, inLineWithTheItem) = (LinesIn(containers).In(_lines), LinesIn(containers).In(_lines, _indentationOfTheItem));
      var goesIntoAnotherItem = containers.Count == _containers.Count;

      IReadOnlyList<MarkdownPart>[] theBestFirst = goesIntoAnotherItem ? [asFarInAsItWas, inLineWithTheItem] : [inLineWithTheItem, asFarInAsItWas];
      return theBestFirst.Select(it => change.FollowedBy(Replace(change, it)));
   }

   LinesInOtherContainers LinesIn(BlockContainers containers) => new(_rendered.Source, before: _containers, afterwards: containers);

   SourceChange Replace(SourceChange change, IReadOnlyList<MarkdownPart> lines) =>
      SourceChange.Replace(change.After, new SourceRange(change.Move(_lines.Start), change.Move(_lines.End)), [..lines.Select(it => it.MovedBy(change))]);
}
