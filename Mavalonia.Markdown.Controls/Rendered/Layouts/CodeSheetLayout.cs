using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>How markdown is laid out that is a sheet of code, such as a side of a diff: the code has no box of its own, and so no space around it in that.</summary>
///<param name="GetSpaceAbove">Gives the space between a block and the one before it.</param>
sealed record CodeSheetLayout(Func<RenderedBlock, double> GetSpaceAbove);
