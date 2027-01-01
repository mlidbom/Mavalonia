using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Comparison.Cases;

///<summary>What can be selected in a document when an edit is made. A selection that starts and ends at the same position is the caret.</summary>
static class Selections
{
   ///<summary>Each stretch of the text.</summary>
   internal static IEnumerable<(RenderedPosition Start, RenderedPosition End)> GetStretches(RenderedMarkdown rendered)
   {
      var positions = rendered.Blocks.SelectMany(block => Enumerable.Range(0, block.Text.Length + 1).Select(it => new RenderedPosition(block, it))).DistinctBy(it => it.Offset).ToList();
      return positions.SelectMany((start, number) => positions.Skip(number + 1).Select(end => (start, end)));
   }

   ///<summary>The caret at the start and at the end of each block.</summary>
   internal static IEnumerable<(RenderedPosition Start, RenderedPosition End)> GetCarets(RenderedMarkdown rendered) =>
      rendered.Blocks
              .SelectMany(it => new[] { RenderedPosition.AtTheStartOf(it), RenderedPosition.AtTheEndOf(it) })
              .DistinctBy(it => it.Offset)
              .Select(it => (it, it));
}
