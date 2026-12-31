using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Takes the block that the caret is in out of the innermost container it is inside.</summary>
class LeavingAContainer
{
   readonly Caret _caret;

   internal LeavingAContainer(Caret caret) => _caret = caret;

   ///<summary>As when the caret is at the start of <paramref name="block"/>.</summary>
   internal static LeavingAContainer Of(RenderedBlock block, RenderedMarkdown rendered) => new(Caret.AtTheStartOf(block, rendered));

   RenderedMarkdown Rendered => _caret.Rendered;
   RenderedBlock Block => _caret.Block;
   BlockContainers ContainersAround => Block.Containers.WithoutTheInnermost;

   ///<summary>Out of a list inside an item of another list, the block becomes the next item of that other list.</summary>
   internal SourceChange Change() => MoveInto(Block.Containers.Innermost is ListItem item ? ContainersAfterLeaving(item) : ContainersAround);

   ///<summary>Takes only the marker of the list item away that the block starts: it becomes a paragraph where its list is, such as in an item of another list.</summary>
   internal SourceChange ChangeToAParagraph() => MoveInto(ContainersAround);

   //bug: When no way keeps all blocks, one that doesn't is taken: outdenting "- [ ] 1. a" makes a numbered item of the text of the task, which should be escaped, and outdenting b in "- a\n\n  \n\n  b" loses the empty paragraph.
   //   The commands that toggle lists and tasks don't, as BlockChange escapes the text first, or leaves the block as it is. Outdenting could go by that too.
   SourceChange MoveInto(BlockContainers containers)
   {
      var move = new BlockMove(Rendered, Block, containers);
      var change = move.Ways().SelectMany(it => WaysToFinish(it, containers)).FirstOrDefault(KeepsAllBlocks) ?? move.Ways().FirstOrDefault(KeepsAllBlocksButForEmptyLines) ?? move.Change();
      return change.WithTheCaretAt(Rendered.NumbersOf(_caret.Position));
   }

   ///<summary>The ways to go on after <paramref name="move"/>, the best first: with the rest of the list item that the block starts, if any.</summary>
   IEnumerable<SourceChange> WaysToFinish(SourceChange move, BlockContainers containers)
   {
      var ways = RestOfAListItem.After(Block, Rendered)?.WaysToGoInto(containers, move) ?? [move];
      return ways.SelectMany(it => new[] { it, WithABlankLineAfterTheText(it, move, containers) });
   }

   ///<summary>An empty list item that comes right under the text is shown only after a blank line.</summary>
   SourceChange WithABlankLineAfterTheText(SourceChange change, SourceChange move, BlockContainers containers) =>
      change.FollowedBy(SourceChange.Insert(change.After, move.Caret, new LineBreaksInside(Rendered, containers).BlankLine));

   bool KeepsAllBlocks(SourceChange change) => change.After.Blocks.Select(it => it.Text.Value).SequenceEqual(Rendered.Blocks.Select(it => it.Text.Value));
   bool KeepsAllBlocksButForEmptyLines(SourceChange change) => change.After.Blocks.Select(it => it.Text.Value.TrimEnd('\n')).SequenceEqual(Rendered.Blocks.Select(it => it.Text.Value.TrimEnd('\n')));

   ///<summary>The first block takes the item out of its list. Any other leaves the item behind, and becomes the next item of the list.</summary>
   BlockContainers ContainersAfterLeaving(ListItem item) => Rendered.IsTheFirstBlockInside(item, Block) ? ContainersAfterLeavingTheList : ContainersAround.Inside(item.NewItemAfter());

   ///<summary>Out of a list inside an item of another list, the item becomes one of the other list.</summary>
   BlockContainers ContainersAfterLeavingTheList => ContainersAround.Innermost is ListItem itemAroundTheList ? ContainersAround.WithoutTheInnermost.Inside(itemAroundTheList.NewItemAfter()) : ContainersAround;
}
