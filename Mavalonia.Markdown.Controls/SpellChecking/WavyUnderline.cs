using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>The line that a misspelled word is marked with, in either view.</summary>
static class WavyUnderline
{
   ///<summary>The size of text that the line has the sizes below for. For other text, they're in proportion.</summary>
   const double FontSize = 14;

   const double Thickness = 1;
   const double HalfWaveWidth = 2;
   const double WaveHeight = 2;

   ///<summary>Draws it under text of <paramref name="fontSize"/> that is in <paramref name="textBounds"/>, on one line: in the space that letters such as g reach down into.</summary>
   internal static void Draw(DrawingContext context, Rect textBounds, double fontSize, IBrush brush)
   {
      var scale = fontSize / FontSize;
      context.DrawGeometry(null, new Pen(brush, Thickness * scale), CreateWaves(textBounds, scale));
   }

   static StreamGeometry CreateWaves(Rect textBounds, double scale)
   {
      var bottom = textBounds.Bottom - Thickness * scale;
      var top = bottom - WaveHeight * scale;

      var waves = new StreamGeometry();
      using var figure = waves.Open();
      figure.BeginFigure(new Point(textBounds.Left, bottom), isFilled: false);
      var isAtTop = false;
      for(var x = textBounds.Left + HalfWaveWidth * scale; x <= textBounds.Right; x += HalfWaveWidth * scale)
      {
         isAtTop = !isAtTop;
         figure.LineTo(new Point(x, isAtTop ? top : bottom));
      }

      figure.EndFigure(isClosed: false);
      return waves;
   }
}
