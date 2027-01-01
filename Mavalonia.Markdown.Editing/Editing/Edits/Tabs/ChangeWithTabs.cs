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
   readonly IndentationOfLines _indentationWithSpaces;
   readonly IndentationOfLines _indentationAfterwards;
   readonly UsesOfTabs _usesOfTabs;

   ///<summary>All of the lines that the change writes anything on, after it.</summary>
   readonly SourceRange _changedLines;

   ///<summary>The same lines in the text with the tabs.</summary>
   readonly SourceRange _changedLinesOfTheOriginal;

   internal ChangeWithTabs(ExpandedTabs tabs, SourceChange change)
   {
      _tabs = tabs;
      _change = change;
      _indentationWithSpaces = new IndentationOfLines(tabs.Rendered);
      _indentationAfterwards = new IndentationOfLines(change.After);
      _usesOfTabs = new UsesOfTabs(Source, tabs.IndentationOfTheOriginal);
      _changedLines = new SourceRange(SourceAfterwards.StartOfLineAt(change.Replaced.Start), SourceAfterwards.EndOfLineAt(change.Replaced.Start + change.Replacement.Length));
      _changedLinesOfTheOriginal = tabs.InTheOriginal(_changedLines with { End = BeforeTheChange(_changedLines.End) });
   }

   RenderedMarkdown Original => _tabs.Original;
   string Source => Original.Source;
   string SourceAfterwards => _change.After.Source;

   ///<summary>Where <paramref name="offset"/>, which is after what the change writes, was before it.</summary>
   int BeforeTheChange(int offset) => offset + _change.Replaced.Length - _change.Replacement.Length;

   ///<summary>The lines that are moved or new go to where a tab ends, as people write them. Where that is read otherwise, they are just as far in as the change says.</summary>
   internal SourceChange Change()
   {
      if(_change.ChangesNothing) return SourceChange.Nothing(new Caret(Original, _tabs.InTheOriginal(_change.Caret)));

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
      var lines = WriteLines(areAlignedToTabs);
      var (replaced, parts) = WithoutWhatStaysAtTheEnds(_changedLinesOfTheOriginal, [..lines.SelectMany(it => it.Parts).Where(it => it.Length > 0)]);
      var endAfterwards = lines[^1].Start + lines[^1].Length;

      return SourceChange.Replace(Original, replaced, parts)
                         .WithWritten(new SourceRange(Move(_change.Written.Start), Move(_change.Written.End)))
                         .WithTheCaretAt(Move(_change.Caret));

      int Move(int offset)
      {
         if(offset < _changedLines.Start) return _tabs.InTheOriginal(offset);

         if(offset <= _changedLines.End)
         {
            var line = lines.Last(it => it.Indentation.Start <= offset);
            return line.Start + (offset < line.Indentation.End
                                    ? new Indentation(line.WrittenIndentation).OffsetOfColumn(LineColumn.At(SourceAfterwards, offset).Number)
                                    : line.WrittenIndentation.Length + offset - line.Indentation.End);
         }

         return _tabs.InTheOriginal(BeforeTheChange(offset)) + endAfterwards - _changedLinesOfTheOriginal.End;
      }
   }

   IReadOnlyList<WrittenLine> WriteLines(bool areAlignedToTabs)
   {
      var lines = new List<WrittenLine>();
      var start = _changedLinesOfTheOriginal.Start;
      var lineOfTheOriginal = start;
      foreach(var startOfLine in SourceAfterwards.StartsOfLinesFrom(_changedLines.Start).TakeWhile(it => it <= _changedLines.End))
      {
         var indentation = _indentationAfterwards.Of(startOfLine);
         var before = IndentationBefore(indentation);
         lineOfTheOriginal = before?.Start ?? lineOfTheOriginal;

         var endOfLine = Math.Min(_changedLines.End, SourceAfterwards.StartOfLineAfter(startOfLine) ?? SourceAfterwards.Length);
         lines.Add((RetainedAsAWhole(indentation) ?? AsItWas(indentation, before)) is {} retained
                      ? RetainIndentation(start, startOfLine, retained, endOfLine)
                      : WriteIndentation(start, indentation, before, lineOfTheOriginal, areAlignedToTabs, endOfLine));
         start += lines[^1].Length;
      }

      return lines;
   }

   ///<summary>What was before the text of the line with <paramref name="indentation"/> where that text was before the change, in the text with the tabs. Null when the text is new.</summary>
   SourceRange? IndentationBefore(SourceRange indentation)
   {
      var isBlank = indentation.End == SourceAfterwards.EndOfLineAt(indentation.Start);
      var offset = isBlank ? indentation.End - 1 : indentation.End;
      return offset >= indentation.Start && _change.OffsetBefore(offset) is {} before ? _tabs.IndentationOfTheOriginal.Of(Source.StartOfLineAt(_tabs.InTheOriginal(before))) : null;
   }

   ///<summary>What the change retains as <paramref name="indentation"/>, in the text with the tabs. Null when that isn't all of it, from where a line started.</summary>
   SourceRange? RetainedAsAWhole(SourceRange indentation) =>
      _change.PartsIn(indentation).ToList() is [{ Retained: {} retained }] && _tabs.Rendered.Source.StartOfLineAt(retained.Start) == retained.Start && _tabs.InTheOriginal(retained) is var whole && _tabs.Expand(whole.End) == retained.End ? whole : null;

   ///<summary><paramref name="before"/>, when <paramref name="indentation"/> is the same with spaces. Null when it isn't.</summary>
   ///<remarks>Code may start inside a tab, all of which is in the indentation before. The line has all of the spaces of that tab then.</remarks>
   SourceRange? AsItWas(SourceRange indentation, SourceRange? before)
   {
      if(before is not {} whole) return null;

      var expanded = Expanded(whole);
      var isAsLong = indentation.Length == _indentationWithSpaces.Of(_tabs.Expand(whole.Start)).Length;
      return isAsLong && string.CompareOrdinal(SourceAfterwards, indentation.Start, expanded, 0, expanded.Length) == 0 ? whole : null;
   }

   string Expanded(SourceRange indentationOfTheOriginal) => new SourceRange(_tabs.Expand(indentationOfTheOriginal.Start), _tabs.Expand(indentationOfTheOriginal.End)).In(_tabs.Rendered.Source);

   ///<summary>Writes the line with <paramref name="retained"/>, the indentation of a line of the text with the tabs, which is as far in as the line is.</summary>
   WrittenLine RetainIndentation(int start, int startOfLine, SourceRange retained, int endOfLine)
   {
      var indentation = new SourceRange(startOfLine, startOfLine + Expanded(retained).Length);
      return new WrittenLine(start, indentation, retained.In(Source), [retained, ..Parts(indentation with { Start = indentation.End, End = endOfLine }, _tabs.Expand(retained.Start) - startOfLine)]);
   }

   WrittenLine WriteIndentation(int start, SourceRange indentation, SourceRange? before, int lineOfTheOriginal, bool isAlignedToTabs, int endOfLine)
   {
      var withSpaces = indentation.In(SourceAfterwards);
      var withTabs = new Indentation(withSpaces).WithTabs(_usesOfTabs.NearestTo(lineOfTheOriginal), isAlignedToTabs).Written;
      var parts = withTabs == withSpaces ? Parts(indentation, howMuchFurtherOnItWas: null) : before is {} retained ? Retain(retained, withTabs) : [withTabs];
      return new WrittenLine(start, indentation, withTabs, [..parts, ..Parts(indentation with { Start = indentation.End, End = endOfLine }, howMuchFurtherOnItWas: null)]);
   }

   ///<summary>Writes <paramref name="written"/> in place of the text in <paramref name="before"/>, of which it retains what is the same at either end.</summary>
   IReadOnlyList<MarkdownPart> Retain(SourceRange before, string written)
   {
      var source = Source.AsSpan(before.Start, before.Length);
      var sameAtTheStart = source.CommonPrefixLength(written);
      var sameAtTheEnd = 0;
      while(sameAtTheEnd < Math.Min(source.Length, written.Length) - sameAtTheStart && source[^(sameAtTheEnd + 1)] == written[^(sameAtTheEnd + 1)]) sameAtTheEnd++;

      return [before with { End = before.Start + sameAtTheStart }, written[sameAtTheStart..^sameAtTheEnd], before with { Start = before.End - sameAtTheEnd }];
   }

   ///<summary>What is in <paramref name="afterwards"/>, a stretch of the text after the change, as parts of the text with the tabs. What was a tab is the spaces in place of it, unless it is where it was on its line.</summary>
   ///<param name="afterwards">The stretch.</param>
   ///<param name="howMuchFurtherOnItWas">How much further on each character was before the change that is as far in on its line as it was. Null when that isn't known of any.</param>
   IReadOnlyList<MarkdownPart> Parts(SourceRange afterwards, int? howMuchFurtherOnItWas)
   {
      var (parts, start) = (new List<MarkdownPart>(), afterwards.Start);
      foreach(var part in _change.PartsIn(afterwards))
      {
         if(part.Retained is {} retained) parts.AddRange(_tabs.PartsOfTheOriginalIn(retained, isAsFarIn: retained.Start - start == howMuchFurtherOnItWas));
         else parts.Add(part);

         start += part.Length;
      }

      return parts;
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

   ///<summary>A line as it's written with tabs.</summary>
   ///<param name="Start">Where it starts there.</param>
   ///<param name="Indentation">What is before its text in the text with spaces after the change.</param>
   ///<param name="WrittenIndentation">What is written in place of that.</param>
   ///<param name="Parts">What is written of the line, with its line break.</param>
   sealed record WrittenLine(int Start, SourceRange Indentation, string WrittenIndentation, IReadOnlyList<MarkdownPart> Parts)
   {
      internal int Length => Parts.Sum(it => it.Length);
   }
}
