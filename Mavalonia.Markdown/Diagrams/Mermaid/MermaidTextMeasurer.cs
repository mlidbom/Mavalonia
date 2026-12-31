namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>Has Mermaid measure text by an <see cref="ITextMeasurer"/>.</summary>
sealed class MermaidTextMeasurer
{
   ///<summary>How much smaller than the text around it Mermaid draws what is raised or lowered.</summary>
   const double RaisedTextReduction = 1.2;

   readonly ITextMeasurer _measurer;

   internal MermaidTextMeasurer(ITextMeasurer measurer) => _measurer = measurer;

   ///<summary>What <c>draw-diagram.js</c> calls, by the names that it has for them.</summary>
   internal object Functions => new
   {
      getWidth = new Func<string, string, double, double, int, double>(GetWidth),
      getAscent = new Func<string, double, double, double>((families, size, weight) => GetHeight(families, size, weight).Ascent),
      getDescent = new Func<string, double, double, double>((families, size, weight) => GetHeight(families, size, weight).Descent)
   };

   double GetWidth(string text, string families, double size, double weight, int style)
   {
      return _measurer.GetWidth(text,
                                new TextFont(Has(TextStyles.Monospace) ? "monospace" : families,
                                             Has(TextStyles.Subscript | TextStyles.Superscript) ? size / RaisedTextReduction : size,
                                             Has(TextStyles.Bold) ? TextFont.BoldWeight : weight,
                                             Has(TextStyles.Italic)));

      bool Has(TextStyles any) => ((TextStyles)style & any) != 0;
   }

   (double Ascent, double Descent) GetHeight(string families, double size, double weight) => _measurer.GetHeight(new TextFont(families, size, weight, IsItalic: false));

   ///<summary>The numbers are Mermaid's.</summary>
   [Flags]
   enum TextStyles
   {
      Bold = 1,
      Italic = 2,
      Monospace = 4,
      Subscript = 8,
      Superscript = 16
   }
}
