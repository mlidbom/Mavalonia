namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>The underline that some text is drawn with, as a row of pixels.</summary>
class DrawnUnderline
{
   ///<summary>Each pixel of the row, from the left: drawn or not.</summary>
   readonly IReadOnlyList<bool> _pixels;

   ///<param name="strengths">How strongly each pixel of the row is drawn, from the left. One at either end may be of what is beside the text, so they're left out.</param>
   internal DrawnUnderline(IReadOnlyList<int> strengths) => _pixels = [..strengths.Skip(1).SkipLast(1).Select(it => it >= strengths.Max() / 4)];

   internal bool IsSolid => _pixels.All(it => it);

   ///<summary>Whether it's drawn as dots: a dot at least every six pixels, where a dot is as long as the line is thick, about a pixel, and a gap twice as long.</summary>
   internal bool IsDotted => Dots >= _pixels.Count / 6;

   ///<summary>How many stretches of drawn pixels it has, with pixels that aren't drawn between them.</summary>
   int Dots => _pixels.Where((it, index) => it && (index == 0 || !_pixels[index - 1])).Count();

   public override string ToString() => string.Concat(_pixels.Select(it => it ? '#' : '.'));
}
