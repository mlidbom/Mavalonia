using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Writes a list item with another marker, such as a number in place of a bullet.</summary>
///<remarks>The item's other lines are indented as far as its text is after the new marker, so that what is in the item, such as a list inside it, stays in it.</remarks>
class ChangingTheMarkerOfAListItem
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _firstBlock;
   readonly ListItem _item;
   readonly ListItem _newItem;

   ///<param name="rendered">What the item is in.</param>
   ///<param name="firstBlock">The first block of the item.</param>
   ///<param name="newItem">The item as it's written afterwards.</param>
   internal ChangingTheMarkerOfAListItem(RenderedMarkdown rendered, RenderedBlock firstBlock, ListItem newItem)
   {
      _rendered = rendered;
      _firstBlock = firstBlock;
      _item = (ListItem)firstBlock.Containers.Innermost!;
      _newItem = newItem;
   }

   string Source => _rendered.Source;
   BlockContainers ContainersOfTheList => _firstBlock.Containers.WithoutTheInnermost;
   RenderedBlock LastBlock => _rendered.Blocks.Last(it => it.IsInside(_item));
   int StartOfTheMarker => ContainersOfTheList.EndOfTheirPrefixes(Source, Source.StartOfLineAt(_firstBlock.Source.Start));

   internal SourceChange Change() =>
      SourceChange.Replace(_rendered, new SourceRange(StartOfTheMarker, LastBlock.Source.End), [_newItem.PrefixOfItsFirstLine, RestOfTheFirstLine, ..OtherLines()]);

   SourceRange RestOfTheFirstLine => new(_firstBlock.Source.Start, Math.Min(LastBlock.Source.End, Source.EndOfLineAt(_firstBlock.Source.Start)));

   ///<summary>The lines after the one with the marker, with the line break before them. Empty when there are none.</summary>
   IReadOnlyList<MarkdownPart> OtherLines() =>
      Source.StartOfLineAfter(_firstBlock.Source.Start) is {} start && start < LastBlock.Source.End
         ? [Source.LineBreak, ..new LinesInOtherContainers(Source, before: _firstBlock.Containers, afterwards: ContainersOfTheList.Inside(_newItem)).In(new SourceRange(start, LastBlock.Source.End))]
         : [];
}
