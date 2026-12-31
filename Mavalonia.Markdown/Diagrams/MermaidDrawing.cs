using System.Diagnostics.CodeAnalysis;

namespace Mavalonia.Markdown.Diagrams;

///<summary>What comes of drawing a diagram: its <see cref="Svg"/>, or else the <see cref="Error"/> in what describes it.</summary>
sealed class MermaidDrawing
{
   MermaidDrawing(string? svg, DiagramError? error)
   {
      Svg = svg;
      Error = error;
   }

   internal static MermaidDrawing Of(string svg) => new(svg, error: null);

   internal static MermaidDrawing NotDrawnFor(DiagramError error) => new(svg: null, error);

   internal string? Svg { get; }

   internal DiagramError? Error { get; }

   [MemberNotNullWhen(true, nameof(Svg))]
   [MemberNotNullWhen(false, nameof(Error))]
   internal bool IsDrawn => Svg is not null;
}
