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
   private static partial Regex SemicolonAfterTheStartOfAFlowchart { get; }

   public DrawnDiagram Draw(string description, DiagramLooks looks)
   {
      try
      {
         return DrawnDiagram.As(ImageOf(MermaidRenderer.RenderSvg(AsMermaiderReadsIt(description), OptionsFor(looks))));
      }
      catch(MermaidParseException error) // All that it throws for what isn't a diagram, or is too large to be one: found by giving it 45,000 broken ones, of 22 types.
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
