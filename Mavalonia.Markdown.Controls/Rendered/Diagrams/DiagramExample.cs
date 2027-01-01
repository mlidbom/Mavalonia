using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>A small diagram that a person can insert, to start from.</summary>
sealed class DiagramExample
{
   ///<param name="source">That of the diagram.</param>
   ///<param name="name">Null when it's that of the type.</param>
   internal DiagramExample(string source, string? name = null)
   {
      Source = source.ReplaceLineEndings("\n");
      Name = name ?? MermaidDiagramTypes.Of(source)!.Name;
   }

   ///<summary>What a person chooses it by.</summary>
   internal string Name { get; }

   internal string Source { get; }
}
