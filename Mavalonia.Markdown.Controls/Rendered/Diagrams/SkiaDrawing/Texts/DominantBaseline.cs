using Mavalonia.Markdown.Diagrams;
using SkiaSharp;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>The line through the letters of a text that an SVG places it by, as its attribute <c>dominant-baseline</c> says.</summary>
static class DominantBaseline
{
   ///<summary>How far below the line that a text is aligned by its letters stand, as in Chromium.</summary>
   ///<param name="baseline">What the SVG aligns it by, such as <c>middle</c>.</param>
   ///<param name="font">The font of the text.</param>
   ///<param name="measurer">Measures that font.</param>
   internal static double GetShift(string baseline, TextFont font, ITextMeasurer measurer)
   {
      var (ascent, descent) = measurer.GetHeight(font);
      return baseline switch
      {
         "middle" => GetHeightOfX(font) / 2,
         "central" => (ascent - descent) / 2,
         "hanging" => ascent * 0.8,
         "text-before-edge" => ascent,
         "text-after-edge" => -descent,
         _ => 0
      };
   }

   static double GetHeightOfX(TextFont font)
   {
      using var typeface = font.Families.Split(',').Select(it => SKFontManager.Default.MatchFamily(it.Trim(' ', '\'', '"'))).FirstOrDefault(it => it is not null) ?? SKTypeface.CreateDefault();
      using var ofThatSize = new SKFont(typeface, (float)font.Size);
      return ofThatSize.Metrics.XHeight;
   }
}
