using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>A <see cref="DiagramCaption"/>, divided into lines.</summary>
sealed class CaptionInLines
{
   readonly MarkdownAppearance _appearance;

   ///<summary>Where each part of it is, counted from its corner.</summary>
   readonly IReadOnlyList<(PartOfACaption Part, Rect Bounds)> _parts;

   ///<param name="lines">From top to bottom, each from left to right.</param>
   ///<param name="appearance">What it's drawn with.</param>
   internal CaptionInLines(IReadOnlyList<IReadOnlyList<PartOfACaption>> lines, MarkdownAppearance appearance)
   {
      _appearance = appearance;
      _parts = [..Place(lines)];
      IsOnOneLine = lines.Count == 1;
      Size = new Size(_parts.Max(it => it.Bounds.Right) + PaddingAtTheSides, _parts.Max(it => it.Bounds.Bottom));
   }

   double PaddingAtTheSides => _appearance.Scaled(8);
   double PaddingOfALine => _appearance.Scaled(2);
   double SpaceBetweenParts => _appearance.Scaled(14);

   internal bool IsOnOneLine { get; }
   internal Size Size { get; }

   IEnumerable<(PartOfACaption Part, Rect Bounds)> Place(IReadOnlyList<IReadOnlyList<PartOfACaption>> lines)
   {
      var top = 0.0;
      foreach(var line in lines)
      {
         var height = line.Max(it => it.Text.Height) + 2 * PaddingOfALine;
         var left = PaddingAtTheSides;
         foreach(var part in line)
         {
            yield return (part, new Rect(left, top, part.Text.Width, height));
            left += part.Text.Width + SpaceBetweenParts;
         }

         top += height;
      }
   }

   ///<summary>Nothing is seen through it, as it may be drawn over the diagram.</summary>
   internal void Draw(DrawingContext context, Point topLeft)
   {
      context.DrawRectangle(_appearance.BackgroundOfButtons, null, new Rect(topLeft, Size), _appearance.Scaled(4), _appearance.Scaled(4));
      foreach(var (part, bounds) in _parts) part.Text.Draw(context, topLeft + bounds.TopLeft + new Point(0, PaddingOfALine));
   }

   ///<summary>Where the link at <paramref name="point"/>, counted from the corner of the caption, leads. Null when none is there.</summary>
   internal string? TargetAt(Point point) => _parts.Where(it => it.Bounds.Contains(point)).Select(it => it.Part.Target).FirstOrDefault();
}
