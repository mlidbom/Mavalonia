using Avalonia.Svg.Skia;
using ShimSkiaSharp;
using Svg.Skia;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Measures the text of a diagram in the fonts that Svg.Skia draws it with.</summary>
///<remarks>
/// Those aren't always the font that the diagram asks for. When Svg.Skia doesn't find that, it draws all of the text in another, and otherwise the characters<br/>
/// that it lacks. Text of a weight that it lacks is drawn in the nearest, such as Segoe UI's semibold for medium.
///</remarks>
sealed class SvgTextMeasurer
{
   ///<summary>
   /// What Mermaider lists after the font in each SVG. Svg.Skia draws in the first of these that it finds when it doesn't find the font,<br/>
   /// as when an application holds the font itself, such as Avalonia's Inter.
   ///</summary>
   const string FallbackFonts = "system-ui, -apple-system, 'Segoe UI', sans-serif";

   ///<summary>
   /// Finds fonts with the settings that each <see cref="SvgSource"/> is drawn with, also when the application changes them:<br/>
   /// they are those of <see cref="SvgSource.s_skiaModel"/>, which is public despite its name.
   ///</summary>
   static readonly SkiaSvgAssetLoader Fonts = new(SvgSource.s_skiaModel);

   readonly string _fontList;

   ///<param name="font">The name of the font that the diagram asks for.</param>
   internal SvgTextMeasurer(string font) => _fontList = $"'{font}', {FallbackFonts}";

   ///<summary>
   /// How wide <paramref name="text"/> is drawn, which is one line. It has no half of a surrogate pair without the other,<br/>
   /// which Mermaider sees to: Svg.Skia throws for those.
   ///</summary>
   internal double GetWidth(ReadOnlySpan<char> text, double fontSize, int fontWeight)
   {
      var line = text.ToString();
      return Fonts.FindTypefaces(line, CreatePaint(line, fontSize, fontWeight)).Sum(it => it.Advance);
   }

   ///<summary>
   /// What Svg.Skia draws <paramref name="line"/> with. When there is an emoji in it, all of it is drawn in one font, that of the emoji if need be,<br/>
   /// rather than only the characters that the font lacks.
   ///</summary>
   SKPaint CreatePaint(string line, double fontSize, int fontWeight)
   {
      var paint = new SKPaint
      {
         TextSize = (float)fontSize,
         Typeface = SKTypeface.FromFamilyName(_fontList, (SKFontStyleWeight)fontWeight, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
      };

      if(HasEmoji(line) && Fonts.FindRunTypeface(line, paint) is {} fontWithAllOfIt) paint.Typeface = fontWithAllOfIt;

      return paint;
   }

   ///<summary>Whether <paramref name="line"/> has an emoji, as Svg.Skia sees it: symbols such as ✓ are emoji to it too.</summary>
   static bool HasEmoji(string line) => line.EnumerateRunes().Any(it => it.Value is >= 0x2600 and <= 0x27BF or >= 0x1F000 and <= 0x1FAFF);
}
