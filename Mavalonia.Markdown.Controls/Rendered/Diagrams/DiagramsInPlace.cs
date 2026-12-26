using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>Markdown as a <see cref="MarkdownView"/> displays it: with diagrams in place of the code that describes them.</summary>
sealed class DiagramsInPlace
{
   readonly RenderedMarkdown _original;
   readonly IReadOnlyList<CodeBlock> _shownAsDiagrams;

   ///<param name="original">The markdown, with the code.</param>
   ///<param name="isShownAsADiagram">Whether a diagram is drawn of a block of code.</param>
   internal DiagramsInPlace(RenderedMarkdown original, Func<CodeBlock, bool> isShownAsADiagram)
   {
      _original = original;
      _shownAsDiagrams = ShownAsDiagramsIn(original, isShownAsADiagram);
      Applied = _shownAsDiagrams.Count == 0 ? original : original.With([..original.Blocks.Select(it => it is CodeBlock code && _shownAsDiagrams.Contains(code) ? new DiagramBlock(code) : it)]);
   }

   static List<CodeBlock> ShownAsDiagramsIn(RenderedMarkdown markdown, Func<CodeBlock, bool> isShownAsADiagram) => [..markdown.Blocks.OfType<CodeBlock>().Where(isShownAsADiagram)];

   ///<summary>The markdown with the diagrams, whose text is that of the code. The original itself when it has none.</summary>
   internal RenderedMarkdown Applied { get; }

   ///<summary>Whether another of <paramref name="original"/> and <paramref name="isShownAsADiagram"/> would be the same, so that <see cref="Applied"/> needn't be laid out anew.</summary>
   internal bool IsOf(RenderedMarkdown original, Func<CodeBlock, bool> isShownAsADiagram) => original == _original && ShownAsDiagramsIn(original, isShownAsADiagram).SequenceEqual(_shownAsDiagrams);
}
