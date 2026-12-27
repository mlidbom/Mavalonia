using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>The changes that make each of some blocks an item of a list, or no longer one: one block after the other, each in what is rendered after the change before it.</summary>
///<remarks>
/// A block is found again by its number, so only changes are made that leave all blocks their text, and with it their numbers. In another container, markdown may read otherwise what is written the same:<br/>
/// a line right below the block may become a part of it, and a line of its own text the start of another block, such as that of the task <c>- [ ] 1. a</c> outside its list.<br/>
/// A block that no change can be made to without that stays as it is.
///</remarks>
class ChangesToEachBlock
{
   ///<summary>The ways to make a change to a block of what is rendered, the best first. None when there is nothing to change.</summary>
   internal delegate IEnumerable<SourceChange> WaysToChange(RenderedMarkdown rendered, RenderedBlock block);

   readonly IReadOnlyList<int> _numbersOfTheBlocks;

   internal ChangesToEachBlock(RenderedMarkdown rendered, IEnumerable<RenderedBlock> blocks) => _numbersOfTheBlocks = [..blocks.Select(rendered.NumberOf)];

   ///<summary>To each block, what each of <paramref name="steps"/> does to it, one after the other.</summary>
   internal IEnumerable<Func<RenderedMarkdown, SourceChange?>> Of(params IReadOnlyList<WaysToChange> steps) =>
      _numbersOfTheBlocks.SelectMany(_ => steps, (number, ways) => (Func<RenderedMarkdown, SourceChange?>)(rendered => ChangeThatKeepsAllText(rendered, number, ways)));

   static SourceChange? ChangeThatKeepsAllText(RenderedMarkdown rendered, int number, WaysToChange ways)
   {
      return ways(rendered, rendered.Blocks[number]).Concat(WaysWithTheStartsOfItsLinesEscaped()).FirstOrDefault(it => KeepsAllText(rendered, number, it.After));

      IEnumerable<SourceChange> WaysWithTheStartsOfItsLinesEscaped() =>
         EscapeTheStartsOfItsLines(rendered, rendered.Blocks[number]) is {} escaping ? ways(escaping.After, escaping.After.Blocks[number]).Select(escaping.FollowedBy) : [];
   }

   static SourceChange? EscapeTheStartsOfItsLines(RenderedMarkdown rendered, RenderedBlock block) =>
      new TextReplacement(RenderedRange.OfAll(rendered, block, block), FormattedText.Of(rendered, block).WithTheStartOfItsLinesEscaped).ThatLooksRight();

   static bool KeepsAllText(RenderedMarkdown rendered, int number, RenderedMarkdown after) =>
      after.Blocks.Count == rendered.Blocks.Count
   && rendered.Blocks.Zip(after.Blocks).Index().All(it => HaveTheSameText(it.Item.First, it.Item.Second) || (it.Index == number && BecomesATaskByItsText(it.Item.First, it.Item.Second)));

   ///<summary>But for empty lines at the end of it, which text has only as long as it isn't right before a list.</summary>
   static bool HaveTheSameText(RenderedBlock before, RenderedBlock after) => before.Text.Value.TrimEnd('\n') == after.Text.Value.TrimEnd('\n');

   ///<summary>Whether <paramref name="before"/>, such as <c>[ ] a</c>, starts with what is the box of a task in the item of a list that it becomes.</summary>
   static bool BecomesATaskByItsText(RenderedBlock before, RenderedBlock after) => before is not TaskParagraph && after is TaskParagraph;
}
