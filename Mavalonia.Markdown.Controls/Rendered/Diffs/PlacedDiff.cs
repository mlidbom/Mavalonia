using Avalonia;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>A diff where it's shown in a view.</summary>
///<param name="Code">The block of it: a <see cref="DiffBlock"/> where it's shown side by side, and the code itself where it's shown as it's written.</param>
///<param name="Bounds">Where all of it is in the view.</param>
readonly record struct PlacedDiff(CodeBlock Code, Rect Bounds)
{
   internal DiffLayout Layout => Code is DiffBlock ? DiffLayout.SideBySide : DiffLayout.Unified;
}
