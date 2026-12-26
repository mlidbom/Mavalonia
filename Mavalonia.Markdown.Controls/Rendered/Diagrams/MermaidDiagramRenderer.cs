using System.Text.RegularExpressions;
using Avalonia.Media;
using Avalonia.Svg.Skia;
using Mermaider;
using RenderOptions = Mermaider.Models.RenderOptions;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Draws the diagrams that are described in Mermaid, with Mermaider.</summary>
//todo: Mermaider 0.20.2 refuses some valid Mermaid, which is then shown as code with an error: in flowcharts `click`, `a@{ shape: ... }`, `a e1@--> b` and two statements on a line, and all use case diagrams.
// It shows some wrong: `List~int~` rather than `List<int>`, and an attribute that is both PK and FK as FK only. See what a later version does with these.
sealed partial class MermaidDiagramRenderer : IDiagramRenderer
{
   ///<summary>The semicolon that may end the first line of a flowchart.</summary>
   [GeneratedRegex(@"(?<=^[ \t]*(graph|flowchart)[ \t]+\w+[ \t]*);(?=[ \t]*\r?$)", RegexOptions.Multiline)]
   static partial Regex SemicolonAfterTheStartOfAFlowchart { get; }

   //bug: A flowchart of 13 boxes with an arrow from each to every other takes longer than the 5 s that Mermaider gives itself (ResourceLimits.RenderDeadline). It then throws an OperationCanceledException, which isn't caught here, so it surfaces where the view is laid out. One of 8 boxes holds up the UI thread for 1 s.
   //bug: 500 subgraphs inside one another overflow the stack in Mermaider, which ends the application. Its ResourceLimits.MaxRecursionDepth doesn't limit those.
   //bug: Of a description with a control character in it, such as that of an ANSI escape code, Mermaider makes an SVG with nothing in it, and of `classDiagram` or `sequenceDiagram` alone one of 1 by 1. A view then shows neither the code, nor a diagram, nor an error.
   public DrawnDiagram Draw(string description, DiagramLooks looks)
   {
      try
      {
         return DrawnDiagram.As(ImageOf(MermaidRenderer.RenderSvg(AsMermaiderReadsIt(description), OptionsFor(looks))));
      }
      catch(MermaidParseException error) // All that it threw for 45,000 broken ones, of 22 types: for what isn't a diagram, or is too large to be one.
      {
         return DrawnDiagram.NotDrawnFor(Told(error));
      }
   }

   ///<summary>Mermaider takes a semicolon at the end of any line but the first, where Mermaid does too: its introduction has <c>graph TD;</c>.</summary>
   static string AsMermaiderReadsIt(string description) => SemicolonAfterTheStartOfAFlowchart.Replace(description, "");

   static RenderOptions OptionsFor(DiagramLooks looks) => new()
   {
      Bg = InHexadecimal(looks.Background),
      Fg = InHexadecimal(looks.Foreground),
      Accent = InHexadecimal(looks.Accent),
      Font = looks.Font,
      MonoFont = looks.MonospaceFont,
      ResolveColors = true, // Otherwise it has colours that only browsers work out, and boxes are black.
      Gradient = false,
      Elevation = 0
   };

   static string InHexadecimal(Color colour) => $"#{colour.R:X2}{colour.G:X2}{colour.B:X2}";

   static SvgImage ImageOf(string svg) => new() { Source = SvgSource.LoadFromSvg(svg) };

   static string Told(MermaidParseException error)
   {
      var where = error.Line is {} line ? $"Line {line}: " : "";
      var expected = error.Expected is { Length: > 0 } ? $" Expected: {error.Expected}." : "";
      return $"{where}{(error.Problem ?? error.Message).TrimEnd('.')}.{expected}";
   }
}
