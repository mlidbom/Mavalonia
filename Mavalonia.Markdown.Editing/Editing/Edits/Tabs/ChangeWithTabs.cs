using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>Writes a change that was worked out with spaces in place of the tabs, see <see cref="ExpandedTabs"/>, as one of the text with the tabs.</summary>
///<remarks>
/// A line that is as far in as it was retains its indentation as it's written.<br/>
/// One that is further in or out is indented with tabs if it was before, and a new one if the nearest line that is indented is.
///</remarks>
class ChangeWithTabs
{
   readonly ExpandedTabs _tabs;
   readonly SourceChange _change;

   internal ChangeWithTabs(ExpandedTabs tabs, SourceChange change)
   {
      _tabs = tabs;
      _change = change;
   }

   ///<summary>The lines that are moved or new go to where a tab ends, as people write them. Where that is read otherwise, they are just as far in as the change says.</summary>
   internal SourceChange Change()
   {
      if(_change.ChangesNothing) return SourceChange.Nothing(new Caret(_tabs.Original, _tabs.InTheOriginal(_change.Caret)));

      var aligned = Write(areAlignedToTabs: true);
      return WithTheCaretWhereItIsShown(aligned.After.LooksLike(_change.After) ? aligned : Write(areAlignedToTabs: false));
   }

   ///<summary>Of code that starts inside a tab, no offset is at the start but that before the tab.</summary>
   SourceChange WithTheCaretWhereItIsShown(SourceChange change)
   {
      var shownAt = _change.After.NumbersOf(_change.After.PositionAt(_change.Caret));
      return change.After.NumbersOf(change.After.PositionAt(change.Caret)) == shownAt ? change : change.WithTheCaretAt(shownAt);
   }

   SourceChange Write(bool areAlignedToTabs)
   {
      var lines = new LinesWithTabs(_tabs, _change, areAlignedToTabs);
      var (replaced, parts) = WithoutWhatStaysAtTheEnds(lines.InTheOriginal, [..lines.Parts]);

      return SourceChange.Replace(_tabs.Original, replaced, parts)
                         .WithWritten(new SourceRange(lines.Move(_change.Written.Start), lines.Move(_change.Written.End)))
                         .WithTheCaretAt(lines.Move(_change.Caret));
   }

   ///<summary>The change of <paramref name="lines"/> into <paramref name="parts"/>, without those at either end that stay as they are and that the change doesn't replace.</summary>
   (SourceRange Replaced, IReadOnlyList<MarkdownPart> Parts) WithoutWhatStaysAtTheEnds(SourceRange lines, List<MarkdownPart> parts)
   {
      var changed = _tabs.InTheOriginal(_change.Replaced);
      var (start, end) = lines;
      while(start < changed.Start && parts is [{ Retained: {} first }, ..] && first.Start == start)
      {
         start = Math.Min(first.End, changed.Start);
         parts.RemoveAt(0);
         if(start < first.End) parts.Insert(0, first with { Start = start });
      }

      while(end > changed.End && parts is [.., { Retained: {} last }] && last.End == end)
      {
         end = Math.Max(last.Start, changed.End);
         parts.RemoveAt(parts.Count - 1);
         if(end > last.Start) parts.Add(last with { End = end });
      }

      return (new SourceRange(start, end), parts);
   }
}
