using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>What an application draws in place of a link: an area that has one colour all over.</summary>
sealed class ChipInOneColour : LinkDrawing
{
   internal const double Width = 60;
   internal const double Height = 16;

   readonly IBrush _colour;

   internal ChipInOneColour(IBrush colour) => _colour = colour;

   internal Size Size { get; init; } = new(Width, Height);

   ///<summary>The widths that it was measured for.</summary>
   internal List<double> AvailableWidths { get; } = [];

   public override Size Measure(double availableWidth)
   {
      AvailableWidths.Add(availableWidth);
      return Size.WithWidth(Math.Min(availableWidth, Size.Width));
   }

   public override double Baseline => Size.Height * 0.8;

   public override void Draw(DrawingContext context, Rect bounds) => context.FillRectangle(_colour, bounds);
}
