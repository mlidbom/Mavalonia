using Compze.Must;
using Compze.xUnitBDD;
using Xunit;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class that_starts
{
   [Theory]
   [InlineData(@"C:\_a")]
   [InlineData(@"z:\_a")]
   [InlineData(@"\\server\_a")]
   [InlineData(@"\\server.example.org\_a")]
   [InlineData(@"\\wsl$\_a")]
   [InlineData(@"\\?\C:\_a")]
   [InlineData(@"\\.\_a")]
   [InlineData(@"\\<server>\_a")]
   [InlineData(@"~\_a")]
   [InlineData(@".\_a")]
   [InlineData(@"..\_a")]
   [InlineData(@"..\..\_a")]
   [InlineData(@"%TEMP%\_a")]
   [InlineData(@"%ProgramFiles(x86)%\_a")]
   [InlineData(@"$env:TEMP\_a")]
   [InlineData(@"$Env:LOCALAPPDATA\_a")]
   public void with_what_a_path_on_Windows_starts_with_is_one(string path) => Of(path).Must().Be(path);

   [Theory]
   [InlineData("(", ")")]
   [InlineData("[", "]")]
   [InlineData("{", "}")]
   [InlineData("\"", "\"")]
   [InlineData("'", "'")]
   [InlineData("“", "”")]
   [InlineData("”", "”")]
   [InlineData("‘", "’")]
   [InlineData("«", "»")]
   [InlineData("a\n", "\nb")]
   [InlineData("a\t", "\tb")]
   public void after_a_bracket_a_quote_or_white_space_is_one(string before, string after) => Of($@"{before}C:\_a{after}").Must().Be($@"{before}C:\_a{after}");

   [Theory]
   [InlineData(@"path=C:\_a")]
   [InlineData(@"file:C:\_a")]
   [InlineData(@"/out:C:\_a")]
   [InlineData(@"file:///C:\_a")]
   [InlineData(@"a,C:\_a")]
   [InlineData(@"a;C:\_a")]
   [InlineData(@"->C:\_a")]
   [InlineData(@"path=\\server\_a")]
   [InlineData(@"file:\\server\_a")]
   [InlineData(@"path=%TEMP%\_a")]
   [InlineData(@"path:%TEMP%\_a")]
   [InlineData(@"$a=$env:TEMP\_a")]
   [InlineData(@"path:$env:TEMP\_a")]
   public void right_after_what_says_what_it_is_is_one(string markdown) => Of(markdown).Must().Be(markdown);

   [XF] public void right_after_markup_is_one() => Of(@"**C:\_a** *C:\_a* _C:\_a_ ~~C:\_a~~ ***C:\_a***").Must().Be(@"[Bold: C:\_a] [Italic: C:\_a] [Italic: C:\_a] [Strikethrough: C:\_a] [Bold, Italic: C:\_a]");
   [XF] public void with_a_dot_right_after_markup_is_one() => Of(@"**.\_a** _..\_a_ ~~.\_a~~").Must().Be(@"[Bold: .\_a] [Italic: ..\_a] [Strikethrough: .\_a]");
   [XF] public void as_the_label_of_a_link_is_one() => Of(@"[C:\_a](b)").Must().Be(@"[link to b: C:\_a]");
   [XF] public void after_another_in_quotes_is_one() => Of(@"[""C:\_a"",""D:\_b""]").Must().Be(@"[""C:\_a"",""D:\_b""]");
   [XF] public void a_line_a_heading_an_item_of_a_list_or_a_quote_is_one() => Of("C:\\_a\n.\\_b\n\n# C:\\_c\n\n- ~\\_d\n\n>C:\\_e").Must().Be("C:\\_a\n.\\_b\nC:\\_c\n~\\_d\nC:\\_e");
}
