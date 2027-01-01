using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>The lists right after a list item that are further in than its marker, but not inside it, as <c>c</c> is after the item <c>b</c> of <c>- a</c>, <c>    1. b</c> and <c>      - c</c>.</summary>
///<remarks>It's only for the item before them that they are in what they're in. With that gone, they can be too far in for a list, which makes text of them, or so far in that they are in the item before that.</remarks>
class ListsAfterAListItem
{
   readonly IndentedLines _lines;

   ListsAfterAListItem(IndentedLines lines) => _lines = lines;

   ///<summary>Null when there are none after the item that <paramref name="block"/> starts, or when it starts none.</summary>
   internal static ListsAfterAListItem? After(RenderedBlock block, RenderedMarkdown rendered)
   {
      if(!rendered.StartsAListItem(block) || rendered.BlockAfter(rendered.Blocks.Last(it => it.IsInside(block.Containers.Innermost!))) is not {} next) return null;

      var containersOfTheList = block.Containers.WithoutTheInnermost;
      var last = rendered.Blocks.Skip(rendered.NumberOf(next)).TakeWhile(it => it.Containers.SharedWith(containersOfTheList).Count == containersOfTheList.Count && it.Containers.Count > containersOfTheList.Count && IsFurtherInThanTheItem(it)).LastOrDefault();
      return last is null ? null : new ListsAfterAListItem(IndentedLines.After(rendered, block, new SourceRange(rendered.Source.StartOfLineAt(next.Source.Start), last.Source.End)));

      bool IsFurtherInThanTheItem(RenderedBlock it) => LineOf(it).Column > LineOf(block).Column;
      IndentedLine LineOf(RenderedBlock it) => IndentedLine.At(rendered.Source, rendered.Source.StartOfLineAt(it.Source.Start), block.Containers, it.Source.Start);
   }

   ///<summary>The ways to make <paramref name="change"/>, which takes the item away, with the lists further out, the least far out first.</summary>
   internal IEnumerable<SourceChange> WaysToGoFurtherOut(SourceChange change) => _lines.WaysToGoFurtherOut(change);
}
