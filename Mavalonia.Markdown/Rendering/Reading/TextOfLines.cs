using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Text that is shown just as it is written, line by line.</summary>
static class TextOfLines
{
   ///<summary>The text of <paramref name="lines"/>, of which there must be at least one. What is between two lines stands for the line break.</summary>
   internal static RenderedText Read(string markdown, IReadOnlyList<SourceRange> lines, TextFormatting formatting) => Read(markdown, [..lines.Select(it => new TextOfALine(LineColumn.At(markdown, it.Start), it.End))], formatting);

   ///<summary>As the other, for lines whose text may start inside a tab.</summary>
   internal static RenderedText Read(string markdown, IReadOnlyList<TextOfALine> lines, TextFormatting formatting)
   {
      var chars = lines.SelectMany((line, index) => index == 0 ? CharsOf(line) : CharsOf(line).Prepend(LineBreakBetween(lines[index - 1], line)));
      return new RenderedText([..chars], [], new SourceRange(lines[0].Start.Offset, lines[^1].End));

      IEnumerable<RenderedChar> CharsOf(TextOfALine line)
      {
         var start = line.Start.Offset;
         var countOfSpaces = line.Start.ColumnsLeftOfATab(markdown);
         return countOfSpaces == 0 ? CharsBetween(start, line.End) : Enumerable.Repeat(CharAt(start) with { Value = ' ' }, countOfSpaces).Concat(CharsBetween(start + 1, line.End));
      }

      IEnumerable<RenderedChar> CharsBetween(int start, int end) => Enumerable.Range(start, end - start).Select(CharAt);
      RenderedChar CharAt(int offset) => new(markdown[offset], new SourceRange(offset, offset + 1), formatting);
      RenderedChar LineBreakBetween(TextOfALine line, TextOfALine next) => new('\n', new SourceRange(line.End, next.Start.Offset), formatting);
   }
}
