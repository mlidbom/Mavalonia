using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Lines after the one that a list item starts on. Those that are further in than its marker can be written further out, all by as many columns.</summary>
class IndentedLines
{
   readonly RenderedMarkdown _rendered;
   readonly SourceRange _range;
   readonly IReadOnlyList<IndentedLine> _lines;
   readonly IReadOnlyList<IndentedLine> _furtherInThanTheItem;
   readonly int _columnOfTheItem;

   IndentedLines(RenderedMarkdown rendered, SourceRange range, IReadOnlyList<IndentedLine> lines, int columnOfTheItem)
   {
      _rendered = rendered;
      _range = range;
      _lines = lines;
      _columnOfTheItem = columnOfTheItem;
      _furtherInThanTheItem = [..lines.Where(IsFurtherInThanTheItem)];
   }

   ///<summary>The lines of <paramref name="range"/>, which starts at the start of a line.</summary>
   ///<param name="rendered">What the lines are in.</param>
   ///<param name="firstBlock">The block that the item starts with.</param>
   ///<param name="range">Where the lines are.</param>
   internal static IndentedLines After(RenderedMarkdown rendered, RenderedBlock firstBlock, SourceRange range)
   {
      var source = rendered.Source;
      return new IndentedLines(rendered, range, [..source.StartsOfLinesFrom(range.Start).TakeWhile(it => it <= range.End).Select(it => LineAt(it, range.End))], LineAt(source.StartOfLineAt(firstBlock.Source.Start), firstBlock.Source.Start).Column);

      IndentedLine LineAt(int start, int end) => IndentedLine.At(source, start, firstBlock.Containers, end);
   }

   ///<summary>One that isn't is blank, or continues a paragraph without being indented, or is after all that is in the item.</summary>
   bool IsFurtherInThanTheItem(IndentedLine line) => !line.IsBlank && line.Column > _columnOfTheItem;

   internal bool AreIndentedWithTabs => _furtherInThanTheItem.Any(it => it.IsIndentedWithTabs);

   ///<summary>The ways to make <paramref name="change"/> with the lines as far in as they are or further out, the furthest out first: with the least far in of them where a part of its own indentation ends, such as after a tab, and then at any other column.</summary>
   internal IEnumerable<SourceChange> WaysToGoAsFarOutAsTheyCan(SourceChange change)
   {
      if(_furtherInThanTheItem.MinBy(it => it.Column) is not {} leastFarIn) return [];

      var columns = leastFarIn.ColumnsInItsIndentation.Union(Enumerable.Range(leastFarIn.FirstColumn, leastFarIn.Column - leastFarIn.FirstColumn));
      return columns.Select(column => FurtherOut(change, by: leastFarIn.Column - column));
   }

   ///<summary>The ways to make <paramref name="change"/> with the lines further out, the least far out first.</summary>
   internal IEnumerable<SourceChange> WaysToGoFurtherOut(SourceChange change) =>
      _furtherInThanTheItem.MinBy(it => it.Column) is {} leastFarIn ? Enumerable.Range(1, leastFarIn.Column - leastFarIn.FirstColumn).Select(by => FurtherOut(change, by)) : [];

   SourceChange FurtherOut(SourceChange change, int by) =>
      Replace(change, [.._lines.Select(it => IsFurtherInThanTheItem(it) ? it.WithItsTextAt(it.Column - by) : it.AsItIs).SelectMany((line, number) => number == 0 ? line : [_rendered.Source.LineBreak, ..line])]);

   ///<summary>Makes <paramref name="change"/>, which changes only what is before the lines, and puts <paramref name="lines"/> in place of them.</summary>
   internal SourceChange Replace(SourceChange change, IReadOnlyList<MarkdownPart> lines) =>
      change.FollowedBy(SourceChange.Replace(change.After, new SourceRange(change.Move(_range.Start), change.Move(_range.End)), [..lines.Select(it => it.MovedBy(change))]));
}
