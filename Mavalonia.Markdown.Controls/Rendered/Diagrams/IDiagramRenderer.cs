namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Draws the diagrams that are described in a language, such as Mermaid.</summary>
interface IDiagramRenderer
{
   ///<summary>Whether <paramref name="description"/> can be drawn, and so whether there's an error in it, is the same whatever the <paramref name="looks"/>.</summary>
   DrawnDiagram Draw(string description, DiagramLooks looks);
}
