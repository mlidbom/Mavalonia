using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>Text such as people write, which tells how wide a number of chars usually is.</summary>
static class TypicalText
{
   const string Sample = "Most people read with ease when a line of text is neither too long nor too short, since the eye then finds its way back to where the next one starts. ";

   ///<summary>How wide <paramref name="count"/> chars of text usually are, as <paramref name="appearance"/> has them look.</summary>
   internal static double WidthOf(int count, MarkdownAppearance appearance)
   {
      using var layout = new TextLayout(Sample, new Typeface(appearance.FontFamily), appearance.FontSize, foreground: null);
      return count * layout.WidthIncludingTrailingWhitespace / Sample.Length;
   }
}
