using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Nesting;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Deletion;

///<summary>Puts the text of a block after that of the block before it, and the caret between the two. Where the block starts a list item, that item is gone.</summary>
///<remarks>What else was in the item, such as a list, goes into the item before it of the same list, or, when it was the first, into what its list is in.</remarks>
class JoiningABlockWithTheOneBefore
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _before;
   readonly RenderedBlock _block;

   internal JoiningABlockWithTheOneBefore(RenderedMarkdown rendered, RenderedBlock before, RenderedBlock block)
   {
      _rendered = rendered;
      _before = before;
      _block = block;
   }

   RenderedPosition EndOfTheOneBefore => RenderedPosition.AtTheEndOf(_before);

   //bug: When no way shows all of it right, the join is made alone, which can make text of a list: Backspace before b in "   - a\n- b\n\t- c" leaves "   - ab\n\t- c", where "- c" is a line of the text.
   //   The list would have to go further in, as it does when it's indented with spaces. IndentedLines only tries it further out.
   internal SourceChange Change()
   {
      var join = Join();
      return (WaysToFinish(join).FirstOrDefault(IsShownRight) ?? join).WithTheCaretAt(_rendered.NumbersOf(EndOfTheOneBefore));
   }

   SourceChange Join() =>
      _block.Text.IsEmpty
         ? SourceChange.Remove(_rendered, new SourceRange(_before.Source.End, _block.Source.End))
         : new DeletingText(new RenderedRange(_rendered, EndOfTheOneBefore, RenderedPosition.AtTheStartOf(_block))).Change();

   IEnumerable<SourceChange> WaysToFinish(SourceChange join) =>
      new BlocksThatDependOnAListItem(_rendered, _block).WaysToGoAlongWith(join, ContainersOfTheRest, it => WithABlankLineAfterTheText(it, join));

   ///<summary>An empty list item that comes right under the text is shown only after a blank line.</summary>
   SourceChange WithABlankLineAfterTheText(SourceChange change, SourceChange join) =>
      change.FollowedBy(SourceChange.Insert(change.After, join.Move(_block.Source.End), new LineBreaksInside(_rendered, _before.Containers).BlankLine));

   BlockContainers ContainersOfTheRest => field ??= FindContainersOfTheRest();

   BlockContainers FindContainersOfTheRest()
   {
      var containersOfTheList = _block.Containers.WithoutTheInnermost;
      return _rendered.ItemBeforeTheOneStartedBy(_block) is {} itemBefore ? containersOfTheList.Inside(itemBefore) : containersOfTheList;
   }

   ///<summary>Whether the two are one block, and all else is shown as before, but for the rest of the item, which is in what it goes into.</summary>
   bool IsShownRight(SourceChange change) =>
      change.After.Blocks.Count == _rendered.Blocks.Count - 1
   && change.After.Text == _rendered.Text
   && BlocksAfterTheTwo(_rendered).Zip(BlocksAfterTheTwo(change.After, countOfTheTwo: 1)).All(it => ContainersAfterwardsOf(it.First).LookLike(it.Second.Containers));

   IEnumerable<RenderedBlock> BlocksAfterTheTwo(RenderedMarkdown rendered, int countOfTheTwo = 2) => rendered.Blocks.Skip(_rendered.NumberOf(_before) + countOfTheTwo);

   BlockContainers ContainersAfterwardsOf(RenderedBlock block) =>
      _rendered.StartsAListItem(_block) && block.IsInside(_block.Containers.Innermost!) ? ContainersOfTheRest.Inside(block.Containers.WithoutTheOutermost(_block.Containers.Count)) : block.Containers;
}
