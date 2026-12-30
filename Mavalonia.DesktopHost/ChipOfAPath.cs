using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Mavalonia.Markdown.Controls;

namespace Mavalonia.DesktopHost;

///<summary>Draws a link to a <c>shelf:</c>, such as <c>shelf:Books/Novels/Emma</c>, as a chip that has a smaller one for each part of the path: as an application does that knows what its links lead to.</summary>
///<remarks>Where there's no room for all of them, those in the middle are left out.</remarks>
sealed class ChipOfAPath : LinkDrawing
{
   const string Scheme = "shelf:";
   const string LeftOut = "…";
   static readonly Typeface Typeface = new(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold);
   static readonly IPen Outline = new ImmutablePen(Brushes.RoyalBlue);
   static readonly IPen Line = new ImmutablePen(Brushes.Gray, 1.5);

   readonly double _fontSize;
   readonly IReadOnlyList<string> _path;

   ChipOfAPath(IReadOnlyList<string> path, double fontSize)
   {
      _path = path;
      _fontSize = fontSize;
   }

   ///<summary>Null for a link that leads elsewhere, which is shown as its text.</summary>
   internal static LinkDrawing? TryCreate(LinkToDraw link) => link.Target.StartsWith(Scheme, StringComparison.Ordinal) ? new ChipOfAPath(link.Target[Scheme.Length..].Split('/'), link.FontSize) : null;

   double Padding => _fontSize * 0.5;
   double Gap => _fontSize * 0.5;
   double Height => Math.Round(_fontSize * 1.3);

   public override double Baseline => Height / 2 + _fontSize * 0.35;

   public override Size Measure(double availableWidth) => new(WidthOf(PartsWithin(availableWidth)), Height);

   public override void Draw(DrawingContext context, Rect bounds)
   {
      var parts = PartsWithin(bounds.Width);
      var left = bounds.Left;
      foreach(var (number, part) in parts.Index())
      {
         var chip = new Rect(left, bounds.Top, WidthOf(part), Height).Deflate(new Thickness(0, 1));
         var isTheLast = number == parts.Count - 1;
         var text = TextOf(part, isTheLast ? Brushes.White : Brushes.Black);
         context.DrawRectangle(isTheLast ? Brushes.DarkSlateBlue : number == 0 ? Brushes.LightGreen : Brushes.LightGray, null, chip, 4, 4);
         context.DrawText(text, new Point(chip.Left + Padding, bounds.Top + Baseline - text.Baseline));
         if(!isTheLast) context.DrawLine(Line, new Point(chip.Right, chip.Center.Y), new Point(chip.Right + Gap, chip.Center.Y));
         left = chip.Right + Gap;
      }

      context.DrawRectangle(null, Outline, bounds.Deflate(0.5), 4, 4);
   }

   IReadOnlyList<string> PartsWithin(double width)
   {
      var parts = _path;
      for(var countAtTheStart = _path.Count - 2; countAtTheStart >= 0 && WidthOf(parts) > width + 0.01; countAtTheStart--) parts = [.._path.Take(countAtTheStart), LeftOut, _path[^1]];
      return parts;
   }

   double WidthOf(IReadOnlyList<string> parts) => parts.Sum(WidthOf) + Gap * (parts.Count - 1);
   double WidthOf(string part) => TextOf(part, Brushes.Black).Width + 2 * Padding;

   FormattedText TextOf(string part, IBrush foreground) => new(part, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface, _fontSize * 0.9, foreground);
}
