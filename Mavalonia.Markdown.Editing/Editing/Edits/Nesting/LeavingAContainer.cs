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
      var dependents = new BlocksThatDependOnAListItem(Rendered, Block);
      var change = BestWayToFinish() ?? move.Ways().FirstOrDefault(KeepsAllBlocksButForEmptyLines) ?? move.Change();
      return change.WithTheCaretAt(Rendered.NumbersOf(_caret.Position));

      // The first that also keeps what is after the block in its containers, or else the first that keeps all blocks.
      SourceChange? BestWayToFinish()
      {
         SourceChange? firstThatKeepsAllBlocks = null;
         foreach(var way in move.Ways().DistinctBy(it => it.Replacement).SelectMany(WaysToFinish).Where(KeepsAllBlocks))
         {
            if(KeepsWhatIsAfterTheBlockInItsContainers(way, containers)) return way;
            firstThatKeepsAllBlocks ??= way;
         }

         return firstThatKeepsAllBlocks;
      }

      IEnumerable<SourceChange> WaysToFinish(SourceChange way) => dependents.WaysToGoAlongWith(way, containers, it => WithABlankLineAfterTheText(it, way, containers));
   }

   ///<summary>An empty list item that comes right under the text is shown only after a blank line.</summary>
   SourceChange WithABlankLineAfterTheText(SourceChange change, SourceChange move, BlockContainers containers) =>
      change.FollowedBy(SourceChange.Insert(change.After, move.Caret, new LineBreaksInside(Rendered, containers).BlankLine));

   bool KeepsAllBlocks(SourceChange change) => change.After.Blocks.Select(it => it.Text.Value).SequenceEqual(Rendered.Blocks.Select(it => it.Text.Value));
   bool KeepsAllBlocksButForEmptyLines(SourceChange change) => change.After.Blocks.Select(it => it.Text.Value.TrimEnd('\n')).SequenceEqual(Rendered.Blocks.Select(it => it.Text.Value.TrimEnd('\n')));

   ///<summary>Whether each block after <see cref="Block"/>, which goes into <paramref name="containers"/>, is in what it's to be in after <paramref name="change"/>, which keeps all blocks.</summary>
   bool KeepsWhatIsAfterTheBlockInItsContainers(SourceChange change, BlockContainers containers) =>
      Rendered.Blocks.Zip(change.After.Blocks).Skip(Rendered.NumberOf(Block) + 1).All(it => ContainersAfterwardsOf(it.First, containers).LookLike(it.Second.Containers));

   ///<summary>What is in the list item that the block starts goes along with the block. So does what is after the block in the item that it leaves, when it becomes the next item after that.</summary>
   BlockContainers ContainersAfterwardsOf(RenderedBlock other, BlockContainers containers)
   {
      if(Rendered.StartsAListItem(Block) && other.IsInside(Block.Containers.Innermost!)) return containers.Inside(other.Containers.WithoutTheOutermost(Block.Containers.Count));

      return IsInTheItemThatTheBlockLeaves() ? containers.Inside(other.Containers.WithoutTheOutermost(containers.Count)) : other.Containers;

      bool IsInTheItemThatTheBlockLeaves() => Block.Containers.OutermostFirst.ElementAtOrDefault(containers.Count - 1) is {} item && item != containers.Innermost && other.IsInside(item);
   }

   ///<summary>The first block takes the item out of its list. Any other leaves the item behind, and becomes the next item of the list.</summary>
   BlockContainers ContainersAfterLeaving(ListItem item) => Rendered.IsTheFirstBlockInside(item, Block) ? ContainersAfterLeavingTheList : ContainersAround.Inside(item.NewItemAfter());

   ///<summary>Out of a list inside an item of another list, the item becomes one of the other list.</summary>
   BlockContainers ContainersAfterLeavingTheList => ContainersAround.Innermost is ListItem itemAroundTheList ? ContainersAround.WithoutTheInnermost.Inside(itemAroundTheList.NewItemAfter()) : ContainersAround;
}
