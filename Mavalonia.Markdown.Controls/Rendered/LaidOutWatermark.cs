using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>The watermark of an editor, laid out once for the text, font and brush that it's drawn with, so that drawing it again lays nothing out.</summary>
///<remarks>The caret blinks over an empty editor, so it's drawn twice a second, and laying the text out each time made a font and glyphs anew each time.</remarks>
sealed class LaidOutWatermark : IDisposable
{
   readonly (string Text, Typeface Typeface, double FontSize, IBrush Brush) _madeOf;
   readonly TextLayout _layout;

   LaidOutWatermark((string Text, Typeface Typeface, double FontSize, IBrush Brush) madeOf)
   {
      _madeOf = madeOf;
      _layout = new TextLayout(madeOf.Text, madeOf.Typeface, madeOf.FontSize, madeOf.Brush);
   }

   ///<summary><paramref name="laidOut"/> when it was laid out of the same, or else the watermark laid out anew, <paramref name="laidOut"/> disposed.</summary>
   internal static LaidOutWatermark Of(string text, Typeface typeface, double fontSize, IBrush brush, LaidOutWatermark? laidOut)
   {
      var madeOf = (text, typeface, fontSize, brush);
      if(laidOut is not null && laidOut._madeOf.Equals(madeOf)) return laidOut;

      laidOut?.Dispose();
      return new LaidOutWatermark(madeOf);
   }

   internal void Draw(DrawingContext context, Point at) => _layout.Draw(context, at);

   public void Dispose() => _layout.Dispose();
}
