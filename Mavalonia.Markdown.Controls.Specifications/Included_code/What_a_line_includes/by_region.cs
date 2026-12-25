using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class by_region
{
   [XFOnUIThread] public void is_the_code_between_the_start_and_the_end_of_the_region() => ShownOf("#two", WithRegions).Must().Be("c");
   [XFOnUIThread] public void leaves_out_the_lines_that_mark_a_region_in_it() => ShownOf("#one", WithRegions).Must().Be("b\nc\nd");
   [XFOnUIThread] public void leads_to_the_lines_of_the_region() => TargetOf("#one", WithRegions).Must().Be("f.cs#L3-L7");
   [XFOnUIThread] public void leads_to_the_line_of_a_region_of_one_line() => TargetOf("#two", WithRegions).Must().Be("f.cs#L5-L5");
   [XFOnUIThread] public void takes_no_heed_of_capital_letters() => ShownOf("#TWO", WithRegions).Must().Be("c");
   [XFOnUIThread] public void may_be_said_as_an_option() => ShownOf("?name=two", WithRegions).Must().Be("c");
   [XFOnUIThread] public void pairs_the_end_of_a_region_without_a_name_with_its_start() => ShownOf("#a", "#region a\nb\n#region\nc\n#endregion\nd\n#endregion\ne").Must().Be("b\nc\nd");
   [XFOnUIThread] public void finds_a_region_whose_name_has_spaces_or_hyphens() => ShownOf("#a-b c", "#region a-b c\nd\n#endregion").Must().Be("d");
   [XFOnUIThread] public void finds_a_region_of_Visual_Basic() => ShownOf("#a", "#Region \"a\"\nb\n#End Region").Must().Be("b");
   [XFOnUIThread] public void finds_a_region_in_a_file_with_the_line_breaks_of_Windows() => ShownOf("#a", "#region a\r\nb\r\nc\r\n#endregion\r\n").Must().Be("b\nc");
   [XFOnUIThread] public void is_nothing_of_a_region_without_code() => ShownOf("#a", "#region a\n#endregion").Must().Be("");
   [XFOnUIThread] public void says_that_there_is_no_such_region() => ShownOf("#three", WithRegions).Must().Be("f.cs has no region or tag three");
   [XFOnUIThread] public void says_so_of_a_region_that_does_not_end() => ShownOf("#a", "#region a\nb").Must().Be("f.cs has no region or tag a");
   [XFOnUIThread] public void leads_to_the_file_when_there_is_no_such_region() => TargetOf("#three", WithRegions).Must().Be("f.cs");
}
