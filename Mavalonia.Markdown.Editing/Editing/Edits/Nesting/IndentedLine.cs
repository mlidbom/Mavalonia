using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>A line whose indentation is measured in columns, as CommonMark does: a tab goes on to the next column that is a multiple of four.</summary>
class IndentedLine
{
   const int ColumnsOfATab = 4;

   readonly string _source;
   readonly int _start;
   readonly int _startOfTheIndentation;
   readonly int _startOfTheText;
   readonly int _end;

   IndentedLine(string source, int start, int startOfTheIndentation, int end)
   {
      _source = source;
      _start = start;
      _startOfTheIndentation = startOfTheIndentation;
      _startOfTheText = Math.Min(end, source.SkipSpaces(startOfTheIndentation));
      _end = end;
   }

   ///<summary>The line that starts at <paramref name="start"/>, as far as <paramref name="end"/>. What is before its text inside <paramref name="containers"/>, but for the marks of quotes, is its indentation.</summary>
   internal static IndentedLine At(string source, int start, BlockContainers containers, int end)
   {
      var endOfLine = Math.Min(end, source.EndOfLineAt(start));
      return new IndentedLine(source, start, Math.Min(endOfLine, EndOfTheMarksOfQuotes()), endOfLine);

      int EndOfTheMarksOfQuotes() => containers.OutermostFirst.OfType<Quote>().Aggregate(start, (offset, _) => SkipTheMarkOfAQuote(offset));

      int SkipTheMarkOfAQuote(int offset)
      {
         var mark = source.SkipSpaces(offset);
         if(mark >= endOfLine || source[mark] != '>') return offset;

         return mark + 1 < endOfLine && source[mark + 1] == ' ' ? mark + 2 : mark + 1;
      }
   }

   ///<summary>The line that <paramref name="block"/> starts on, as far as the block.</summary>
   internal static IndentedLine Of(RenderedBlock block, RenderedMarkdown rendered, BlockContainers containers) => At(rendered.Source, rendered.Source.StartOfLineAt(block.Source.Start), containers, block.Source.Start);

   internal bool IsBlank => _startOfTheText == _end;

   ///<summary>The column that its text starts at.</summary>
   internal int Column => ColumnAt(_startOfTheText);

   ///<summary>The first column that its text can start at.</summary>
   internal int FirstColumn => ColumnAt(_startOfTheIndentation);

   ///<summary>The columns that its text can start at with all of the indentation that it has, or a part of it.</summary>
   internal IEnumerable<int> ColumnsInItsIndentation => OffsetsInItsIndentation.Select(ColumnAt);

   internal bool IsIndentedWithTabs => _source.AsSpan(_startOfTheIndentation.._startOfTheText).Contains('\t');

   internal IReadOnlyList<MarkdownPart> AsItIs => [new SourceRange(_start, _end)];

   ///<summary>The line with its text at <paramref name="column"/>, which isn't after its own. It retains as much of its indentation as there is room for.</summary>
   internal IReadOnlyList<MarkdownPart> WithItsTextAt(int column)
   {
      var endOfWhatIsRetained = OffsetsInItsIndentation.Last(it => ColumnAt(it) <= column);
      return [new SourceRange(_start, endOfWhatIsRetained), new string(' ', column - ColumnAt(endOfWhatIsRetained)), new SourceRange(_startOfTheText, _end)];
   }

   ///<summary>From where it starts to where the text does.</summary>
   IEnumerable<int> OffsetsInItsIndentation => Enumerable.Range(_startOfTheIndentation, _startOfTheText - _startOfTheIndentation + 1);

   int ColumnAt(int offset)
   {
      var column = 0;
      foreach(var character in _source.AsSpan(_start..offset)) column += character == '\t' ? ColumnsOfATab - column % ColumnsOfATab : 1;
      return column;
   }
}
