using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>An image that has one colour all over.</summary>
sealed class PictureInOneColour(IBrush colour) : IImage
{
   public Size Size { get; init; } = new(EditorWithImages.Width, EditorWithImages.Height);
   public void Draw(DrawingContext context, Rect sourceRect, Rect destRect) => context.FillRectangle(colour, destRect);
}
