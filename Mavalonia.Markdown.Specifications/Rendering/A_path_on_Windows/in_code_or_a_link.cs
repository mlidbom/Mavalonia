using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class in_code_or_a_link
{
   [XF] public void in_code_is_shown_as_it_is_written() => Of(@"`C:\_a\` `C:\\_a`").Must().Be(@"[Code: C:\_a\] [Code: C:\\_a]");
   [XF] public void that_a_link_leads_to_is_as_it_is_written() => Of(@"[a](C:\_a)").Must().Be(@"[link to C:\_a: a]");
   [XF] public void right_after_code_that_it_starts_in_is_none() => Of(@"`C:\a`\_b").Must().Be(@"[Code: C:\a]_b");
}
