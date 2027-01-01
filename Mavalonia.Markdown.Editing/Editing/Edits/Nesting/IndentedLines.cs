using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Lines after a list item's marker, or after a list, of which those that are further in than some column can be written at another, all by as many columns.</summary>
class IndentedLines
{
   ///<summary>The text of an item can be three spaces and the width of its marker further in than that of another item of its list.</summary>
   const int MostColumnsFurtherIn = 5;

   readonly RenderedMarkdown _rendered;
   readonly SourceRange _range;
   readonly IReadOnlyList<IndentedLine> _lines;
   readonly int _furtherInThan;

   ///<param name="rendered">What the lines are in.</param>
   ///<param name="range">Where they are, from the start of the first.</param>
   ///<param name="containers">Those that are around what may go further out.</param>
   ///<param name="furtherInThan">The column that the lines are further in than that can go further out. Any other continues a paragraph without being indented, or is blank.</param>
   internal IndentedLines(RenderedMarkdown rendered, SourceRange range, BlockContainers containers, int furtherInThan)
   {
      _rendered = rendered;
      _range = range;
      _lines = [..rendered.Source.StartsOfLinesFrom(range.Start).TakeWhile(it => it <= range.End).Select(it => IndentedLine.At(rendered.Source, it, containers, range.End))];
      _furtherInThan = furtherInThan;
   }

   bool CanGoFurtherOut(IndentedLine line) => line.Column > _furtherInThan;

   ///<summary>The one that is the least far in of those that can go further out: a blank one only when all of them are. Null when none can.</summary>
   IndentedLine? LeastFarIn => field ??= _lines.Where(CanGoFurtherOut).OrderBy(it => it.IsBlank).ThenBy(it => it.Column).FirstOrDefault();

   internal bool AreIndentedWithTabs => _lines.Any(it => !it.IsBlank && CanGoFurtherOut(it) && it.IsIndentedWithTabs);

   ///<summary>Whether all that <paramref name="change"/> replaces is before the lines. The first of them isn't after a block that ends on it, such as text that a table is read from the last line of.</summary>
   internal bool AreAfter(SourceChange change) => change.Replaced.End <= _range.Start;

   ///<summary>
   /// The ways to make <paramref name="change"/> with the lines at any column, the furthest out first: with the least far in of them where a part of its own indentation ends, such as after a tab, and then at any other column.<br/>
   /// Further in than they are comes last. They have to go there to stay in an item whose text is further in than the text of the one that they were in.
   ///</summary>
   internal IEnumerable<SourceChange> WaysToGoToAnyColumn(SourceChange change)
   {
      if(LeastFarIn is not {} leastFarIn || !AreAfter(change)) return [];

      var columns = leastFarIn.ColumnsInItsIndentation.Union(Enumerable.Range(leastFarIn.FirstColumn, leastFarIn.Column - leastFarIn.FirstColumn + MostColumnsFurtherIn + 1));
      return columns.Select(column => FurtherOut(change, by: leastFarIn.Column - column));
   }

   ///<summary>The ways to make <paramref name="change"/> with the lines further out, the least far out first.</summary>
   internal IEnumerable<SourceChange> WaysToGoFurtherOut(SourceChange change) =>
      LeastFarIn is {} leastFarIn && AreAfter(change) ? Enumerable.Range(1, leastFarIn.Column - leastFarIn.FirstColumn).Select(by => FurtherOut(change, by)) : [];

   SourceChange FurtherOut(SourceChange change, int by) =>
      Replace(change, [.._lines.Select(it => CanGoFurtherOut(it) ? it.WithItsTextAt(Math.Max(it.FirstColumn, it.Column - by)) : it.AsItIs).SelectMany((line, number) => number == 0 ? line : [_rendered.Source.LineBreak, ..line])]);

   ///<summary>Makes <paramref name="change"/>, which the lines <see cref="AreAfter"/>, and puts <paramref name="lines"/> in place of them.</summary>
   internal SourceChange Replace(SourceChange change, IReadOnlyList<MarkdownPart> lines) =>
      change.FollowedBy(SourceChange.Replace(change.After, new SourceRange(change.Move(_range.Start), change.Move(_range.End)), [..lines.Select(it => it.MovedBy(change))]));
}
