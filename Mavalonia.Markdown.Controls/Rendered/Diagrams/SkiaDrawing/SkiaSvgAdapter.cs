using System.Xml.Linq;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing;

///<summary>Changes the SVG of a diagram so that Svg.Skia draws it as a browser draws the original.</summary>
///<remarks>
/// Svg.Skia knows nothing of shadows by CSS, puts the parts of a line that differ in looks in the wrong places, and aligns the middle of text otherwise.<br/>
/// It takes Mermaid's SVG alone: one whose colours are written out, with a <c>viewBox</c>.
///</remarks>
sealed class SkiaSvgAdapter
{
   internal static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

   ///<summary>That of text which says none.</summary>
   static readonly TextFont DefaultFont = new("sans-serif", 16, TextFont.NormalWeight, IsItalic: false);

   readonly SkiaTextMeasurer _measurer;

   internal SkiaSvgAdapter(SkiaTextMeasurer measurer) => _measurer = measurer;

   internal string Adapt(string svg)
   {
      var root = XElement.Parse(svg, LoadOptions.PreserveWhitespace);
      SetSize(root);
      Adapt(root, DefaultFont);
      return root.ToString(SaveOptions.DisableFormatting);
   }

   ///<summary>Mermaid says that it's as wide as what it's shown in.</summary>
   static void SetSize(XElement root)
   {
      var viewBox = root.Attribute("viewBox")!.Value.Split(' ');
      root.SetAttributeValue("width", viewBox[2]);
      root.SetAttributeValue("height", viewBox[3]);
   }

   void Adapt(XElement element, TextFont fontAround)
   {
      var font = fontAround.Within(element);
      if(element.Name == Svg + "text") new SvgText(element, font, _measurer).PlaceRuns();
      else foreach(var child in element.Elements().ToList()) Adapt(child, font);

      SvgShadow.ReplaceIn(element);
   }
}
