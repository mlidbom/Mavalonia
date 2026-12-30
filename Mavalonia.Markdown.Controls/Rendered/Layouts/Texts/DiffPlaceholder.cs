using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Mavalonia.Markdown.Controls.Rendered.Diffs;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>The place of a <see cref="DiffView"/>, which is a control over it, and so isn't drawn here.</summary>
sealed class DiffPlaceholder : DrawnObject
{
   ///<param name="size">How large the view is.</param>
   ///<param name="length">How many chars it's shown instead of: all of the block.</param>
   ///<param name="properties">How those chars would look.</param>
   internal DiffPlaceholder(Size size, int length, TextRunProperties properties) : base(start: 0, length, properties) => Size = size;

   public override Size Size { get; }
   public override double Baseline => Size.Height;

   public override void Draw(DrawingContext drawingContext, Point origin) {}
}
