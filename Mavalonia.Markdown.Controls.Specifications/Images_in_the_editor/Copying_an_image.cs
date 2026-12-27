using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

public class Copying_an_image
{
   static RenderedEditor EditorOf(string markdown) => new EditorWithImages(markdown).InAWindow.RenderedView.Editor!;

   [XFOnUIThread] public void as_text_copies_its_description() => EditorOf("⟦a ![b c](d.png) e⟧").SelectedText.Must().Be("a b c e");
   [XFOnUIThread] public void as_text_with_several_blocks_copies_its_description() => EditorOf("⟦- a ![b c](d.png)\n- e⟧").SelectedText.Must().Be("• a b c\n• e");
   [XFOnUIThread] public void as_markdown_copies_its_markup() => EditorOf("x ⟦a ![b c](d.png) e⟧ y").SelectedMarkdown.Must().Be("a ![b c](d.png) e");
   [XFOnUIThread] public void as_markdown_copies_the_definition_of_its_address_too() => EditorOf("x ⟦![a][b]⟧ y\n\n[b]: c.png").SelectedMarkdown.Must().Be("![a][b]\n\n[b]: c.png");
   [XFOnUIThread] public void that_there_is_none_of_as_markdown_copies_the_definition_of_its_address_too() => EditorOf("x ⟦![a][b]⟧ y\n\n[b]: missing.png").SelectedMarkdown.Must().Be("![a][b]\n\n[b]: missing.png");
   [XFOnUIThread] public void as_markdown_copies_no_definition_of_the_address_of_another() => EditorOf("⟦x ⟧![a][b] y\n\n[b]: missing.png").SelectedMarkdown.Must().Be("x ");
   [XFOnUIThread] public void as_HTML_copies_a_link_to_it() => EditorOf("⟦![b c](d.png)⟧ e").SelectedHtml.Must().Contain("<a href=\"d.png\">b c</a>");
}
