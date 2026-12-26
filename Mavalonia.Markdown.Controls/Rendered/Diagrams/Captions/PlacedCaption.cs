using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>A <see cref="DiagramCaption"/> where it's shown in a view.</summary>
readonly record struct PlacedCaption(DiagramCaption Caption, Point TopLeft)
{
   internal Rect Bounds => new(TopLeft, Caption.Size);

   internal void Draw(DrawingContext context) => Caption.Draw(context, TopLeft);

   ///<inheritdoc cref="DiagramCaption.TargetAt"/>
   ///<param name="point">A point of the view.</param>
   internal string? TargetAt(Point point) => Caption.TargetAt(point - TopLeft);
}
