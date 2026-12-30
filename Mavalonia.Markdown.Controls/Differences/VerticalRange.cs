namespace Mavalonia.Markdown.Controls.Differences;

readonly record struct VerticalRange(double Top, double Bottom)
{
   public double Height => Bottom - Top;

   public VerticalRange MoveBy(double distance) => new(Top + distance, Bottom + distance);
}
