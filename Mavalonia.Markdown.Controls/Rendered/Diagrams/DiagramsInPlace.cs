using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Markdown as a <see cref="MarkdownView"/> displays it: with diagrams in place of the code that describes them.</summary>
sealed class DiagramsInPlace
{
   readonly RenderedMarkdown _original;

   ///<param name="original">The markdown, with the code.</param>
   ///<param name="isShownAsADiagram">Whether a diagram can be drawn of a block of code.</param>
   internal DiagramsInPlace(RenderedMarkdown original, Func<CodeBlock, bool> isShownAsADiagram)
   {
      _original = original;
      List<RenderedBlock> blocks = [..original.Blocks.Select(DiagramInPlaceOf)];
      Applied = blocks.OfType<DiagramBlock>().Any() ? original.With(blocks) : original;

      RenderedBlock DiagramInPlaceOf(RenderedBlock block) => block is CodeBlock code && isShownAsADiagram(code) ? new DiagramBlock(code) : block;
   }

   ///<summary>The markdown with the diagrams, whose text is that of the code. The original itself when it has none.</summary>
   internal RenderedMarkdown Applied { get; }

   ///<summary>Whether another of <paramref name="original"/> would be the same, so that <see cref="Applied"/> needn't be laid out anew. What the code of the same markdown describes is the same too.</summary>
   internal bool IsOf(RenderedMarkdown original) => original == _original;
}
