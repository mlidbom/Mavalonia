using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing;

///<summary>
/// The blank lines of a document that were written between text and an empty list item, for the item to be shown: right under text, markdown takes its marker for a part of the text, or for the underline of a heading.<br/>
/// Each goes away once the item has text, as nothing needs it then, and other viewers may space a list out that has a blank line in it.
///</summary>
///<remarks>Blank lines that were there already, or that are written in the source, stay as they are.</remarks>
class BlankLinesBeforeEmptyItems
{
   readonly TextDocument _document;

   ///<summary>Each is at the start of its blank line, or, while that is gone, of the line that was after it: undo may bring it back.</summary>
   readonly List<TextAnchor> _anchors = [];

   internal BlankLinesBeforeEmptyItems(TextDocument document) => _document = document;

   ///<summary>Finds those that <paramref name="change"/>, which was just made to the document, wrote.</summary>
   internal void Find(SourceChange change)
   {
      _anchors.RemoveAll(it => it.IsDeleted);
      foreach(var (blankLine, _) in ItemsAfterABlankLineIn(change.After).Where(it => it.Item.Text.IsEmpty && change.Written.Touches(it.BlankLine.Start) && !IsKnown(it.BlankLine)).ToList())
      {
         var anchor = _document.CreateAnchor(blankLine.Start);
         anchor.MovementType = AnchorMovementType.BeforeInsertion;
         _anchors.Add(anchor);
      }
   }

   ///<summary><paramref name="change"/>, without the blank lines before the items that it gives text.</summary>
   ///<param name="before">What is rendered before the change.</param>
   ///<param name="change">The change that is to be made to the document.</param>
   internal SourceChange RemoveFromBeforeItemsWithText(RenderedMarkdown before, SourceChange change)
   {
      if(_anchors.Count == 0) return change;

      var beforeEmptyItems = ItemsAfterABlankLineIn(before).Where(it => it.Item.Text.IsEmpty && IsKnown(it.BlankLine) && it.BlankLine.End <= change.Replaced.Start).Select(it => it.BlankLine).ToHashSet();
      return ItemsAfterABlankLineIn(change.After).Where(it => !it.Item.Text.IsEmpty && beforeEmptyItems.Contains(it.BlankLine))
                                                 .Select(it => it.BlankLine)
                                                 .OrderByDescending(it => it.Start) // From the last, so that those before it stay where they are.
                                                 .Aggregate(change, RemoveUnlessItIsNeeded);
   }

   static SourceChange RemoveUnlessItIsNeeded(SourceChange change, SourceRange blankLine) => change.FollowedByRemoving(blankLine) is var without && without.After.LooksLike(change.After) ? without : change;

   bool IsKnown(SourceRange blankLine) => _anchors.Any(it => !it.IsDeleted && it.Offset == blankLine.Start);

   ///<summary>The first block of each list item that a single blank line separates from the text that its list is right after, and that line, with its line break.</summary>
   static IEnumerable<(SourceRange BlankLine, RenderedBlock Item)> ItemsAfterABlankLineIn(RenderedMarkdown rendered)
   {
      return rendered.Blocks.Zip(rendered.Blocks.Skip(1)).Where(it => it.First is Paragraph { Text.IsEmpty: false } text && StartsAListAfter(text, it.Second))
                     .Select(it => (BlankLine: LineAfter(it.First), Item: it.Second))
                     .Where(it => it.BlankLine.End == rendered.Source.StartOfLineAt(it.Item.Source.Start));

      static bool StartsAListAfter(Paragraph text, RenderedBlock block) =>
         block.Containers.Innermost is ListItem && block.Containers.Count == text.Containers.Count + 1 && block.Containers.SharedWith(text.Containers).Count == text.Containers.Count;

      SourceRange LineAfter(RenderedBlock block)
      {
         var start = rendered.Source.StartOfLineAfter(block.Source.End)!.Value;
         return new SourceRange(start, rendered.Source.StartOfLineAfter(start) ?? rendered.Source.Length);
      }
   }
}
