using Avalonia;

namespace Mavalonia.Markdown.Controls.Differences;

readonly record struct VerticalRange(double Top, double Bottom)
{
   internal static VerticalRange Of(Rect bounds) => new(bounds.Top, bounds.Bottom);

   public double Height => Bottom - Top;

   public VerticalRange MoveBy(double distance) => new(Top + distance, Bottom + distance);
}
