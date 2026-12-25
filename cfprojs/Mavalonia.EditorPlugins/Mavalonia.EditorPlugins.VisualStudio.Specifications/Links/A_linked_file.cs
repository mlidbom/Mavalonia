extern alias Extension;
using System.Text;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Links;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Links;

public class A_linked_file
{
   LinkedFile Linked(string link, string document) => new(new MessageToIde.OpenFile(Editor: 1, link, Line: null, LastLine: null), document);

   public class has_its_path : A_linked_file
   {
      string? PathOf(string link) => Linked(link, @"C:\docs\guides\start.md").Path;

      [XF] public void from_the_folder_of_the_document() => PathOf("next.md").Must().Be(@"C:\docs\guides\next.md");
      [XF] public void also_when_it_is_further_up() => PathOf("../README.md").Must().Be(@"C:\docs\README.md");
      [XF] public void also_when_the_link_has_it_in_full() => PathOf(@"D:\elsewhere\a.cs").Must().Be(@"D:\elsewhere\a.cs");
      [XF] public void but_not_when_the_link_can_not_be_one() => PathOf("a\0b").Must().BeNull();
   }

   ///<summary>What isn't text, Visual Studio might have Windows open, which would run it.</summary>
   public class is_shown_only_when_it_is_text : A_linked_file, IDisposable
   {
      readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-linked-file-");

      public void Dispose() => _folder.Delete(recursive: true);

      string? ObstacleTo(string name) => Linked(name, Path.Combine(_folder.FullName, "start.md")).Obstacle;

      string? ObstacleTo(string name, byte[] content)
      {
         File.WriteAllBytes(Path.Combine(_folder.FullName, name), content);
         return ObstacleTo(name);
      }

      [XF] public void in_ASCII() => ObstacleTo("a.txt", "one\ttwo\r\n"u8.ToArray()).Must().BeNull();
      [XF] public void in_UTF8() => ObstacleTo("a.md", "åäö 😀"u8.ToArray()).Must().BeNull();
      [XF] public void in_UTF16_with_a_byte_order_mark() => ObstacleTo("a.cs", [..Encoding.Unicode.GetPreamble(), ..Encoding.Unicode.GetBytes("class C;")]).Must().BeNull();
      [XF] public void or_empty() => ObstacleTo("a.md", []).Must().BeNull();
      [XF] public void or_a_script() => ObstacleTo("a.bat", "@echo off"u8.ToArray()).Must().BeNull();

      [XF] public void and_not_when_it_is_a_program() => ObstacleTo("a.exe", [(byte)'M', (byte)'Z', 0x90, 0, 3]).Must().NotBeNull();
      [XF] public void and_not_when_it_is_a_script_with_a_zero_at_its_end() => ObstacleTo("a.bat", "@echo off\0"u8.ToArray()).Must().NotBeNull();
      [XF] public void and_not_when_a_zero_is_far_into_it() => ObstacleTo("a.cmd", [..Enumerable.Repeat((byte)'x', 100_000), 0]).Must().NotBeNull();
      [XF] public void and_not_when_it_is_in_UTF32() => ObstacleTo("a.bat", [..Encoding.UTF32.GetPreamble(), ..Encoding.UTF32.GetBytes("@echo off")]).Must().NotBeNull();
      [XF] public void and_not_when_there_is_no_such_file() => ObstacleTo("none.md").Must().NotBeNull();
      [XF] public void and_not_when_it_is_a_folder() => ObstacleTo(".").Must().NotBeNull();

      [XF] public void and_not_when_it_can_not_be_read()
      {
         using var held = new FileStream(Path.Combine(_folder.FullName, "held.bat"), FileMode.Create, FileAccess.Write, FileShare.None);
         ObstacleTo("held.bat").Must().NotBeNull();
      }
   }
}
