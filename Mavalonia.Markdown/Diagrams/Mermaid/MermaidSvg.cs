using System.Globalization;
using System.Xml;

namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>What there is to know of an SVG that Mermaid has made before it's drawn.</summary>
sealed class MermaidSvg
{
   static readonly HashSet<string> Shapes = ["circle", "ellipse", "image", "line", "path", "polygon", "polyline", "rect", "text"];

   ///<summary>What they hold is drawn only where something else says so.</summary>
   static readonly HashSet<string> Definitions = ["defs", "marker", "style"];

   internal MermaidSvg(string svg)
   {
      using var reader = XmlReader.Create(new StringReader(svg));
      reader.MoveToContent();
      var viewBox = reader.GetAttribute("viewBox")!.Split(' ');
      Width = double.Parse(viewBox[2], CultureInfo.InvariantCulture);
      Height = double.Parse(viewBox[3], CultureInfo.InvariantCulture);
      HasShapes = HasShapesAfter(reader);
   }

   internal double Width { get; }
   internal double Height { get; }

   ///<summary>Whether anything is seen. Of <c>flowchart TD</c> alone, Mermaid makes an SVG with nothing in it.</summary>
   internal bool HasShapes { get; }

   static bool HasShapesAfter(XmlReader reader)
   {
      reader.Read();
      while(!reader.EOF)
      {
         if(IsAtOneOf(Shapes)) return true;
         if(IsAtOneOf(Definitions)) reader.Skip();
         else reader.Read();
      }

      return false;

      bool IsAtOneOf(HashSet<string> elements) => reader.NodeType == XmlNodeType.Element && elements.Contains(reader.LocalName);
   }
}
