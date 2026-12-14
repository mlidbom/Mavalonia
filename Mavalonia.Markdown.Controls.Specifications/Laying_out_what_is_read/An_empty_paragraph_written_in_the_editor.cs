using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Laying_out_what_is_read;

public class An_empty_paragraph_written_in_the_editor
{
   ///<summary>What the editor writes for "First", Enter, "Second", Enter, Enter, "Third".</summary>
   readonly ViewInAWindow _view = new("First\n\nSecond\n\n\n\nThird");

   double TopOf(string text) => _view.BoundsOf(text).Top;

   [XFOnUIThread] public void puts_the_paragraphs_around_it_twice_as_far_apart_as_others_as_the_editor_does() =>
      new { FromFirstToSecond = TopOf("Second") - TopOf("First"), FromSecondToThird = TopOf("Third") - TopOf("Second") }.Must().Satisfy(it => it.FromFirstToSecond > 0 && Math.Abs(it.FromSecondToThird - 2 * it.FromFirstToSecond) < 0.01);
}
