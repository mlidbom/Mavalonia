using Compze.Must;
using Compze.xUnitBDD;
using Xunit;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class that_ends_in_a_backslash
{
   [Theory]
   [InlineData(")")]
   [InlineData(").")]
   [InlineData(".")]
   [InlineData(",")]
   [InlineData(": b")]
   [InlineData("\"")]
   [InlineData("'")]
   [InlineData("]")]
   [InlineData("}")]
   [InlineData("!")]
   [InlineData("…")]
   [InlineData("\nb")]
   public void shows_it_before_what_follows_the_path(string after) => Of($@"C:\a\{after}").Must().Be($@"C:\a\{after}");

   [XF] public void ends_the_markup_that_it_is_in() => Of(@"**C:\a\** *C:\a\* _C:\a\_ ~~C:\a\~~ ***C:\a\***").Must().Be(@"[Bold: C:\a\] [Italic: C:\a\] [Italic: C:\a\] [Strikethrough: C:\a\] [Bold, Italic: C:\a\]");
   [XF] public void ends_the_markup_that_starts_before_other_words() => Of(@"a **b C:\a\** c").Must().Be(@"a [Bold: b C:\a\] c");
   [XF] public void ends_the_markup_that_it_is_in_before_punctuation() => Of(@"(**C:\a\**), **C:\b\**. **C:\c\**: **C:\d\**—e").Must().Be(@"([Bold: C:\a\]), [Bold: C:\b\]. [Bold: C:\c\]: [Bold: C:\d\]—e");
   [XF] public void ends_the_label_of_a_link() => Of(@"[C:\a\](b)").Must().Be(@"[link to b: C:\a\]");
   [XF] public void ends_the_formatted_label_of_a_link() => Of(@"[**C:\a\**](b)").Must().Be(@"[Bold, link to b: C:\a\]");
   [XF] public void starts_no_markup() => Of(@"C:\a\* b* C:\a\*""b""*").Must().Be(@"C:\a\* b* C:\a\*""b""*");
   [XF] public void ends_no_markup_at_the_asterisk_of_any_file() => Of(@"Delete *.log in C:\a\* and D:\b\*, not *C:\c\*").Must().Be(@"Delete *.log in C:\a\* and D:\b\*, not [Italic: C:\c\]");
   [XF] public void ends_no_markup_that_has_ended() => Of(@"*b* C:\a\* c **d** C:\a\**").Must().Be(@"[Italic: b] C:\a\* c [Bold: d] C:\a\**");
   [XF] public void ends_no_markup_at_a_tilde_alone() => Of(@"~~a C:\b\~ c~~").Must().Be(@"[Strikethrough: a C:\b\~ c]");
   [XF] public void is_shown_before_code() => Of(@"C:\a\`b`").Must().Be(@"C:\a\[Code: b]");
}
