using Avalonia.Svg.Skia;
using Mavalonia.Markdown.Diagrams;
using ShimSkiaSharp;
using Svg.Skia;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>Measures the text of diagrams in the fonts that Svg.Skia draws it in.</summary>
sealed class SkiaTextMeasurer : ITextMeasurer
{
   ///<summary>
   /// Finds fonts with the settings that each <see cref="SvgSource"/> is drawn with, also when the application changes them:<br/>
   /// they are those of <see cref="SvgSource.s_skiaModel"/>, which is public despite its name.
   ///</summary>
   static readonly SkiaSvgAssetLoader Fonts = new(SvgSource.s_skiaModel);

   public double GetWidth(string text, TextFont font) => GetRuns(text, font).Sum(it => it.Width);

   public (double Ascent, double Descent) GetHeight(TextFont font)
   {
      var metrics = Fonts.GetFontMetrics(CreatePaint(font));
      return (Math.Round(-metrics.Ascent), Math.Round(metrics.Descent));
   }

   ///<summary>
   /// The parts of <paramref name="text"/> that have to be drawn by themselves.<br/>
   /// There is only one, unless there's an emoji in it, or a symbol such as ✓: Svg.Skia would draw all of it in the font of that. The other characters that a font lacks it draws in others by itself.
   ///</summary>
   internal IReadOnlyList<TextRun> GetRuns(string text, TextFont font)
   {
      IReadOnlyList<TextRun> runs = [..Fonts.FindTypefaces(text, CreatePaint(font)).Select(it => new TextRun(it.Text, it.Advance))];
      return runs.Count <= 1 || HasEmoji(text) ? runs : [new TextRun(text, runs.Sum(it => it.Width))];
   }

   ///<summary>Whether <paramref name="text"/> has an emoji, as Svg.Skia sees it.</summary>
   static bool HasEmoji(string text) => text.EnumerateRunes().Any(it => it.Value is >= 0x2600 and <= 0x27BF or >= 0x1F000 and <= 0x1FAFF);

   static SKPaint CreatePaint(TextFont font) => new()
   {
      TextSize = (float)font.Size,
      Typeface = SKTypeface.FromFamilyName(font.Families, (SKFontStyleWeight)(int)font.Weight, SKFontStyleWidth.Normal, font.IsItalic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright)
   };
}
