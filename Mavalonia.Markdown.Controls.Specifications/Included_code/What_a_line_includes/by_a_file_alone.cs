using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class by_a_file_alone
{
   [XFOnUIThread] public void is_all_of_the_file() => ShownOf("", WithRegions).Must().Be(WithRegions);
   [XFOnUIThread] public void has_no_empty_line_for_the_line_break_that_ends_the_file() => ShownOf("", "a\nb\n").Must().Be("a\nb");
   [XFOnUIThread] public void leads_to_the_file() => TargetOf("", WithRegions).Must().Be("f.cs");
   [XFOnUIThread] public void takes_no_heed_of_what_says_only_how_it_is_to_look() => ShownOf("?highlight=1", "a\nb").Must().Be("a\nb");
   [XFOnUIThread] public void says_that_there_is_no_such_file() => ShownBy("[!code-csharp[](g.cs)]", "").Must().Be("There is no file g.cs that can be shown");
   [XFOnUIThread] public void leads_to_the_file_when_there_is_no_such_file() => TargetOfTheLine("[!code-csharp[](g.cs#a)]", "").Must().Be("g.cs");
}
