using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Measurements;

///<summary>What an application draws in place of a link to a name of code: the name on a background.</summary>
sealed class ChipOfAName : LinkDrawing
{
   readonly FormattedText _name;

   internal ChipOfAName(LinkToDraw link) => _name = new FormattedText(link.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, link.FontSize * 0.9, Brushes.Black);

   public override double Baseline => _name.Baseline;
   public override Size Measure(double availableWidth) => new(Math.Min(_name.Width + 8, availableWidth), _name.Height);

   public override void Draw(DrawingContext context, Rect bounds)
   {
      context.DrawRectangle(Brushes.LightGray, null, bounds, 4, 4);
      context.DrawText(_name, bounds.TopLeft + new Point(4, 0));
   }
}
