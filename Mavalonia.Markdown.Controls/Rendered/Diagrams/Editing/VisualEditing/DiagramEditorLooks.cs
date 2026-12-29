using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>What the page of the <see cref="DiagramEditor"/> draws a diagram with.</summary>
///<param name="Theme">One of Mermaid's own.</param>
///<param name="Background">What is behind the diagram.</param>
readonly record struct DiagramEditorLooks(string Theme, Color Background)
{
   internal static DiagramEditorLooks From(MarkdownAppearance appearance) => new(appearance.IsDark ? "dark" : "default", ((ImmutableSolidColorBrush)appearance.BackgroundOfDiagrams).Color);

   internal string BackgroundInCss => $"#{Background.R:x2}{Background.G:x2}{Background.B:x2}";
}
