using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class punctuation_after_a_backslash_in
{
   [XF] public void two_paths_is_no_markup_between_them() => Of(@"C:\a\*.cs and D:\b\*.md").Must().Be(@"C:\a\*.cs and D:\b\*.md");
   [XF] public void two_paths_that_end_with_it_is_no_markup_between_them() => Of(@"C:\a\*, D:\b\* and (E:\c\*)").Must().Be(@"C:\a\*, D:\b\* and (E:\c\*)");
   [XF] public void a_path_is_no_markup_when_it_is_several_asterisks() => Of(@"C:\a\**\*.cs, C:\**").Must().Be(@"C:\a\**\*.cs, C:\**");
   [XF] public void a_path_is_no_markup_when_it_is_several_underscores() => Of(@"C:\a\__pycache__\b C:\a\__init__.py C:\__a__").Must().Be(@"C:\a\__pycache__\b C:\a\__init__.py C:\__a__");
   [XF] public void a_path_is_no_markup_when_it_is_several_kinds_of_punctuation() => Of(@"C:\a\*_b_*.log C:\(_a_)\b").Must().Be(@"C:\a\*_b_*.log C:\(_a_)\b");
   [XF] public void a_path_is_no_HTML() => Of(@"C:\Users\<name>\.a").Must().Be(@"C:\Users\<name>\.a");
   [XF] public void a_path_is_no_link() => Of(@"C:\a\[b](c)\d").Must().Be(@"C:\a\[b](c)\d");
   [XF] public void a_path_is_no_entity() => Of(@"C:\a\&amp;").Must().Be(@"C:\a\&amp;");
}
