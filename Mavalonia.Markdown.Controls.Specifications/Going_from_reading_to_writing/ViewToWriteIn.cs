using Avalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Going_from_reading_to_writing;

///<summary>A <see cref="MarkdownView"/> in which a person clicks to write there. Where the caret is to go, as <see cref="MarkdownView.GetOffsetAt"/> returns it, is said as <see cref="MarkdownWithSelection"/>.</summary>
class ViewToWriteIn : ViewInAWindow
{
   internal ViewToWriteIn(string markdown) : base(markdown) => Window.RenderFrame();

   internal string At(Point point) => new MarkdownWithSelection(View.Markdown, TextSelection.CaretAt(View.GetOffsetAt(point))).ToString();

   ///<summary>At the left edge of <paramref name="text"/>, where that is first shown.</summary>
   internal string AtTheStartOf(string text) => At(PointOn(text, part: 0) + new Vector(0.5, 0));

   ///<summary>At the right edge of <paramref name="text"/>, where that is first shown.</summary>
   internal string AtTheEndOf(string text) => At(PointOn(text, part: 1) - new Vector(0.5, 0));

   ///<summary>At the left edge of the view, beside <paramref name="text"/>.</summary>
   internal string LeftOf(string text) => At(new Point(0, BoundsOf(text).Center.Y));

   ///<summary>At the right edge of the view, beside <paramref name="text"/>.</summary>
   internal string RightOf(string text) => At(new Point(View.Bounds.Width, BoundsOf(text).Center.Y));

   internal string AboveTheText => At(new Point(View.Bounds.Width / 2, 0));
   internal string BelowTheText => At(new Point(View.Bounds.Width / 2, View.Bounds.Height));

   ///<summary>The point of the view that is <paramref name="part"/> of the way from the left edge of <paramref name="text"/> to its right edge, where that is first shown, and halfway down it.</summary>
   internal Point PointOn(string text, double part)
   {
      var bounds = BoundsOf(text);
      return new Point(bounds.Left + part * bounds.Width, bounds.Center.Y);
   }

   ///<summary>Where in the view each line of <paramref name="text"/> is, where that is first shown.</summary>
   internal IReadOnlyList<Rect> LinesOf(string text) => View.BoundsOf(RangeOf(text));
}
