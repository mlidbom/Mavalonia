using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.The_find_bar;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

public class Finding_beside_an_image
{
   [XFOnUIThread] public void finds_what_is_in_its_markup_until_it_is_loaded()
   {
      var editor = new EditorWithAFindBar("shot ![a shot](shot.png)‸").Find("shot");
      var before = editor.Says;
      editor.Editor.LoadImage = EditorWithImages.LoadUnlessMissing;
      editor.Window.RenderFrame();
      (before, editor.Says).Must().Be(("1 of 3", "1 of 1"));
   }

   [XFOnUIThread] public void does_not_look_for_the_image_that_is_selected()
   {
      var editor = new EditorWithAFindBar("a ![b](c.png)‸") { Editor = { LoadImage = EditorWithImages.LoadUnlessMissing } };
      editor.Window.RenderFrame();
      editor.Press(PhysicalKey.ArrowLeft, RawInputModifiers.Shift).PressCtrlF().State.TextToFind.Must().Be("");
   }
}
