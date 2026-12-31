using System.Xml.Linq;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>A <c>text</c> of an SVG: some lines, each of parts that may differ in looks.</summary>
sealed class SvgText
{
   static readonly XName Space = XNamespace.Xml + "space";

   readonly XElement _element;
   readonly TextFont _font;
   readonly SkiaTextMeasurer _measurer;

   internal SvgText(XElement element, TextFont font, SkiaTextMeasurer measurer)
   {
      _element = element;
      _font = font;
      _measurer = measurer;
   }

   ///<summary>Puts a <c>text</c> of its own in the SVG for each run, where a browser would draw it. Does nothing where Svg.Skia draws all of it there anyway.</summary>
   internal void PlaceRuns()
   {
      var lines = new SvgTextReader(_element, _font, _measurer).ReadLines();
      if(BaselineShift == 0 && lines.All(it => it.IsUniform)) return;

      _element.ReplaceWith(lines.SelectMany(PlacedRunsOf).ToList());
   }

   double BaselineShift => _element.Attribute("dominant-baseline")?.Value is {} baseline ? DominantBaseline.GetShift(baseline, _font, _measurer) : 0;

   ///<summary>How much of a line is before the point that it's placed at.</summary>
   double PartBeforeTheAnchor => _element.AncestorsAndSelf().Select(it => it.Attribute("text-anchor")?.Value).FirstOrDefault(it => it is not null) switch
   {
      "middle" => 0.5,
      "end" => 1,
      _ => 0
   };

   IEnumerable<XElement> PlacedRunsOf(SvgTextLine line)
   {
      var x = line.X - PartBeforeTheAnchor * line.Width;
      var y = line.Y + BaselineShift;
      foreach(var (part, run) in line.Parts.SelectMany(part => part.Runs.Select(run => (part, run))))
      {
         if(!string.IsNullOrWhiteSpace(run.Text)) yield return PlacedRun(run.Text, part, x, y);
         x += run.Width;
      }
   }

   XElement PlacedRun(string text, SvgTextPart part, double x, double y)
   {
      var run = new XElement(_element.Name, _element.Attributes(), text);
      foreach(var attribute in part.Attributes) run.SetAttributeValue(attribute.Name, attribute.Value);
      foreach(var placement in new[] { "dy", "dominant-baseline" }) run.SetAttributeValue(placement, null);
      run.SetAttributeValue("text-anchor", "start");
      run.SetAttributeValue(Space, "preserve");
      run.SetNumber("x", x);
      run.SetNumber("y", y);
      return run;
   }
}
