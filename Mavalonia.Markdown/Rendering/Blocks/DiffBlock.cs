namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Code in the language <c>diff</c> that is shown as what it was before the change and what it is after that, side by side.</summary>
sealed class DiffBlock : VisualizedCodeBlock
{
   ///<param name="code">Code that <see cref="CodeBlock.DescribesDiff"/>.</param>
   internal DiffBlock(CodeBlock code) : base(code, code.Text.Value) {}
}
