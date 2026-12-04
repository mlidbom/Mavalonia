using Compze.Must;
using Mavalonia.Markdown.Rendering;
using Xunit;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>
/// <see cref="Mavalonia.Markdown.Rendering.Texts.Link.Target"/> preserves the backslashes in a path on Windows.<br/>
/// Other destinations follow the usual Markdown escape rules.
///</summary>
public class Where_a_link_leads
{
   static string? TargetOf(string markdown, MarkdownDialect dialect) => RenderedMarkdown.Of(markdown, dialect).Blocks.Single().Text.Chars[0].Formatting.Link?.Target;

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_when_reading(string path) => TargetOf($"[a]({path})", MarkdownDialect.ForReading).Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_when_editing(string path) => TargetOf($"[a]({path})", MarkdownDialect.ForEditing).Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_in_angle_brackets(string path) => TargetOf($"[a](<{path}>)", MarkdownDialect.ForReading).Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_a_path_on_Windows_as_written_in_the_definition_of_the_link(string path) => TargetOf($"[a][b]\n\n[b]: {path}", MarkdownDialect.ForReading).Must().Be(path);

   [Theory]
   [InlineData(@"https://example.org/a\_b", "https://example.org/a_b")]
   [InlineData(@"//server/share/a\_b", "//server/share/a_b")]
   [InlineData(@"folder\_notes.md", "folder_notes.md")]
   [InlineData(@"\\server", @"\server")]
   [InlineData(@"\\server\\_notes.md", @"\server\_notes.md")]
   public void follows_CommonMark_escapes_without_a_Windows_path_prefix(string destination, string expected) =>
      TargetOf($"[a]({destination})", MarkdownDialect.ForReading).Must().Be(expected);
}
