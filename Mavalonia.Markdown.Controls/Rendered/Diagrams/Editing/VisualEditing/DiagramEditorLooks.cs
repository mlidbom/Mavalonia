using Avalonia.Media;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>What the page of the <see cref="DiagramEditor"/> draws a diagram with, for it to look as in the document.</summary>
///<param name="Theme">The theme of the diagram.</param>
///<param name="Background">What is behind the diagram.</param>
readonly record struct DiagramEditorLooks(DiagramTheme Theme, Color Background)
{
   internal static DiagramEditorLooks From(MarkdownAppearance appearance) => new(appearance.DiagramTheme, appearance.ColourBehindDiagrams);

   internal string BackgroundInCss => $"#{Background.R:x2}{Background.G:x2}{Background.B:x2}";
}
