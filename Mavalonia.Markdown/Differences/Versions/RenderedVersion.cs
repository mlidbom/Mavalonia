using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Differences.Versions;

///<summary>A version of a markdown text, as a person sees it when it is rendered.</summary>
class RenderedVersion
{
   readonly PlainText _text;

   public RenderedVersion(string markdown)
   {
      Markdown = markdown;
      var rendered = RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading);
      _text = rendered.PlainText;
      Lines = markdown.Length == 0 ? [] : [..new RenderedLineReader(rendered).ReadLines()];
   }

   public string Markdown { get; }

   ///<summary>From the first to the last. An empty text has none.</summary>
   public IReadOnlyList<RenderedLine> Lines { get; }

   public LineSpan AllLines => new(0, Lines.Count);

   public IReadOnlyList<RenderedLine> GetLines(LineSpan lines) => [..Lines.Skip(lines.Start).Take(lines.Count)];

   ///<returns>The text from the start of the first of the <paramref name="lines"/> to the end of the last.</returns>
   ///<param name="lines">At least one.</param>
   public PlainTextRange GetRange(LineSpan lines)
   {
      var start = Lines[lines.Start].Range.Start;
      return new PlainTextRange(start, Lines[lines.End - 1].Range.End - start);
   }

   public string GetText(PlainTextRange range) => _text.Value.Substring(range.Start, range.Length);
}
