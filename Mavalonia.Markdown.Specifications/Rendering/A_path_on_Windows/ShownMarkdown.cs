using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

///<summary>Lets specifications say what is shown of markdown with a path in it, which is the same where the markdown is written and where it's only read.</summary>
static class ShownMarkdown
{
   internal static IReadOnlyList<MarkdownDialect> Dialects => [MarkdownDialect.ForEditing, MarkdownDialect.ForReading];

   ///<summary>What is shown of <paramref name="markdown"/>, with its formatting. Each block is on a line of its own.</summary>
   internal static string Of(string markdown) =>
      string.Join("\n--- but where it's only read ---\n",
                  Dialects.Select(dialect => string.Join('\n', RenderedMarkdown.Of(markdown, dialect).Blocks.Select(it => it.Text.DescribedWithFormatting))).Distinct());
}
