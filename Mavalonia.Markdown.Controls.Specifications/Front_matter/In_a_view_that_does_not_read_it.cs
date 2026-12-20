using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Specifications.Front_matter;

public class In_a_view_that_does_not_read_it
{
   [XFOnUIThread] public void front_matter_is_a_line_across_the_page_and_a_heading() => new ViewInAWindow(ASkill.Markdown).BlockOf("name: a").Must().Satisfy(it => it is Heading);
}
