using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Markdown as a <see cref="MarkdownView"/> displays it: with the visualizations of code, such as diagrams, in place of that code.</summary>
sealed class VisualizationsInPlace
{
   readonly RenderedMarkdown _original;
   readonly IReadOnlyList<CodeBlock> _visualized;

   ///<param name="original">The markdown, with the code.</param>
   ///<param name="isVisualized">Whether a block of code is shown as its visualization.</param>
   internal VisualizationsInPlace(RenderedMarkdown original, Func<CodeBlock, bool> isVisualized)
   {
      _original = original;
      _visualized = VisualizedIn(original, isVisualized);
      Applied = _visualized.Count == 0 ? original : original.With([..original.Blocks.Select(it => it is CodeBlock code && _visualized.Contains(code) ? VisualizedCodeBlock.Of(code) : it)]);
   }

   static List<CodeBlock> VisualizedIn(RenderedMarkdown markdown, Func<CodeBlock, bool> isVisualized) => [..markdown.Blocks.OfType<CodeBlock>().Where(isVisualized)];

   ///<summary>The markdown with the visualizations, whose text is that of the code. The original itself when it has none.</summary>
   internal RenderedMarkdown Applied { get; }

   ///<summary>Whether another of <paramref name="original"/> and <paramref name="isVisualized"/> would be the same, so that <see cref="Applied"/> needn't be laid out anew.</summary>
   internal bool IsOf(RenderedMarkdown original, Func<CodeBlock, bool> isVisualized) => original == _original && VisualizedIn(original, isVisualized).SequenceEqual(_visualized);
}
