using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class with_code_that_is_indented
{
   [XFOnUIThread] public void leaves_out_the_indentation_that_all_of_it_has() => ShownOf("", "   a\n      b\n   c").Must().Be("a\n   b\nc");
   [XFOnUIThread] public void leaves_out_tabs_as_it_does_spaces() => ShownOf("", "\ta\n\t\tb").Must().Be("a\n\tb");
   [XFOnUIThread] public void takes_no_heed_of_the_indentation_of_blank_lines() => ShownOf("", "   a\n \n\n   b").Must().Be("a\n\n\nb");
}
