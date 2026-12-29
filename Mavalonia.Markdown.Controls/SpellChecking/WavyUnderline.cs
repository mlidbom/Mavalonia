using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>The line that a misspelled word is marked with, in either view.</summary>
static class WavyUnderline
{
   const double Thickness = 1;
   const double WidthOfHalfAWave = 2;
   const double HeightOfAWave = 2;

   ///<summary>Draws it under text of <paramref name="fontSize"/> that is in <paramref name="textBounds"/>, on one line: in the space that letters such as g reach down into.</summary>
   internal static void Draw(DrawingContext context, Rect textBounds, double fontSize, IBrush brush)
   {
      var scale = fontSize / 14;
      context.DrawGeometry(null, new Pen(brush, Thickness * scale), WavesAlong(textBounds, scale));
   }

   static StreamGeometry WavesAlong(Rect textBounds, double scale)
   {
      var bottom = textBounds.Bottom - Thickness * scale;
      var top = bottom - HeightOfAWave * scale;

      var waves = new StreamGeometry();
      using var figure = waves.Open();
      figure.BeginFigure(new Point(textBounds.Left, bottom), isFilled: false);
      var isAtTheTop = false;
      for(var x = textBounds.Left + WidthOfHalfAWave * scale; x <= textBounds.Right; x += WidthOfHalfAWave * scale)
      {
         isAtTheTop = !isAtTheTop;
         figure.LineTo(new Point(x, isAtTheTop ? top : bottom));
      }

      figure.EndFigure(isClosed: false);
      return waves;
   }
}
