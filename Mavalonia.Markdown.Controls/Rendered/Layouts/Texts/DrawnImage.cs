using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>An image, no wider than it may be.</summary>
sealed class DrawnImage : DrawnObject
{
   readonly IImage _image;

   ///<param name="image">The image.</param>
   ///<param name="size">How large it is where there's room for it.</param>
   ///<param name="start">The index of the first char that it's drawn instead of.</param>
   ///<param name="length">How many chars it's drawn instead of.</param>
   ///<param name="widthAvailable">How wide it may be.</param>
   ///<param name="properties">How those chars would look.</param>
   internal DrawnImage(IImage image, Size size, int start, int length, double widthAvailable, TextRunProperties properties) : base(start, length, properties)
   {
      _image = image;
      Size = size.Width <= widthAvailable ? size : new Size(widthAvailable, size.Height * widthAvailable / size.Width); // Rounded to a little more than widthAvailable, what is after it would go on a line of its own.
      IsMadeSmaller = size.Width - Size.Width > 1;
   }

   ///<summary>Whether there's no room for all of its width, by more than what is lost in rounding.</summary>
   internal bool IsMadeSmaller { get; }

   ///<summary>From 0, for not seen, to 1.</summary>
   internal double Opacity { get; init; } = 1;

   public override Size Size { get; }
   public override double Baseline => Size.Height;

   public override void Draw(DrawingContext drawingContext, Point origin)
   {
      var bounds = new Rect(origin, Size);
      if(Opacity.Equals(1.0)) DrawAllOfIt();
      else
         using(drawingContext.PushOpacityMask(new ImmutableSolidColorBrush(Colors.Black, Opacity), bounds)) // PushOpacity does nothing to an image of an SVG, which is drawn by other than Avalonia.
            DrawAllOfIt();

      void DrawAllOfIt() => drawingContext.DrawImage(_image, new Rect(_image.Size), bounds);
   }
}
