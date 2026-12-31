using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Makes a block the first block of an item of a list of a <see cref="ListKind"/>: in place of the item it starts, if any, or else inside the containers it is in.</summary>
///<remarks>
/// After an item of a list of the kind, it becomes the next item of that list.<br/>
/// Inside a list item, after the first block of the item, it is no item of its own, as no marker is written before it: it becomes the first item of a list inside that item.
///</remarks>
class MakingAListItem
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;
   readonly ListKind _kind;

   internal MakingAListItem(RenderedMarkdown rendered, RenderedBlock block, ListKind kind)
   {
      _rendered = rendered;
      _block = block;
      _kind = kind;
   }

   ///<summary>The ways to do it, the best first. An empty item is shown right under text only after a blank line, so one may have to separate them, unless what is before the block is in the item itself, as the definition of a link is.</summary>
   internal IEnumerable<SourceChange> Ways()
   {
      var change = Change();
      yield return change;
      if(_rendered.BlockBefore(_block) is {} previous && previous.Source.End <= change.Replaced.Start) yield return change.FollowedBy(SourceChange.Insert(change.After, previous.Source.End, BlankLineAfter(previous)));
   }

   string BlankLineAfter(RenderedBlock previous) => new LineBreaksInside(_rendered, _block.Containers.SharedWith(previous.Containers)).BlankLine;

   SourceChange Change() =>
      _rendered.StartsAListItem(_block)
         ? new ChangingTheMarkerOfAListItem(_rendered, _block, NewItem(_block.Containers.WithoutTheInnermost)).Change()
         : new BlockMove(_rendered, _block, _block.Containers.Inside(NewItem(_block.Containers))).Change();

   ///<summary>The next item of the list of the kind that the block before is in, inside <paramref name="containersOfTheList"/>. The first item of a new one, when there is no such list.</summary>
   ListItem NewItem(BlockContainers containersOfTheList) =>
      _rendered.BlockBefore(_block) is {} before
   && before.Containers.SharedWith(containersOfTheList).Count == containersOfTheList.Count
   && before.Containers.OutermostFirst.ElementAtOrDefault(containersOfTheList.Count) is ListItem { Kind: var kind } itemBefore
   && kind == _kind
         ? itemBefore.NewItemAfter()
         : ListItem.FirstOf(_kind);
}
