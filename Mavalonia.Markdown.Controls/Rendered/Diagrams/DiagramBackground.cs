using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>What is behind a diagram: what the box of code looks like on a page in the colours of the theme. Nothing is seen through it, as the diagram editor shows it too, in which there is nothing behind it.</summary>
static class DiagramBackground
{
   static readonly Color DarkPage = Color.FromRgb(30, 30, 30);

   ///<param name="codeBackground">What is behind code, which may be seen through.</param>
   ///<param name="isDark">Whether the theme is dark.</param>
   internal static Color Of(IBrush codeBackground, bool isDark)
   {
      var page = isDark ? DarkPage : Colors.White;
      return codeBackground is ISolidColorBrush brush ? Mix(page, brush.Color, brush.Opacity * brush.Color.A / byte.MaxValue) : page;
   }

   static Color Mix(Color behind, Color colour, double opacity)
   {
      return Color.FromRgb(Mixed(behind.R, colour.R), Mixed(behind.G, colour.G), Mixed(behind.B, colour.B));

      byte Mixed(byte below, byte above) => (byte)Math.Round(below + (above - below) * opacity);
   }
}
