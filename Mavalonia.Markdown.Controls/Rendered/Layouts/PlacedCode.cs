using Avalonia;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Code where it's shown in a view.</summary>
///<param name="Block">The block of it: a <see cref="VisualizedCodeBlock"/> where that is shown in place of the code.</param>
///<param name="Bounds">Where it's drawn in the view.</param>
///<param name="ButtonsStart">How far to the left its buttons can start.</param>
readonly record struct PlacedCode(CodeBlock Block, Rect Bounds, double ButtonsStart)
{
   ///<summary>What it's shown in when it's a diff. Null when it isn't one.</summary>
   internal DiffLayout? DiffLayout => Block switch
   {
      DiffBlock => Controls.DiffLayout.SideBySide,
      { DescribesDiff: true } => Controls.DiffLayout.Unified,
      _ => null
   };
}
