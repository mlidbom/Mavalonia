using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class that_would_start
{
   [XF] public void in_the_middle_of_a_word_is_none() => Of(@"ab:\_c a.\_c a~\_c $env:\_c a%b%\_c").Must().Be("ab:_c a._c a~_c $env:_c a%b%_c");
   [XF] public void after_a_letter_a_digit_or_an_underscore_in_a_word_is_none() => Of(@"aC:\_b 1C:\_b a_C:\_b a\_C:\_b").Must().Be("aC:_b 1C:_b a_C:_b a_C:_b");
   [XF] public void with_a_dot_or_a_tilde_after_an_equals_sign_or_a_colon_is_none() => Of(@"a=.\* b=..\_c d:.\_e f=~\_g").Must().Be("a=.* b=.._c d:._e f=~_g");
   [XF] public void with_an_asterisk_and_a_dot_is_none_as_that_is_any_file() => Of(@"*.\* and \*.\*").Must().Be("*.* and *.*");
   [XF] public void with_the_markup_of_struck_through_text_is_none() => Of(@"~~\_a~~").Must().Be("[Strikethrough: _a]");
   [XF] public void with_a_server_that_nothing_is_on_is_none() => Of(@"\\server \\server\\_a").Must().Be(@"\server \server\_a");
   [XF] public void with_the_brackets_of_LaTeX_is_none() => Of(@"\\(a\_1\\)").Must().Be(@"\(a_1\)");
}
