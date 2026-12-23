using Compze.Must;
using Compze.xUnitBDD;
using Xunit;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class whose_backslashes_are_escaped
{
   [Theory]
   [InlineData(@"C:\\Dev\\_x", @"C:\Dev\_x")]
   [InlineData(@"C:\\Dev\\\_x", @"C:\Dev\_x")]
   [InlineData(@"C:\\my\_dir\\x", @"C:\my_dir\x")]
   [InlineData(@"C\:\\my\_dir", @"C:\my_dir")]
   [InlineData(@"path=C:\\my\_dir", @"path=C:\my_dir")]
   [InlineData(@"_C:\\my\_dir_", @"[Italic: C:\my_dir]")]
   [InlineData(@"\\\\server\\\_share", @"\\server\_share")]
   [InlineData(@".\\\_x", @".\_x")]
   [InlineData(@"C:\Dev\\_x", @"C:\Dev\_x")]
   [InlineData(@"C:\Dev\\\_x", @"C:\Dev\_x")]
   public void shows_one_for_each_two(string markdown, string shown) => Of(markdown).Must().Be(shown);

   [XF] public void can_have_a_part_that_is_bold() => Of(@"C:\Dev\\**_x**\_y").Must().Be(@"C:\Dev\[Bold: _x]\_y");
   [XF] public void at_the_start_with_three_shows_the_two_of_a_server() => Of(@"\\\server\_share").Must().Be(@"\\server\_share");
}
