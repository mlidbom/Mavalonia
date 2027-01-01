using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>A line that a change writes anything on, as it is after the change, which was worked out with spaces in place of the tabs: see <see cref="ExpandedTabs"/>.</summary>
class ChangedLine
{
   readonly ExpandedTabs _tabs;
   readonly SourceChange _change;
   readonly SourceRange _indentation;
   readonly int _end;

   ///<param name="tabs">The text before the change.</param>
   ///<param name="change">The change, with spaces.</param>
   ///<param name="start">Where the line starts after it.</param>
   ///<param name="end">Where it ends, with its line break.</param>
   internal ChangedLine(ExpandedTabs tabs, SourceChange change, int start, int end)
   {
      _tabs = tabs;
      _change = change;
      _indentation = new IndentationOfLines(change.After).Of(start);
      _end = end;
      IndentationBefore = FindIndentationBefore();
   }

   string Source => _change.After.Source;

   ///<summary>What was before its text where that was before the change, in the text with the tabs. Null when the text is new.</summary>
   internal SourceRange? IndentationBefore { get; }

   SourceRange? FindIndentationBefore()
   {
      var isBlank = _indentation.End == Source.EndOfLineAt(_indentation.Start);
      var offset = isBlank ? _indentation.End - 1 : _indentation.End; // Without text, the last char of the indentation tells where the line was.
      return offset >= _indentation.Start && _change.OffsetBefore(offset) is {} before ? _tabs.IndentationOfTheOriginal.Of(_tabs.Original.Source.StartOfLineAt(_tabs.InTheOriginal(before))) : null;
   }

   ///<summary>The indentation of a line of the text with the tabs that is as far in as this one is, for this one to have it as it's written. Null when it has to be written anew.</summary>
   internal SourceRange? FindRetainedIndentation() => FindIndentationThatTheChangeRetains() ?? FindIndentationBeforeThatIsTheSame();

   ///<summary>Null when the change doesn't retain all of the indentation, from where a line started.</summary>
   SourceRange? FindIndentationThatTheChangeRetains()
   {
      if(_change.PartsIn(_indentation).ToList() is not [{ Retained: {} retained }]) return null;

      var inTheOriginal = _tabs.InTheOriginal(retained);
      var startsALine = _tabs.Rendered.Source.StartOfLineAt(retained.Start) == retained.Start;
      var hasAllOfItsLastTab = _tabs.Expand(inTheOriginal.End) == retained.End;
      return startsALine && hasAllOfItsLastTab ? inTheOriginal : null;
   }

   ///<summary>Null when the line isn't indented by the same as before, with spaces.</summary>
   ///<remarks>Code may start inside a tab, all of which is in the indentation before. The line has all of the spaces of that tab then.</remarks>
   SourceRange? FindIndentationBeforeThatIsTheSame()
   {
      if(IndentationBefore is not {} before) return null;

      var expanded = _tabs.Expand(before);
      var isAsLong = _indentation.Length == new IndentationOfLines(_tabs.Rendered).Of(expanded.Start).Length;
      return isAsLong && Source.AsSpan(_indentation.Start).StartsWith(expanded.In(_tabs.Rendered.Source)) ? before : null;
   }

   ///<summary>The line with <paramref name="retained"/>, the <see cref="FindRetainedIndentation">indentation</see> of a line of the text with the tabs.</summary>
   internal LineWithTabs WithIndentation(SourceRange retained)
   {
      var expanded = _tabs.Expand(retained);
      var indentation = _indentation with { End = _indentation.Start + expanded.Length };
      return new LineWithTabs(indentation, new Indentation(retained.In(_tabs.Original.Source)), [retained, ..PartsIn(new SourceRange(indentation.End, _end), lineBefore: expanded.Start)]);
   }

   ///<summary>The line with its indentation written with tabs: see <see cref="Indentation.WithTabs"/>.</summary>
   internal LineWithTabs WithTabs(UseOfTabs use, bool isAligned)
   {
      var withSpaces = new Indentation(_indentation.In(Source));
      var withTabs = withSpaces.WithTabs(use, isAligned);
      return new LineWithTabs(_indentation, withTabs, [..PartsOfTheIndentation(), ..PartsIn(new SourceRange(_indentation.End, _end), lineBefore: null)]);

      IEnumerable<MarkdownPart> PartsOfTheIndentation()
      {
         if(withTabs == withSpaces) return PartsIn(_indentation, lineBefore: null);
         return IndentationBefore is {} before ? Rewrite(before, withTabs.Written) : [withTabs.Written];
      }
   }

   ///<summary>Writes <paramref name="written"/> in place of the text in <paramref name="before"/>, of which it retains what is the same at either end.</summary>
   IEnumerable<MarkdownPart> Rewrite(SourceRange before, string written)
   {
      var source = _tabs.Original.Source.AsSpan(before.Start, before.Length);
      var sameAtTheStart = source.CommonPrefixLength(written);
      var sameAtTheEnd = 0;
      while(sameAtTheEnd < Math.Min(source.Length, written.Length) - sameAtTheStart && source[^(sameAtTheEnd + 1)] == written[^(sameAtTheEnd + 1)]) sameAtTheEnd++;

      return [before with { End = before.Start + sameAtTheStart }, written[sameAtTheStart..^sameAtTheEnd], before with { Start = before.End - sameAtTheEnd }];
   }

   ///<summary>What is in <paramref name="stretch"/> of the line, as parts of the text with the tabs. In place of what was a tab are its spaces, unless it's as far in on the line as it was.</summary>
   ///<param name="stretch">The stretch, in the text after the change.</param>
   ///<param name="lineBefore">Where the line starts, in the text with spaces before the change, whose indentation this one retains. Null when it retains none.</param>
   IEnumerable<MarkdownPart> PartsIn(SourceRange stretch, int? lineBefore)
   {
      var start = stretch.Start;
      foreach(var part in _change.PartsIn(stretch))
      {
         if(part.Retained is {} retained)
         {
            var isAsFarIn = retained.Start - lineBefore == start - _indentation.Start;
            foreach(var partOfTheOriginal in _tabs.PartsOfTheOriginalIn(retained, isAsFarIn)) yield return partOfTheOriginal;
         }
         else yield return part;

         start += part.Length;
      }
   }
}
