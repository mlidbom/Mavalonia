using Avalonia;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>The underline that some text is drawn with, as a row of pixels.</summary>
class DrawnUnderline
{
   ///<summary>Each pixel of the row, from the left: drawn or not.</summary>
   readonly IReadOnlyList<bool> _pixels;

   ///<param name="strengths">How strongly each pixel of the row is drawn, from the left. One at either end may be of what is beside the text, so they're left out.</param>
   DrawnUnderline(IReadOnlyList<int> strengths) => _pixels = [..strengths.Skip(1).SkipLast(1).Select(it => it >= strengths.Max() / 4)];

   ///<summary>
   /// The underline of the text in <paramref name="pixels"/> of <paramref name="window"/>: the lowest row of pixels that are drawn in the colour of links, which is that of <paramref name="view"/>.<br/>
   /// That is its underline when none of its chars reaches below the line, as g does.
   ///</summary>
   internal static DrawnUnderline In(HeadlessWindow window, RenderedMarkdownView view, PixelRect pixels)
   {
      view.LinkForeground = Brushes.Orange;
      var orange = window.RenderFrame();
      view.LinkForeground = Brushes.Blue;
      var drawnInTheColourOfLinks = orange.DifferencesFrom(window.RenderFrame(), pixels);
      view.ClearValue(RenderedMarkdownView.LinkForegroundProperty);
      return new DrawnUnderline(drawnInTheColourOfLinks.Last(row => row.Any(it => it > 0)));
   }

   internal bool IsSolid => _pixels.All(it => it);

   ///<summary>Whether it's drawn as dots: a dot at least every six pixels, where a dot is as long as the line is thick, about a pixel, and a gap twice as long.</summary>
   internal bool IsDotted => Dots >= _pixels.Count / 6;

   ///<summary>How many stretches of drawn pixels it has, with pixels that aren't drawn between them.</summary>
   int Dots => _pixels.Where((it, index) => it && (index == 0 || !_pixels[index - 1])).Count();

   public override string ToString() => string.Concat(_pixels.Select(it => it ? '#' : '.'));
}
