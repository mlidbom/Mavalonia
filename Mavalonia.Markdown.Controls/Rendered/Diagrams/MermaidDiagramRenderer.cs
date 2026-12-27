using System.Text.RegularExpressions;
using Avalonia.Media;
using Avalonia.Svg.Skia;
using Mermaider;
using Mermaider.Models;
using RenderOptions = Mermaider.Models.RenderOptions;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Draws the diagrams that are described in Mermaid, with our fork of Mermaider, https://github.com/mlidbom/mermaider.</summary>
//todo: Mermaider 0.20.2, and so our fork of it, refuses some valid Mermaid, which is then shown as code with an error: in flowcharts `click`, `a@{ shape: ... }`, `a e1@--> b` and two statements on a line, and all use case diagrams.
// It shows some wrong: `List~int~` rather than `List<int>`, and an attribute that is both PK and FK as FK only.
// See what a later version does with these, or fix them in the fork.
sealed partial class MermaidDiagramRenderer : IDiagramRenderer
{
   ///<summary>The semicolon that may end the first line of a flowchart.</summary>
   [GeneratedRegex(@"(?<=^[ \t]*(graph|flowchart)[ \t]+\w+[ \t]*);(?=[ \t]*\r?$)", RegexOptions.Multiline)]
   static partial Regex SemicolonAfterTheStartOfAFlowchart { get; }

   ///<summary>As many characters as Mermaid itself takes. It bounds how many parts can be inside one another, which Mermaider's own limits don't, and each takes some of the stack.</summary>
   static readonly ResourceLimits Limits = ResourceLimits.Default with { MaxInputLength = 50_000, RenderDeadline = TimeSpan.FromSeconds(5) };

   public DrawnDiagram Draw(string description, DiagramLooks looks)
   {
      try
      {
         var svg = SvgSource.LoadFromSvg(MermaidRenderer.RenderSvg(AsMermaiderReadsIt(description), OptionsFor(looks)));
         return HasNothingInIt(svg) ? DrawnDiagram.NotDrawnFor("There is nothing in it that can be drawn.") : DrawnDiagram.As(() => new SvgImage { Source = svg });
      }
      // These are all that it threw for 45,000 broken descriptions, of 22 types of diagrams, and for the largest that it takes.
      //bug: Mermaider throws a MermaidRenderException for a number in a pie or a treemap with a digit that isn't ASCII, such as the full-width `４` that is typed in Japanese. That surfaces, and ends an application that doesn't handle it. Fix it in the fork, whose patterns take any digit for one that it can parse.
      catch(MermaidResourceLimitException)
      {
         return DrawnDiagram.NotDrawnFor("It's too large to be drawn.");
      }
      catch(MermaidParseException error)
      {
         return DrawnDiagram.NotDrawnFor(Told(error));
      }
      catch(OperationCanceledException) // Such as for 13 boxes with an arrow from each to every other.
      {
         return DrawnDiagram.NotDrawnFor($"It takes longer than {Limits.RenderDeadline!.Value.TotalSeconds} seconds to draw, as so much in it is connected.");
      }
   }

   ///<summary>Mermaider says nothing of what it finds no diagram in, such as <c>classDiagram</c> alone, nor of a control character that it can't write in an SVG.</summary>
   static bool HasNothingInIt(SvgSource svg) => svg.Picture is not { CullRect: { Width: > 1, Height: > 1 } };

   ///<summary>Mermaider takes a semicolon at the end of any line but the first, where Mermaid does too: its introduction has <c>graph TD;</c>.</summary>
   static string AsMermaiderReadsIt(string description) => SemicolonAfterTheStartOfAFlowchart.Replace(description, "");

   static RenderOptions OptionsFor(DiagramLooks looks) => new()
   {
      Bg = InHexadecimal(looks.Background),
      Fg = InHexadecimal(looks.Foreground),
      Accent = InHexadecimal(looks.Accent),
      Font = looks.Font,
      //bug: Japanese in the monospace font, such as the type of a member of a class, is drawn over what is beside it, as Mermaider estimates the width of all text in that font. See what a later version does with it, or fix it in the fork.
      MonoFont = looks.MonospaceFont,
      MeasureText = new SvgTextMeasurer(looks.Font).GetWidth, // Otherwise it estimates how wide text is, knowing nothing of the font, and long text sticks out of its label.
      ResolveColors = true, // Otherwise it has colours that only browsers work out, and boxes are black.
      Gradient = false,
      Elevation = 0,
      Limits = Limits
   };

   static string InHexadecimal(Color colour) => $"#{colour.R:X2}{colour.G:X2}{colour.B:X2}";

   static string Told(MermaidParseException error)
   {
      var where = error.Line is {} line ? $"Line {line}: " : "";
      var expected = error.Expected is { Length: > 0 } ? $" Expected: {error.Expected}." : "";
      return $"{where}{(error.Problem ?? error.Message).TrimEnd('.')}.{expected}";
   }
}
