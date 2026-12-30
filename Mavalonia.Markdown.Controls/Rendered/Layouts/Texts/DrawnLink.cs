using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>What the application draws in place of the text of a link.</summary>
sealed class DrawnLink : DrawnObject
{
   readonly LinkDrawing _drawing;

   ///<param name="drawing">What the application draws.</param>
   ///<param name="start">The index of the first char that it's drawn instead of.</param>
   ///<param name="length">How many chars it's drawn instead of.</param>
   ///<param name="widthAvailable">How wide it may be.</param>
   ///<param name="properties">How those chars would look.</param>
   internal DrawnLink(LinkDrawing drawing, int start, int length, double widthAvailable, TextRunProperties properties) : base(start, length, properties)
   {
      _drawing = drawing;
      Size = drawing.Measure(widthAvailable);
   }

   public override Size Size { get; }
   public override double Baseline => _drawing.Baseline;

   public override void Draw(DrawingContext drawingContext, Point origin) => _drawing.Draw(drawingContext, new Rect(origin, Size));
}
