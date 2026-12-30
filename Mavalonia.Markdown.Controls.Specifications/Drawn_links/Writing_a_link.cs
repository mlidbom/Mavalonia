using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

public class Writing_a_link
{
   [XFOnUIThread] public void draws_it_as_its_last_character_is_typed() => new EditorWithDrawnLinks("‸").Type("a [b](chip:i)").Shown.Must().Be("a ▣");
   [XFOnUIThread] public void leaves_the_caret_after_it() => new EditorWithDrawnLinks("‸").Type("a [b](chip:i)d").Markdown.Must().Be("a [b](chip:i)d‸");
   [XFOnUIThread] public void with_a_protocol_draws_it() => new EditorWithDrawnLinks("‸").Type("a <chip:i>").Shown.Must().Be("a ▣");

   [XFOnUIThread] public void in_the_source_draws_it_once_the_rendered_view_is_shown()
   {
      var editor = new EditorWithDrawnLinks("‸");
      editor.Editor.ShowsSource = true;
      editor.Editor.Document.Text = "a [b](chip:i) c";
      editor.Editor.Selection = TextSelection.CaretAt(4);
      editor.Editor.ShowsSource = false;
      new { editor.Shown, editor.Markdown }.Must().Be(new { Shown = "a ▣ c", Markdown = "a ‸[b](chip:i) c" });
   }

   ///<summary>Such as when the application learns only later what the link leads to.</summary>
   public class that_the_application_draws_once_the_caret_is_in_its_text : Writing_a_link
   {
      readonly EditorWithDrawnLinks _editor;

      public that_the_application_draws_once_the_caret_is_in_its_text()
      {
         _editor = new EditorWithDrawnLinks("a [b‸](chip:i) c", new DrawingApplication { NotDrawn = { "chip:i" } });
         _editor.Type("d").Draw("chip:i");
      }

      [XFOnUIThread] public void goes_on_showing_its_text() => _editor.Shown.Must().Be("a bd c");
      [XFOnUIThread] public void leaves_the_caret_where_it_is() => _editor.Type("e").Markdown.Must().Be("a [bde‸](chip:i) c");
      [XFOnUIThread] public void draws_it_when_the_caret_leaves_it() => _editor.Press(PhysicalKey.Home).Shown.Must().Be("a ▣ c");
   }
}
