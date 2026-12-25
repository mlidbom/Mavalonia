using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Links;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Links;

public static class The_target_of_a_link
{
   static MessageToIde? OpeningOf(string target) => new LinkTarget(target).OpeningIn(1);
   static MessageToIde File(string path, int? line = null, int? lastLine = null) => new MessageToIde.OpenFile(1, path, line, lastLine);

   public class that_is_opened
   {
      [XF] public void is_a_web_page() => OpeningOf("https://example.org/a?b=c#d").Must().Be(new MessageToIde.OpenWebPage(1, "https://example.org/a?b=c#d"));
      [XF] public void is_a_file_from_the_folder_of_the_document() => OpeningOf("../src/Program.cs").Must().Be(File("../src/Program.cs"));
      [XF] public void is_a_file_with_a_space_written_as_in_a_web_address() => OpeningOf("a%20file.md").Must().Be(File("a file.md"));
      [XF] public void is_a_file_by_its_full_path() => OpeningOf(@"C:\Dev\a file.md").Must().Be(File(@"C:\Dev\a file.md"));
      [XF] public void is_a_file_by_its_web_address() => OpeningOf("file:///C:/Dev/a%20file.md").Must().Be(File("C:/Dev/a file.md"));
      [XF] public void is_a_line_of_a_file() => OpeningOf("src/Program.cs:12").Must().Be(File("src/Program.cs", 12));
      [XF] public void is_a_line_of_a_file_beside_the_document() => OpeningOf("Program.cs:12").Must().Be(File("Program.cs", 12));
      [XF] public void is_a_line_and_column_of_a_file() => OpeningOf(@"C:\Dev\Program.cs:12:5").Must().Be(File(@"C:\Dev\Program.cs", 12));
      [XF] public void is_a_line_of_a_file_as_GitHub_writes_it() => OpeningOf("src/Program.cs#L12").Must().Be(File("src/Program.cs", 12));
      [XF] public void is_several_lines_of_a_file_as_GitHub_writes_them() => OpeningOf("src/Program.cs#L12-L14").Must().Be(File("src/Program.cs", 12, 14));
      [XF] public void is_several_lines_of_a_file_as_GitHub_writes_them_with_columns() => OpeningOf("src/Program.cs#L12C3-L14C5").Must().Be(File("src/Program.cs", 12, 14));
      [XF] public void is_one_line_to_select_when_it_is_the_first_and_the_last() => OpeningOf("Program.cs#L12-L12").Must().Be(File("Program.cs", 12, 12));
      [XF] public void is_the_first_line_when_the_last_is_before_it() => OpeningOf("Program.cs#L12-L3").Must().Be(File("Program.cs", 12));
      [XF] public void is_a_file_when_the_line_is_0_which_there_is_none_of()
      {
         OpeningOf("Program.cs:0").Must().Be(File("Program.cs"));
         OpeningOf("Program.cs#L0-L0").Must().Be(File("Program.cs"));
         OpeningOf("Program.cs#L0-L3").Must().Be(File("Program.cs"));
      }

      [XF] public void is_a_file_when_the_link_leads_to_a_heading_in_it() => OpeningOf("README.md#building").Must().Be(File("README.md"));
   }

   public class that_is_not_opened
   {
      static void NoneIsOpened(params string[] targets) => targets.Where(it => OpeningOf(it) is not null).Must().BeEmpty();

      [XF] public void is_one_that_may_run_a_program() => NoneIsOpened("javascript:alert(1)", "vscode://extension/run", "ms-msdt:/id", "search-ms:query=x", "mailto:a@example.org", "tel:12", "data:text/html,x", "JAVASCRIPT:alert(1)", " javascript:alert(1)");
      [XF] public void is_a_file_of_another_machine() => NoneIsOpened(@"\\example.org\share\a.md", "//example.org/share/a.md", @"/\example.org\share\a.md", "file://example.org/share/a.md", "%5C%5Cexample.org%5Cshare%5Ca.md", @"  \\example.org\share");
      [XF] public void is_a_device() => NoneIsOpened(@"\\.\pipe\x", @"\\?\C:\a.md");
      [XF] public void is_a_heading_of_the_document() => NoneIsOpened("#building", "");
      [XF] public void is_a_stream_beside_a_file() => NoneIsOpened("a.md:hidden");
   }
}
