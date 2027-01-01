using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>All of the lines that a change writes anything on, written with tabs: the change was worked out with spaces in place of those, see <see cref="ExpandedTabs"/>.</summary>
class LinesWithTabs
{
   readonly ExpandedTabs _tabs;
   readonly SourceChange _change;

   ///<summary>Where the lines are after the change, in the text with spaces.</summary>
   readonly SourceRange _afterwards;

   readonly IReadOnlyList<LineWithTabs> _lines;

   ///<param name="tabs">The text before the change.</param>
   ///<param name="change">The change, with spaces.</param>
   ///<param name="areAligned">Whether the lines that are moved or new go to where a tab ends, and so may be further in than the change says.</param>
   internal LinesWithTabs(ExpandedTabs tabs, SourceChange change, bool areAligned)
   {
      _tabs = tabs;
      _change = change;
      _afterwards = new SourceRange(SourceAfterwards.StartOfLineAt(change.Replaced.Start), SourceAfterwards.EndOfLineAt(change.Replaced.Start + change.Replacement.Length));
      InTheOriginal = tabs.InTheOriginal(_afterwards with { End = BeforeTheChange(_afterwards.End) });
      _lines = [..Write(areAligned)];
   }

   string SourceAfterwards => _change.After.Source;

   ///<summary>Where the lines were before the change, in the text with the tabs.</summary>
   internal SourceRange InTheOriginal { get; }

   ///<summary>What takes their place there.</summary>
   internal IEnumerable<MarkdownPart> Parts => _lines.SelectMany(it => it.Parts).Where(it => it.Length > 0);

   ///<summary>Where <paramref name="offset"/> of the text with spaces after the change is in the text with tabs after it.</summary>
   internal int Move(int offset)
   {
      if(offset < _afterwards.Start) return _tabs.InTheOriginal(offset);
      if(offset > _afterwards.End) return _tabs.InTheOriginal(BeforeTheChange(offset)) + LengthOf(_lines) - InTheOriginal.Length;

      var linesUpToThere = _lines.TakeWhile(it => it.ExpandedIndentation.Start <= offset).ToList();
      return InTheOriginal.Start + LengthOf(linesUpToThere.SkipLast(1)) + linesUpToThere[^1].Move(offset, SourceAfterwards);

      static int LengthOf(IEnumerable<LineWithTabs> lines) => lines.Sum(it => it.Length);
   }

   ///<summary>Where <paramref name="offset"/>, which is after what the change writes, was before it.</summary>
   int BeforeTheChange(int offset) => offset + _change.Replaced.Length - _change.Replacement.Length;

   IEnumerable<LineWithTabs> Write(bool areAligned)
   {
      var useOfTabs = new UseOfTabsOnLines(_tabs.Original.Source, _tabs.IndentationOfTheOriginal);
      var lineOfTheOriginal = InTheOriginal.Start; // Of a new line, it's that of the line before it.
      foreach(var line in ChangedLines)
      {
         lineOfTheOriginal = line.IndentationBefore?.Start ?? lineOfTheOriginal;
         yield return line.FindRetainedIndentation() is {} retained ? line.WithIndentation(retained) : line.WithTabs(useOfTabs.NearestTo(lineOfTheOriginal), areAligned);
      }
   }

   IEnumerable<ChangedLine> ChangedLines =>
      SourceAfterwards.StartsOfLinesFrom(_afterwards.Start)
                      .TakeWhile(it => it <= _afterwards.End)
                      .Select(it => new ChangedLine(_tabs, _change, it, Math.Min(_afterwards.End, SourceAfterwards.StartOfLineAfter(it) ?? SourceAfterwards.Length)));
}
