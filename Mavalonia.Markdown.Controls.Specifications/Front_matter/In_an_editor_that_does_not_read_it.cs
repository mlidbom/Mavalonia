using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Front_matter;

public class In_an_editor_that_does_not_read_it
{
   [XFOnUIThread] public void front_matter_is_a_line_across_the_page_and_markdown() => new EditorInAWindow(ASkill.Markdown + "‸").Blocks.Must().SequenceEqual(ASkill.BlocksInAnEditorWithoutFrontMatter);
}
