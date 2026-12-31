using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>Remembers the widths that an <see cref="ITextMeasurer"/> has measured: Mermaid asks for the same ones again and again as it breaks lines and lays out, and most words are in many diagrams.</summary>
sealed class TextMeasurerCache : ITextMeasurer
{
   const int MostWidthsThatAreKept = 20_000;

   readonly ITextMeasurer _measurer;
   readonly Dictionary<(string Text, TextFont Font), double> _widths = [];

   internal TextMeasurerCache(ITextMeasurer measurer) => _measurer = measurer;

   public double GetWidth(string text, TextFont font)
   {
      if(_widths.TryGetValue((text, font), out var known)) return known;

      if(_widths.Count >= MostWidthsThatAreKept) _widths.Clear();
      return _widths[(text, font)] = _measurer.GetWidth(text, font);
   }

   public (double Ascent, double Descent) GetHeight(TextFont font) => _measurer.GetHeight(font);
}
