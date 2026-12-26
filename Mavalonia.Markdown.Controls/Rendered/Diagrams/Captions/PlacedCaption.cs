using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>The caption of a diagram where it's shown in a view.</summary>
readonly record struct PlacedCaption(CaptionInLines Caption, Point TopLeft)
{
   internal void Draw(DrawingContext context) => Caption.Draw(context, TopLeft);

   ///<inheritdoc cref="CaptionInLines.TargetAt"/>
   ///<param name="point">A point of the view.</param>
   internal string? TargetAt(Point point) => Caption.TargetAt(point - TopLeft);
}
