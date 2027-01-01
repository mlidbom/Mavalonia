using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>The changes that make each of some blocks an item of a list, or no longer one: one block after the other, each in what is rendered after the change before it.</summary>
///<remarks>
/// A block is found again by its number, so only changes are made that leave all blocks their text, and with it their numbers: see <see cref="BlockChange.ThatKeepsAllText"/>.<br/>
/// A block that no change can be made to without that stays as it is.
///</remarks>
class ChangesToEachBlock
{
   readonly IReadOnlyList<int> _numbersOfTheBlocks;

   internal ChangesToEachBlock(RenderedMarkdown rendered, IEnumerable<RenderedBlock> blocks) => _numbersOfTheBlocks = [..blocks.Select(rendered.NumberOf)];

   ///<summary>To each block, what each of <paramref name="steps"/> does to it, one after the other.</summary>
   internal IEnumerable<Func<RenderedMarkdown, SourceChange?>> Of(params IReadOnlyList<BlockChange.Ways> steps) =>
      _numbersOfTheBlocks.SelectMany(_ => steps, (number, ways) => (Func<RenderedMarkdown, SourceChange?>)(rendered => PartOfADocument.WorkOut(rendered, rendered.Blocks[number], rendered.Blocks[number], part => new BlockChange(part.Rendered, part.BlockWithNumber(number), ways).ThatKeepsAllText())));
}
