namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>How wide what a text shows may be.</summary>
///<param name="OfLines">How wide a line of chars may be, and a drawn link, which stands for some.</param>
///<param name="OfImages">How wide an image may be, which is alone on its line when it's wider than <paramref name="OfLines"/>.</param>
readonly record struct WidthLimits(double OfLines, double OfImages)
{
   internal static WidthLimits OfAll(double width) => new(width, width);

   internal WidthLimits AtLeast(double width) => new(Math.Max(width, OfLines), Math.Max(width, OfImages));
}
