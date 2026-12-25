using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Takes the block that the caret is in out of the innermost container it is inside.</summary>
class LeavingAContainer
{
   readonly Caret _caret;

   internal LeavingAContainer(Caret caret) => _caret = caret;

   RenderedMarkdown Rendered => _caret.Rendered;
   RenderedBlock Block => _caret.Block;
   BlockContainers ContainersAround => Block.Containers.WithoutTheInnermost;
   BlockContainers ContainersAfterwards => field ??= Block.Containers.Innermost is ListItem item ? ContainersAfterLeaving(item) : ContainersAround;

   internal SourceChange Change()
   {
      var move = new BlockMove(Rendered, Block, ContainersAfterwards).Change();
      return (WithTheRestOfTheItem(move) ?? move).WithTheCaretAt(Rendered.NumbersOf(_caret.Position));
   }

   ///<summary><paramref name="move"/>, with the other blocks of the list item that the block starts, such as a list inside it, moved out as far. Left where they are, they would be further in than what they're in, and four spaces make code of them.<br/>
   /// Null when there are none, or when they would be shown as something else.</summary>
   SourceChange? WithTheRestOfTheItem(SourceChange move)
   {
      if(Block.Containers.Innermost is not ListItem item || !Rendered.IsTheFirstBlockInside(item, Block)) return null;
      if(Rendered.Blocks.Last(it => it.IsInside(item)) is var last && last == Block) return null;

      var rest = new SourceRange(Rendered.Source.StartOfLineAt(Rendered.BlockAfter(Block)!.Source.Start), last.Source.End);
      var restAfterwards = new LinesInOtherContainers(Rendered.Source, before: Block.Containers, ContainersAfterwards).In(rest);
      var both = move.FollowedBy(SourceChange.Replace(move.After, new SourceRange(move.Move(rest.Start), move.Move(rest.End)), restAfterwards));

      return both.After.Blocks.Count == Rendered.Blocks.Count && both.After.Text == Rendered.Text ? both : null;
   }

   ///<summary>The first block takes the item out of its list. Any other leaves the item behind, and becomes the next item of the list.</summary>
   BlockContainers ContainersAfterLeaving(ListItem item) => Rendered.IsTheFirstBlockInside(item, Block) ? ContainersAfterLeavingTheList : ContainersAround.Inside(item.NewItemAfter());

   ///<summary>Out of a list inside an item of another list, the item becomes one of the other list.</summary>
   BlockContainers ContainersAfterLeavingTheList => ContainersAround.Innermost is ListItem itemAroundTheList ? ContainersAround.WithoutTheInnermost.Inside(itemAroundTheList.NewItemAfter()) : ContainersAround;
}
