using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Xunit;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>
/// <see cref="Mavalonia.Markdown.Rendering.Texts.InlineImage.Source"/> follows the same rules for paths on Windows as <see cref="Where_a_link_leads"/>.
///</summary>
public class Where_an_image_is
{
   static string? SourceOf(string markdown) => RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).Blocks.Single().Text.Chars[0].Formatting.Image?.Source;

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_when_reading(string path) => SourceOf($"![a]({path})").Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_in_angle_brackets(string path) => SourceOf($"![a](<{path}>)").Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_in_the_definition_of_the_image(string path) => SourceOf($"![a][b]\n\n[b]: {path}").Must().Be(path);

   [XF] public void is_a_URL_without_the_backslashes_that_escape_its_chars() => SourceOf(@"![a](https://example.org/a\_b.png)").Must().Be("https://example.org/a_b.png");
}
