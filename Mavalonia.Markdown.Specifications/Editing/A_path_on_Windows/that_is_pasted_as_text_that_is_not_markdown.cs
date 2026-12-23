using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Html;
using Mavalonia.Markdown.Specifications.Rendering;
using Xunit;
using static Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows.ShownAfter;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

public class that_is_pasted_as_text_that_is_not_markdown
{
   ///<summary>What is not markdown is written as markdown in the same way whether it's pasted as text or as rich text.</summary>
   static string Written(string text) => CopiedHtml.Parse($"<p>{text.Replace("&", "&amp;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal)}</p>").Markdown;

   static string ShownOfWritten(string text) => Shown("‸" + Written(text));

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_written_as_it_is(string path) => Written(path).Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_written_as_it_is_beside_text_that_has_to_be_escaped(string path) => Written($"a *b* {path}").Must().Be($@"a \*b\* {path}");

   [XF] public void is_written_as_it_is_after_what_would_start_a_list() => Written(@"- C:\Dev\_a").Must().Be(@"\- C:\Dev\_a");
   [XF] public void is_written_as_it_is_at_the_start_of_a_line_after_one_that_would_start_a_list() => ShownOfWritten("- a\n~\\_b").Must().Be("- a ~\\_b");

   [Theory]
   [InlineData(@"C:\<b>Dev</b>\a", @"C:\[Bold: Dev]\a")]
   [InlineData(@"C:\<b>Dev</b>\_a", @"C:\[Bold: Dev]\_a")]
   [InlineData(@"C:\Dev\<b>_a</b>\_b", @"C:\Dev\[Bold: _a]\_b")]
   [InlineData(@"<b>C:\Dev\</b>_a", @"[Bold: C:\Dev\]_a")]
   [InlineData(@"C:\<a href='https://a.b/'>Dev</a>\a", @"C:\[link to https://a.b/: Dev]\a")]
   [InlineData(@"x \<b>alpha</b>", @"x \[Bold: alpha]")]
   public void keeps_the_formatting_of_a_part_of_it(string html, string shown) => Shown("‸" + CopiedHtml.Parse($"<p>{html}</p>").Markdown).Must().Be(shown);

   [Theory]
   [InlineData(@"*a* C:\\Dev\\_a")]
   [InlineData(@"C:\\Dev\\_a")]
   [InlineData(@"\\\\server\\_a")]
   [InlineData(@"C:\Dev\\_a")]
   [InlineData(@"*C:\Dev\_a*")]
   [InlineData(@"**C:\Dev\**")]
   [InlineData(@"C:\a-*.log and D:\b-*.log")]
   [InlineData(@"(.*) and (.*)")]
   [InlineData(@"*.* and *.*")]
   [InlineData(@"\a_b *c*")]
   [InlineData(@"\\a_b *c*")]
   [InlineData(@"\\server_1\_a *c*")]
   [InlineData(@"[C:\Dev\](b)")]
   [InlineData(@"C:\Dev\`a`")]
   [InlineData(@"C:\my_dir and path=\my_dir *a*")]
   [InlineData(@"path=C:\my_dir\_a, *a*")]
   public void is_shown_as_it_is_whatever_is_in_it_or_beside_it(string text) => ShownOfWritten(text).Must().Be(text);
}
