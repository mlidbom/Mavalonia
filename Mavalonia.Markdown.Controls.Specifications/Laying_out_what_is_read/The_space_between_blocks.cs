using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Laying_out_what_is_read;

///<summary>As browsers and GitHub leave it, so that markdown looks the same here as where it's read elsewhere.</summary>
public class The_space_between_blocks
{
   readonly ViewInAWindow _view = new("First\n\nSecond\n\n# Heading");

   double Em => _view.View.FontSize;

   double SpaceBetween(string text, string textBelow) => _view.BoundsOf(textBelow).Top - _view.BoundsOf(text).Bottom;

   //todo:compze: Compze.Must has no BeCloseTo for numbers, only for DateTime. Once it has, use it here in place of Satisfy and Math.Abs.
   [XFOnUIThread] public void is_1_em_between_paragraphs() => SpaceBetween("First", "Second").Must().Satisfy(it => Math.Abs(it - Em) < 0.01);

   [XFOnUIThread] public void is_1_and_a_half_em_above_a_heading() => SpaceBetween("Second", "Heading").Must().Satisfy(it => Math.Abs(it - 1.5 * Em) < 0.01);
}
