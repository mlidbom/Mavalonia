using Compze.Must;
using Xunit;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class text_beside
{
   [Theory]
   [InlineData(@"snake\_case", "snake_case")]
   [InlineData(@"src\_old", "src_old")]
   [InlineData(@"\*not italic\*", "*not italic*")]
   [InlineData(@"C:\Program Files\_old", @"C:\Program Files_old")]
   [InlineData(@"C:\_a \_b", @"C:\_a _b")]
   [InlineData(@"""C:\_a""\_b", @"""C:\_a""_b")]
   public void a_backslash_before_punctuation_escapes_it(string markdown, string shown) => Of(markdown).Must().Be(shown);
}
