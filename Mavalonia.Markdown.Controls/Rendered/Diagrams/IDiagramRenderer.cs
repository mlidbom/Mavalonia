using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Draws the diagrams that are described in a language, such as Mermaid.</summary>
interface IDiagramRenderer
{
   ///<summary>Whether <paramref name="description"/> can be drawn, and so whether there's an error in it, is the same whatever the <paramref name="theme"/>.</summary>
   ///<remarks>It's done on a <see cref="DeepStackThread"/>, one diagram at a time: one may take seconds, and have thousands of parts inside one another.</remarks>
   DrawnDiagram Draw(string description, DiagramTheme theme);
}
