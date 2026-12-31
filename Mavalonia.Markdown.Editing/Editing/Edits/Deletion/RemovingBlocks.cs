using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Deletion;

///<summary>Removes whole blocks. What separates the last of them from the block after it then separates that from the block before the first.<br/>
/// Where that isn't enough for the block before to be shown, as when that is an empty paragraph, a blank line is written between them.<br/>
/// A list item that they are the first blocks of, but not the only ones, stays: its marker comes before the block after them.<br/>
/// But an item without text, before a list inside it, goes away with its marker, where that list is then one inside the item before.</summary>
class RemovingBlocks
{
   readonly RenderedRange _removed;

   internal RemovingBlocks(RenderedRange removed) => _removed = removed;

   internal SourceChange Change()
   {
      var expectedLooks = ExpectedLooks.OfReplacing(Rendered, First, Last);
      return Removals().FirstOrDefault(it => expectedLooks.AreThoseOf(it.After)) ?? SourceChange.Remove(Rendered, RemovedSource());
   }

   RenderedMarkdown Rendered => _removed.Rendered;
   RenderedBlock First => _removed.Start.Block;
   RenderedBlock Last => _removed.End.Block;

   IEnumerable<SourceChange> Removals()
   {
      var removals = new BlankLinesBeside(Rendered, First, Last).WaysToReplace(RemovedSource(), "");
      if(RemovalFromTheListItemThatTheyStart() is not {} removal) return removals;

      return First is Paragraph { Text.IsEmpty: true } ? removals.Append(removal) : removals.Prepend(removal);
   }

   ///<summary>Null when they don't start a list item that the block after them is in too.</summary>
   SourceChange? RemovalFromTheListItemThatTheyStart()
   {
      if(Rendered.BlockAfter(Last) is not {} next || !StartAListItemWith(next)) return null;

      var startOfTheirLine = Rendered.Source.StartOfLineAt(First.Source.Start);
      var startOfTheNextLine = Rendered.Source.StartOfLineAt(next.Source.Start);
      var widthOfThePrefixes = First.Containers.SharedWith(next.Containers).EndOfTheirPrefixes(Rendered.Source, startOfTheNextLine) - startOfTheNextLine; // The marker of a list item is as wide as the spaces before its other lines.

      return SourceChange.Remove(Rendered, new SourceRange(startOfTheirLine + widthOfThePrefixes, startOfTheNextLine + widthOfThePrefixes));
   }

   bool StartAListItemWith(RenderedBlock next) => First.Containers.SharedWith(next.Containers).OutermostFirst.OfType<ListItem>().Any(it => Rendered.IsTheFirstBlockInside(it, First));

   SourceRange RemovedSource()
   {
      if(Rendered.BlockBefore(First) is {} previous) return new SourceRange(previous.Source.End, Last.Source.End);
      if(Rendered.BlockAfter(Last) is {} next) return new SourceRange(0, Rendered.Source.StartOfLineAt(next.Source.Start));

      return new SourceRange(0, Rendered.Source.Length);
   }
}
