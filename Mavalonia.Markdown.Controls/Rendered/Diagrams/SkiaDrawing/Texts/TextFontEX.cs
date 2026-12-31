using System.Xml.Linq;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

static class TextFontEX
{
   ///<summary>The font of the text in <paramref name="element"/> of an SVG, where that of what is around it is this one.</summary>
   internal static TextFont Within(this TextFont @this, XElement element) => new(
      element.Attribute("font-family")?.Value ?? @this.Families,
      element.GetNumber("font-size") ?? @this.Size,
      element.Attribute("font-weight")?.Value switch
      {
         "bold" => TextFont.BoldWeight,
         "normal" => TextFont.NormalWeight,
         _ => element.GetNumber("font-weight") ?? @this.Weight
      },
      element.Attribute("font-style")?.Value is {} style ? style == "italic" : @this.IsItalic);
}
