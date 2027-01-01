using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Text that is shown just as it is written, line by line.</summary>
static class TextOfLines
{
   ///<summary>The text of <paramref name="lines"/>, of which there must be at least one. What is between two lines stands for the line break.</summary>
   internal static RenderedText Read(string markdown, IReadOnlyList<SourceRange> lines, TextFormatting formatting) => Read(markdown, [..lines.Select(it => (LineColumn.At(markdown, it.Start), it.End))], formatting);

   ///<summary>As the other, for lines that may start inside a tab. What is left of that is shown as spaces.</summary>
   internal static RenderedText Read(string markdown, IReadOnlyList<(LineColumn Start, int End)> lines, TextFormatting formatting)
   {
      var chars = lines.SelectMany((line, index) => index == 0 ? CharsOf(line.Start, line.End) : CharsOf(line.Start, line.End).Prepend(LineBreakBetween(lines[index - 1].End, line.Start.Offset)));
      return new RenderedText([..chars], [], new SourceRange(lines[0].Start.Offset, lines[^1].End));

      IEnumerable<RenderedChar> CharsOf(LineColumn start, int end)
      {
         var countOfSpaces = start.ColumnsLeftOfATab(markdown);
         return countOfSpaces == 0 ? CharsBetween(start.Offset, end) : Enumerable.Repeat(CharAt(start.Offset) with { Value = ' ' }, countOfSpaces).Concat(CharsBetween(start.Offset + 1, end));
      }

      IEnumerable<RenderedChar> CharsBetween(int start, int end) => Enumerable.Range(start, end - start).Select(CharAt);
      RenderedChar CharAt(int offset) => new(markdown[offset], new SourceRange(offset, offset + 1), formatting);
      RenderedChar LineBreakBetween(int endOfLine, int startOfNext) => new('\n', new SourceRange(endOfLine, startOfNext), formatting);
   }
}
