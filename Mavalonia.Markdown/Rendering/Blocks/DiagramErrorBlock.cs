using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Why code that should describe a diagram is shown as code. It isn't of the markdown, but shown beside it.</summary>
sealed class DiagramErrorBlock : RenderedBlock
{
   internal DiagramErrorBlock(CodeBlock code, string error) : base(code.Containers, RenderedText.StandingFor(code.Text.Source, error, TextFormatting.None), code.Source) {}

   internal override bool IsTheSameKindAs(RenderedBlock other) => other is DiagramErrorBlock;
}
