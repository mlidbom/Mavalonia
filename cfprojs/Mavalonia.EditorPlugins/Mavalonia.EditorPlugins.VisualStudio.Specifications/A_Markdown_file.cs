extern alias Extension;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications;

public class A_Markdown_file
{
   static bool IsAt(string path) => MarkdownFile.IsAt(path);

   [XF] public void ends_with_md() => IsAt(@"C:\docs\README.md").Must().BeTrue();
   [XF] public void ends_with_markdown() => IsAt(@"C:\docs\readme.markdown").Must().BeTrue();
   [XF] public void ends_with_md_txt() => IsAt(@"C:\docs\notes.md.txt").Must().BeTrue();
   [XF] public void may_have_its_ending_in_capitals() => IsAt(@"C:\DOCS\NOTES.MD.TXT").Must().BeTrue();

   [XF] public void is_not_any_other_txt_file() => IsAt(@"C:\docs\plain.txt").Must().BeFalse();
   [XF] public void is_not_a_txt_file_named_md() => IsAt(@"C:\docs\md.txt").Must().BeFalse();
   [XF] public void is_not_a_txt_file_whose_name_only_ends_with_the_letters_md() => IsAt(@"C:\docs\cmd.txt").Must().BeFalse();
   [XF] public void is_not_a_txt_file_in_a_folder_whose_name_ends_with_md() => IsAt(@"C:\docs.md\plain.txt").Must().BeFalse();
}
