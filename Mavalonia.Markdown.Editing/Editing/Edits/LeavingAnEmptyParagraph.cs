using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Leaves an empty paragraph in place of a block that has no text, such as an empty heading, or of a visualization of code, such as a diagram.</summary>
class LeavingAnEmptyParagraph
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _block;

   ///<param name="rendered">What the block is in.</param>
   ///<param name="inPlaceOf">The block. Its text goes away with its markup.</param>
   internal LeavingAnEmptyParagraph(RenderedMarkdown rendered, RenderedBlock inPlaceOf)
   {
      _rendered = rendered;
      _block = inPlaceOf;
   }

   ///<summary>Removes <paramref name="markup"/>, which makes the block what it is, and has its text in it, if it has any. Without a blank line between them, what is left would be a line of the paragraph beside it, or not be shown, so one is written where it's needed.</summary>
   internal SourceChange ByRemoving(SourceRange markup)
   {
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, _block, _block, BlockLooks.OfAParagraph(_block.Containers, FormattedText.Empty));
      var removals = new BlankLinesBeside(_rendered, _block, _block).WaysToReplace(markup, "");

      return removals.FirstOrDefault(it => expectedLooks.AreThoseOf(it.After)) ?? OnlyTheMarkup();

      // A list item that starts with a blank line ends at a second one, so no markdown shows an empty paragraph there with more of the item after a blank line.
      SourceChange OnlyTheMarkup()
      {
         var removal = SourceChange.Remove(_rendered, markup);
         return removal.WithTheCaretAt(removal.After.OffsetWhereTypingCanContinue(removal.Caret));
      }
   }
}