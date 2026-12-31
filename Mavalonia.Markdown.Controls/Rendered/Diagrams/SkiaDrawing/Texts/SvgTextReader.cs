using System.Xml.Linq;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>Reads the lines of a <c>text</c> of an SVG, and measures them.</summary>
sealed class SvgTextReader
{
   readonly XElement _element;
   readonly TextFont _font;
   readonly SkiaTextMeasurer _measurer;

   internal SvgTextReader(XElement element, TextFont font, SkiaTextMeasurer measurer)
   {
      _element = element;
      _font = font;
      _measurer = measurer;
   }

   internal IReadOnlyList<SvgTextLine> ReadLines()
   {
      List<SvgTextLine> lines = [];
      foreach(var text in TextsIn(_element).Where(it => !it.Ancestors(SkiaSvgAdapter.Svg + "title").Any()))
      {
         IReadOnlyList<XElement> around = [..text.Ancestors().TakeWhile(it => it != _element).Reverse()];
         if(around.FirstOrDefault(it => PlacesALineAt(it, text)) is {} placing) lines.Add(new SvgTextLine(placing.GetNumber("x") ?? 0, placing.GetNumber("y") ?? 0));
         else if(lines.Count == 0) lines.Add(new SvgTextLine(_element.GetNumber("x") ?? 0, (_element.GetNumber("y") ?? 0) + (_element.GetNumber("dy") ?? 0)));

         lines[^1].Add(ReadPart(text, around));
      }

      return lines;
   }

   ///<summary>Whether <paramref name="element"/>, which <paramref name="text"/> is in, is placed by itself, rather than after what is before it, and starts with that text.</summary>
   static bool PlacesALineAt(XElement element, XText text) => element.Attribute("x") is not null && TextsIn(element).First() == text;

   static IEnumerable<XText> TextsIn(XElement element) => element.DescendantNodes().OfType<XText>();

   ///<param name="text">The text of the part.</param>
   ///<param name="around">The elements around it, from the outermost in.</param>
   SvgTextPart ReadPart(XText text, IReadOnlyList<XElement> around)
   {
      var font = around.Aggregate(_font, (outer, element) => outer.Within(element));
      return new SvgTextPart(_measurer.GetRuns(text.Value, font), [..around.SelectMany(it => it.Attributes())]);
   }
}
