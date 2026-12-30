using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_line_includes_code_from_a_file : EditorsOfASimulatedIde
{
   static readonly Point InTheLine = new(60, 27);

   ///<summary>In the box with the code, which is below the line.</summary>
   static readonly Point InTheCode = new(60, 60);

   readonly DirectoryInfo _folder;

   public When_a_line_includes_code_from_a_file() : this(Directory.CreateTempSubdirectory("mavalonia-included-code-")) {}

   When_a_line_includes_code_from_a_file(DirectoryInfo folder) : base("[!code-csharp[](Shop.cs#ordering)]", folder: folder.FullName)
   {
      _folder = folder;
      File.WriteAllText(Path.Combine(folder.FullName, "Shop.cs"), "class Shop\n{\n   #region ordering\n   void Order()\n   {\n   }\n   #endregion\n}\n");
   }

   protected override void Dispose(bool disposing)
   {
      base.Dispose(disposing);
      if(disposing) _folder.Delete(recursive: true);
   }

   ///<summary>The file is read on another thread, and may be read before it's written here. Then it's read again.</summary>
   async Task<MessageToIde> OpenedByClickingWithCtrl(Point point)
   {
      for(var time = 0; time < 200; time++)
      {
         await Task.Delay(50);
         Ide.Heard.Clear();
         Window.ClickHolding(PhysicalKey.ControlLeft, RawInputModifiers.Control, point);
         ExchangeMessages();
         if(Ide.Heard is [MessageToIde.OpenFile { Line: not null } opening]) return opening;
      }

      throw new TimeoutException("The code of the line wasn't shown in 10 seconds.");
   }

   [XFOnUIThread] public async Task a_click_with_Ctrl_on_the_line_asks_the_IDE_to_select_the_code_in_the_file() =>
      (await OpenedByClickingWithCtrl(InTheLine)).Must().Be(new MessageToIde.OpenFile(SimulatedIde.Editor, "Shop.cs", 4, 6));

   [XFOnUIThread] public async Task a_click_with_Ctrl_on_the_code_below_the_line_does_too() =>
      (await OpenedByClickingWithCtrl(InTheCode)).Must().Be(new MessageToIde.OpenFile(SimulatedIde.Editor, "Shop.cs", 4, 6));
}
