using System.Globalization;
using System.Xml.Linq;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing;

static class SvgElementEX
{
   extension(XElement @this)
   {
      ///<summary>The attribute <paramref name="name"/>, which may be in pixels, such as <c>14px</c>. Null when there is none, or it's no number.</summary>
      internal double? GetNumber(string name) =>
         @this.Attribute(name)?.Value.Replace("px", "", StringComparison.Ordinal) is {} text && double.TryParse(text, CultureInfo.InvariantCulture, out var number) ? number : null;

      internal void SetNumber(string name, double number) => @this.SetAttributeValue(name, Math.Round(number, 2).ToString(CultureInfo.InvariantCulture));
   }
}
