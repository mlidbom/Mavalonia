using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing;

///<summary>The shadow that a shape in an SVG has by CSS, such as <c>drop-shadow(4px 4px 0 rgb(0 0 0 / 0.06))</c>.</summary>
///<remarks>A filter of SVG itself would do too, but Svg.Skia took up to 15 s to draw a diagram with thousands of them.</remarks>
sealed partial class SvgShadow
{
   [GeneratedRegex(@"^drop-shadow\((?<x>[-.\d]+)(px)? (?<y>[-.\d]+)(px)? (?<blur>[.\d]+)(px)? rgb\((?<red>\d+) (?<green>\d+) (?<blue>\d+) / (?<opacity>[.\d]+)\)\)$", RegexOptions.ExplicitCapture)]
   private static partial Regex InCss { get; }

   readonly Match _shadow;

   SvgShadow(Match shadow) => _shadow = shadow;

   ///<summary>Puts the shadow of <paramref name="shape"/>, if it has one, in the SVG as a shape of its own, behind it.</summary>
   internal static void ReplaceIn(XElement shape)
   {
      if(shape.Attribute("filter") is not {} filter || InCss.Match(filter.Value) is not { Success: true } shadow) return;

      filter.Remove();
      shape.AddBeforeSelf(new SvgShadow(shadow).Of(shape));
   }

   string this[string part] => _shadow.Groups[part].Value;

   ///<summary>Shadows that are blurred alike share it.</summary>
   string NameOfTheBlur => $"shadow-blurred-by-{this["blur"]}";

   string Colour => $"rgb({this["red"]},{this["green"]},{this["blue"]})";

   ///<summary>A copy of <paramref name="shape"/> in the colour of the shadow, a little aside.</summary>
   XElement Of(XElement shape)
   {
      var copy = new XElement(shape);
      copy.SetAttributeValue("id", null);
      if(copy.Attribute("fill")?.Value != "none") copy.SetAttributeValue("fill", Colour);
      if(copy.Attribute("stroke") is { Value: not "none" } stroke) stroke.Value = Colour;

      var shadow = new XElement(SkiaSvgAdapter.Svg + "g", new XAttribute("transform", $"translate({this["x"]},{this["y"]})"), new XAttribute("opacity", this["opacity"]), copy);
      if(double.Parse(this["blur"], CultureInfo.InvariantCulture) > 0) Blur(copy, shadow);
      return shadow;
   }

   ///<summary>Only in a theme that a diagram asks for itself.</summary>
   void Blur(XElement copy, XElement shadow)
   {
      copy.SetAttributeValue("filter", $"url(#{NameOfTheBlur})");
      shadow.AddFirst(new XElement(SkiaSvgAdapter.Svg + "filter", new XAttribute("id", NameOfTheBlur), new XElement(SkiaSvgAdapter.Svg + "feGaussianBlur", new XAttribute("stdDeviation", this["blur"]))));
   }
}
