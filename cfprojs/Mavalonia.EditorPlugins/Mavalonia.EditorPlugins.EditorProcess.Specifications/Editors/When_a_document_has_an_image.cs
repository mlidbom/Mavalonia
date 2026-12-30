using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Specifications.Images;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_document_has_an_image : EditorsOfASimulatedIde
{
   const char Image = (char)0xFFFC;

   readonly AFolderWithImages _folder;

   public When_a_document_has_an_image() : this(new AFolderWithImages()) {}

   When_a_document_has_an_image(AFolderWithImages folder) : base("![a](shot.png) ![b](https://example.org/shot.png)", folder: folder.FullPath) => _folder = folder;

   protected override void Dispose(bool disposing)
   {
      base.Dispose(disposing);
      if(disposing) _folder.Dispose();
   }

   string Shown => Editor.PlainText.Value;

   void ShowTheImage() => Window.RenderFramesUntil(() => Shown.Contains(Image, StringComparison.Ordinal));

   [XFOnUIThread] public void it_is_shown_when_its_file_is_on_this_machine_and_its_markup_when_it_is_on_the_web()
   {
      ShowTheImage();
      Shown.Must().Be($"{Image} ![b](https://example.org/shot.png)");
   }

   [XFOnUIThread] public void showing_it_changes_nothing_in_the_document_of_the_IDE()
   {
      ShowTheImage();
      ExchangeMessages();
      Ide.Heard.OfType<MessageToIde.Edit>().Must().BeEmpty();
   }

   [XFOnUIThread] public void deleting_it_deletes_its_markup_in_the_document_of_the_IDE()
   {
      ShowTheImage();
      Press(PhysicalKey.Delete);
      Ide.Text.Must().Be(" ![b](https://example.org/shot.png)");
   }

   [XFOnUIThread] public void a_click_on_it_with_Ctrl_asks_the_IDE_to_open_its_file()
   {
      ShowTheImage();
      var atTheImage = Window.PointOf(Editor, Editor.CaretRectangle.TopLeft + new Vector(10, 10));
      Window.ClickHolding(PhysicalKey.ControlLeft, RawInputModifiers.Control, atTheImage);
      ExchangeMessages();
      Ide.Heard.OfType<MessageToIde.OpenFile>().Must().SequenceEqual([new MessageToIde.OpenFile(SimulatedIde.Editor, "shot.png", null, null)]);
   }
}
