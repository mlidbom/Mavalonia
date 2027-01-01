using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>All that has to go along when the block that a list item starts with is taken out of it: the <see cref="RestOfAListItem"/>, and the <see cref="ListsAfterAListItem"/>.</summary>
class BlocksThatDependOnAListItem
{
   readonly RestOfAListItem? _rest;
   readonly ListsAfterAListItem? _listsAfterIt;

   ///<param name="rendered">What the item is in.</param>
   ///<param name="block">The block that the item starts with. It may also start none: nothing goes along then.</param>
   internal BlocksThatDependOnAListItem(RenderedMarkdown rendered, RenderedBlock block)
   {
      _rest = RestOfAListItem.After(block, rendered);
      _listsAfterIt = ListsAfterAListItem.After(block, rendered);
   }

   ///<summary>The ways to make <paramref name="change"/> with these blocks going along, the best first.</summary>
   ///<param name="change">What takes the block out of the item.</param>
   ///<param name="containersOfTheRest">What the rest of the item goes into.</param>
   ///<param name="withABlankLineAfterTheText">Writes a blank line after the text of the block. An empty list item that comes right under the text is shown only after one.</param>
   internal IEnumerable<SourceChange> WaysToGoAlongWith(SourceChange change, BlockContainers containersOfTheRest, Func<SourceChange, SourceChange> withABlankLineAfterTheText)
   {
      return _listsAfterIt is null ? WithTheListsAfterItAsTheyAre() : WithTheListsAfterItAsTheyAre().Concat(WithTheListsAfterItAsTheyAre().SelectMany(_listsAfterIt.WaysToGoFurtherOut));

      IEnumerable<SourceChange> WithTheListsAfterItAsTheyAre() =>
         (_rest?.WaysToGoInto(containersOfTheRest, change) ?? [change]).SelectMany(it => new[] { it, withABlankLineAfterTheText(it) });
   }
}
