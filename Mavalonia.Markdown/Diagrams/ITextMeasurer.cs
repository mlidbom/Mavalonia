namespace Mavalonia.Markdown.Diagrams;

///<summary>Measures the text of diagrams in the fonts that it's going to be drawn in, so that it fits in its boxes.</summary>
interface ITextMeasurer
{
   ///<summary>How wide <paramref name="text"/>, which is one line, is.</summary>
   double GetWidth(string text, TextFont font);

   ///<summary>How far text reaches above and below the line that its letters stand on, in whole pixels, as browsers have it.</summary>
   (double Ascent, double Descent) GetHeight(TextFont font);
}
