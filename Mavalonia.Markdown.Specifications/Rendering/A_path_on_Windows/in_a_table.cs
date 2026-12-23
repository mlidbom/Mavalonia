using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class in_a_table
{
   static string Cells(string row) => Of(row + "\n|---|---|");

   [XF] public void is_shown_in_a_cell() => Cells(@"| C:\_a | **D:\_b\** |").Must().Be("C:\\_a\n[Bold: D:\\_b\\]");
   [XF] public void is_shown_in_a_cell_without_spaces() => Cells(@"|C:\_a|D:\_b|").Must().Be("C:\\_a\nD:\\_b");
   [XF] public void leaves_a_pipe_that_is_escaped_in_the_cell() => Cells(@"| C:\a\|b | c |").Must().Be("C:\\a|b\nc");
   [XF] public void leaves_a_pipe_that_is_escaped_after_the_backslash_that_it_ends_in_in_the_cell() => Cells(@"| C:\a\\\|b | c |").Must().Be("C:\\a\\|b\nc");
   [XF] public void shows_a_backslash_before_a_pipe_where_there_is_no_table() => Of(@"dir C:\_a\|sort").Must().Be(@"dir C:\_a\|sort");
}
