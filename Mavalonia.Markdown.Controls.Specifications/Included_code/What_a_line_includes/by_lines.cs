using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class by_lines
{
   const string Lines = "1\n2\n3\n4\n5";

   [XFOnUIThread] public void is_the_lines_from_the_first_to_the_last() => ShownOf("#L2-L4", Lines).Must().Be("2\n3\n4");
   [XFOnUIThread] public void is_one_line_when_only_one_is_said() => ShownOf("#L2", Lines).Must().Be("2");
   [XFOnUIThread] public void goes_on_to_the_end_of_the_file_when_no_last_line_is_said() => ShownOf("#L4-", Lines).Must().Be("4\n5");
   [XFOnUIThread] public void is_as_much_of_them_as_there_is() => ShownOf("#L4-L9", Lines).Must().Be("4\n5");
   [XFOnUIThread] public void leads_to_the_lines() => TargetOf("#L2-L4", Lines).Must().Be("f.cs#L2-L4");
   [XFOnUIThread] public void leads_to_as_much_of_them_as_there_is() => TargetOf("#L4-L9", Lines).Must().Be("f.cs#L4-L5");
   [XFOnUIThread] public void may_be_said_as_a_start_and_an_end() => ShownOf("?start=2&end=3", Lines).Must().Be("2\n3");
   [XFOnUIThread] public void may_be_said_as_several_ranges() => ShownOf("?range=1-2,4", Lines).Must().Be("1\n2\n4");
   [XFOnUIThread] public void leads_from_the_first_of_several_ranges_to_the_last() => TargetOf("?range=1-2,4", Lines).Must().Be("f.cs#L1-L4");
   [XFOnUIThread] public void shows_the_lines_that_mark_a_region_too() => ShownOf("#L1-L3", "#region a\nb\n#endregion").Must().Be("#region a\nb\n#endregion");
   [XFOnUIThread] public void says_that_there_are_no_such_lines_up_to_the_end() => ShownOf("#L7-", Lines).Must().Be("f.cs has no line 7-");
   [XFOnUIThread] public void says_that_there_are_no_such_lines() => ShownOf("#L7-L9", Lines).Must().Be("f.cs has no line 7-9");
}
