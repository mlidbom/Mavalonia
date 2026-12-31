using Mavalonia.Markdown.Diagrams;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>Why code that should describe a diagram is shown as code. It isn't of the markdown, but shown beside it.</summary>
sealed class DiagramErrorBlock : RenderedBlock
{
   static readonly TextFormatting FormattingOfCode = new(TextFormats.Code);

   internal DiagramErrorBlock(CodeBlock code, DiagramError error) : base(code.Containers, TextOf(error, code.Text.Source), code.Source) {}

   static RenderedText TextOf(DiagramError error, SourceRange code) => RenderedText.StandingFor(code, error.Parts.Select(it => (it.Text, it.IsCode ? FormattingOfCode : TextFormatting.None)));

   internal override bool IsTheSameKindAs(RenderedBlock other) => other is DiagramErrorBlock;
}
