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
   readonly SourceRange _range;
   readonly IndentedLines _lines;

   ///<param name="rendered">What the item is in.</param>
   ///<param name="firstBlock">The block that the item starts with.</param>
   ///<param name="lastBlock">The last block in it.</param>
   RestOfAListItem(RenderedMarkdown rendered, RenderedBlock firstBlock, RenderedBlock lastBlock)
   {
      _rendered = rendered;
      _containers = firstBlock.Containers;
      var endOfThePrefixesOfTheList = _containers.WithoutTheInnermost.EndOfTheirPrefixes(rendered.Source, rendered.Source.StartOfLineAt(firstBlock.Source.Start));
      _indentationOfTheItem = rendered.Source.SkipSpaces(endOfThePrefixesOfTheList) - endOfThePrefixesOfTheList;
      _range = new SourceRange(rendered.Source.StartOfLineAt(rendered.BlockAfter(firstBlock)!.Source.Start), lastBlock.Source.End);
      _lines = new IndentedLines(rendered, _range, _containers, furtherInThan: IndentedLine.Of(firstBlock, rendered, _containers).Column);
   }

   ///<summary>Null when <paramref name="block"/> doesn't start a list item, or is all that is in it.</summary>
   internal static RestOfAListItem? After(RenderedBlock block, RenderedMarkdown rendered) =>
      rendered.StartsAListItem(block) && rendered.Blocks.Last(it => it.IsInside(block.Containers.Innermost!)) is var last && last != block ? new RestOfAListItem(rendered, block, last) : null;

   ///<summary>The ways to make <paramref name="change"/>, which takes the first block out of the item, with the rest going into <paramref name="containers"/>, the best first.<br/>
   /// Where it was, the rest could be further in than what it's in then, and four spaces make code of a list.</summary>
   ///<remarks>
   /// In another item, it's as far in from that as it was. Without one, a list in it takes the place of the item, and has to be in line with the items after that to be in one list with them.<br/>
   /// A <see cref="ListItem"/> counts a tab as a single space, so <see cref="LinesInOtherContainers"/> doesn't find lines that are indented with tabs to be inside it, and leaves them where they are. So those are tried further out first.
   ///</remarks>
   internal IEnumerable<SourceChange> WaysToGoInto(BlockContainers containers, SourceChange change)
   {
      if(!_lines.AreAfter(change)) return [change];

      var (asFarInAsItWas, inLineWithTheItem) = (LinesIn(containers).In(_range), LinesIn(containers).In(_range, _indentationOfTheItem));
      var goesIntoAnotherItem = containers.Count == _containers.Count;

      IReadOnlyList<MarkdownPart>[] theBestFirst = goesIntoAnotherItem ? [asFarInAsItWas, inLineWithTheItem] : [inLineWithTheItem, asFarInAsItWas];
      var byItsContainers = theBestFirst.Select(it => _lines.Replace(change, it));
      var furtherOut = _lines.WaysToGoAsFarOutAsTheyCan(change);
      return _lines.AreIndentedWithTabs ? furtherOut.Concat(byItsContainers) : byItsContainers.Concat(furtherOut);
   }

   LinesInOtherContainers LinesIn(BlockContainers containers) => new(_rendered.Source, before: _containers, afterwards: containers);
}
