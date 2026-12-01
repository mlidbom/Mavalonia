using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Xunit;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>
/// Where a link leads: <see cref="Mavalonia.Markdown.Rendering.Texts.Link.Target"/>.<br/>
/// A path on Windows, which starts with a drive letter, such as <c>C:\</c>, is read as written. CommonMark reads a backslash before punctuation as an escape,
/// which would take the backslash out of the path.
///</summary>
public class Where_a_link_leads
{
   static string? TargetOf(string markdown) => RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).Blocks.Single().Text.Chars[0].Formatting.Link?.Target;

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_that_starts_with_a_drive_letter_as_written(string path) => TargetOf($"[a]({path})").Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_that_starts_with_a_drive_letter_as_written_in_angle_brackets(string path) => TargetOf($"[a](<{path}>)").Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_that_starts_with_a_drive_letter_as_written_in_the_definition_of_the_link(string path) => TargetOf($"[a][b]\n\n[b]: {path}").Must().Be(path);

   [XF] public void is_a_URL_without_the_backslashes_that_escape_its_chars() => TargetOf(@"[a](https://example.org/a\_b)").Must().Be("https://example.org/a_b");
}
