using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Xunit;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>
/// Where an image is: <see cref="Mavalonia.Markdown.Rendering.Texts.InlineImage.Source"/>.<br/>
/// A path on Windows, which starts with a drive letter, such as <c>C:\</c>, is read as written, as <see cref="Where_a_link_leads"/> is.
///</summary>
public class Where_an_image_is
{
   static string? SourceOf(string markdown) => RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).Blocks.Single().Text.Chars[0].Formatting.Image?.Source;

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_that_starts_with_a_drive_letter_as_written(string path) => SourceOf($"![a]({path})").Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_that_starts_with_a_drive_letter_as_written_in_angle_brackets(string path) => SourceOf($"![a](<{path}>)").Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_that_starts_with_a_drive_letter_as_written_in_the_definition_of_the_image(string path) => SourceOf($"![a][b]\n\n[b]: {path}").Must().Be(path);

   [XF] public void is_a_URL_without_the_backslashes_that_escape_its_chars() => SourceOf(@"![a](https://example.org/a\_b.png)").Must().Be("https://example.org/a_b.png");
}
