using System.Text;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>A markdown text in which the tabs that its lines are indented with are spaces, for an edit to be worked out in: each column of the indentation is a character there.</summary>
class ExpandedTabs
{
   ///<summary>In the order of the text.</summary>
   readonly IReadOnlyList<ExpandedTab> _tabs;

   ExpandedTabs(RenderedMarkdown original, IndentationOfLines indentation, IReadOnlyList<ExpandedTab> tabs, RenderedMarkdown rendered)
   {
      Original = original;
      IndentationOfTheOriginal = indentation;
      _tabs = tabs;
      Rendered = rendered;
   }

   ///<summary><paramref name="markdown"/>, with spaces in place of the tabs that its lines are indented with: for other text to be written before them, which a tab would not be moved by as the text after it is.</summary>
   internal static string In(string markdown) => Of(RenderedMarkdown.Of(markdown))?.Rendered.Source ?? markdown;

   ///<summary>The same range as <paramref name="selected"/>, of the text with spaces in place of the tabs that its lines are indented with.</summary>
   internal static RenderedRange In(RenderedRange selected) => Of(selected.Rendered) is {} tabs ? selected.ByNumbers.In(tabs.Rendered) : selected;

   //performance: In a single list of 3,000 lines that are indented with tabs, a letter typed took 43 ms rather than 9: all of the list is rendered with spaces first, and with the tabs again for the result.
   ///<summary>Those of <paramref name="original"/>. Null when none of its lines is indented with a tab, and when it isn't shown the same with spaces.</summary>
   internal static ExpandedTabs? Of(RenderedMarkdown original)
   {
      if(!original.Source.Contains('\t', StringComparison.Ordinal)) return null;

      var indentation = new IndentationOfLines(original);
      var tabs = TabsIn(original.Source, indentation).ToList();
      if(tabs.Count == 0) return null;

      var rendered = RenderedMarkdown.Of(SourceWithSpaces(), DialectWithSpaces());
      return rendered.LooksLike(original) ? new ExpandedTabs(original, indentation, tabs, rendered) : null;

      string SourceWithSpaces()
      {
         var (source, end) = (new StringBuilder(), 0);
         foreach(var tab in tabs)
         {
            source.Append(original.Source, end, tab.Offset - end).Append(' ', tab.Spaces.Length);
            end = tab.OffsetAfterIt;
         }

         return source.Append(original.Source, end, original.Source.Length - end).ToString();
      }

      MarkdownDialect DialectWithSpaces() => tabs.Aggregate(original.Dialect, (dialect, tab) => dialect.AfterReplacing(new SourceRange(tab.Spaces.Start, tab.Spaces.Start + 1), tab.Spaces.Length));
   }

   static IEnumerable<ExpandedTab> TabsIn(string source, IndentationOfLines indentation)
   {
      var added = 0;
      for(var offset = source.IndexOf('\t', StringComparison.Ordinal); offset >= 0;)
      {
         var line = indentation.Of(source.StartOfLineAt(offset));
         for(var column = LineColumn.At(source, offset); column.Offset < line.End; column = column.AfterTheCharacter(source))
         {
            if(source[column.Offset] != '\t') continue;

            var width = column.AfterTheCharacter(source).Number - column.Number;
            yield return new ExpandedTab(column.Offset, new SourceRange(column.Offset + added, column.Offset + added + width));
            added += width - 1;
         }

         offset = source.IndexOf('\t', source.EndOfLineAt(offset), StringComparison.Ordinal);
      }
   }

   ///<summary>The text as it is.</summary>
   internal RenderedMarkdown Original { get; }

   internal IndentationOfLines IndentationOfTheOriginal { get; }

   ///<summary>The text with spaces in place of the tabs.</summary>
   internal RenderedMarkdown Rendered { get; }

   ///<summary>Where <paramref name="offset"/> of the <see cref="Original"/> is in what is <see cref="Rendered"/>.</summary>
   internal int Expand(int offset) => LastTab(it => it.Offset < offset) is {} tab ? tab.Spaces.End + offset - tab.OffsetAfterIt : offset;

   ///<summary>Where <paramref name="stretch"/> of the <see cref="Original"/> is in what is <see cref="Rendered"/>.</summary>
   internal SourceRange Expand(SourceRange stretch) => new(Expand(stretch.Start), Expand(stretch.End));

   ///<summary>The caret in what is <see cref="Rendered"/> that is shown where <paramref name="caret"/> is in the <see cref="Original"/>.</summary>
   ///<remarks>The start of code that starts inside a tab is before the tab, but not before all of its spaces.</remarks>
   internal Caret Expand(Caret caret)
   {
      var (expanded, shownAt) = (new Caret(Rendered, Expand(caret.Offset)), Original.NumbersOf(caret.Position));
      return Rendered.NumbersOf(expanded.Position) == shownAt ? expanded : new Caret(Rendered, Rendered.PositionNearestTo(shownAt).Offset);
   }

   ///<summary>The stretch of the <see cref="Original"/> that is at <paramref name="expanded"/> in what is <see cref="Rendered"/>, with all of a tab that only some of the spaces of are there.</summary>
   internal SourceRange InTheOriginal(SourceRange expanded) => new(InTheOriginal(expanded.Start, it => it.Offset), InTheOriginal(expanded.End, it => it.OffsetAfterIt));

   ///<summary>Where <paramref name="expanded"/>, an offset of what is <see cref="Rendered"/>, is in the <see cref="Original"/>. Inside a tab, it's after that.</summary>
   internal int InTheOriginal(int expanded) => InTheOriginal(expanded, it => it.OffsetAfterIt);

   ///<summary>What is in <paramref name="expanded"/>, a stretch of what is <see cref="Rendered"/>: stretches of the <see cref="Original"/>, and, in place of each tab, its spaces there.</summary>
   internal IEnumerable<MarkdownPart> PartsOfTheOriginalIn(SourceRange expanded)
   {
      var start = expanded.Start;
      for(var number = _tabs.BinarySearchForTheFirst(it => it.Spaces.End > expanded.Start); number < _tabs.Count && _tabs[number].Spaces.Start < expanded.End; number++)
      {
         var spaces = _tabs[number].Spaces;
         if(start < spaces.Start) yield return new SourceRange(InTheOriginal(start), _tabs[number].Offset);

         var end = Math.Min(spaces.End, expanded.End);
         yield return new string(' ', end - Math.Max(start, spaces.Start));
         start = end;
      }

      if(start < expanded.End) yield return new SourceRange(InTheOriginal(start), InTheOriginal(expanded.End));
   }

   ///<summary>Where the spaces of the last tab end that all of is in <paramref name="expanded"/>, a stretch of what is <see cref="Rendered"/>. Null when there is none.</summary>
   internal int? EndOfTheLastTabIn(SourceRange expanded) => LastTab(it => it.Spaces.End <= expanded.End) is {} tab && tab.Spaces.Start >= expanded.Start ? tab.Spaces.End : null;

   int InTheOriginal(int expanded, Func<ExpandedTab, int> insideATab)
   {
      if(LastTab(it => it.Spaces.Start < expanded) is not {} tab) return expanded;
      return expanded < tab.Spaces.End ? insideATab(tab) : tab.OffsetAfterIt + expanded - tab.Spaces.End;
   }

   ///<summary>The last one that <paramref name="isBefore"/> is true of, which is true of all before that too. Null when there is none.</summary>
   ExpandedTab? LastTab(Func<ExpandedTab, bool> isBefore) => _tabs.BinarySearchForTheFirst(it => !isBefore(it)) is var count and > 0 ? _tabs[count - 1] : null;

   ///<summary>A tab, and the spaces in place of it.</summary>
   ///<param name="Offset">Where the tab is in the original.</param>
   ///<param name="Spaces">Where the spaces are in the text with them.</param>
   readonly record struct ExpandedTab(int Offset, SourceRange Spaces)
   {
      internal int OffsetAfterIt => Offset + 1;
   }
}
