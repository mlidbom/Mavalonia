using Mavalonia.Markdown.Editing.Edits.Nesting;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits;

partial class PartOfADocument
{
   ///<summary>Where a document can be cut in two, so that neither part is read otherwise by itself: between blocks that share nothing but quotes, and with nothing between them that one of the two needs.</summary>
   class Borders
   {
      readonly RenderedMarkdown _document;
      readonly int _columnOfWhatIsEdited;

      ///<param name="document">The document.</param>
      ///<param name="edited">The first of the blocks that are edited.</param>
      internal Borders(RenderedMarkdown document, RenderedBlock edited)
      {
         _document = document;
         _columnOfWhatIsEdited = ColumnOf(edited);
      }

      string Source => _document.Source;
      IReadOnlyList<RenderedBlock> Blocks => _document.Blocks;

      internal int StartOfTheLineOf(int number) => Source.StartOfLineAt(Blocks[number].Source.Start);
      internal int EndOfTheLineOf(int number) => Source.EndOfLineAt(Math.Max(Blocks[number].Source.End, Blocks[number].Text.Source.End));

      ///<summary>The number of the block after the border that is <paramref name="countOfOthers"/> borders before the nearest one before block number <paramref name="number"/>. That of the first block, when there aren't as many.</summary>
      internal int Before(int number, int countOfOthers)
      {
         while(!IsBefore(number)) number--;
         return number == 0 || countOfOthers == 0 ? number : Before(number - 1, countOfOthers - 1);
      }

      ///<summary>As <see cref="Before"/>, but after block number <paramref name="number"/>.</summary>
      internal int After(int number, int countOfOthers)
      {
         number++;
         while(!IsBefore(number)) number++;
         return number == Blocks.Count || countOfOthers == 0 ? number : After(number, countOfOthers - 1);
      }

      bool IsBefore(int number) => number == 0 || number == Blocks.Count || IsBetween(Blocks[number - 1], Blocks[number]);

      bool IsBetween(RenderedBlock before, RenderedBlock after) =>
         !AreInOneTable(before, after)
      && !HasAnEmptyLineAtItsEnd(before)
      && after is not Paragraph { Text.IsEmpty: true }
      && before.Containers.SharedWith(after.Containers).OutermostFirst.All(it => it is Quote and not Alert)
      && !_document.IsFollowedByABlockOnTheSameLine(before)
      && ColumnOf(after) <= _columnOfWhatIsEdited // One further in may be in what it's in only for what is edited.
      && IsNumberedAsItsWritten(after);

      static bool AreInOneTable(RenderedBlock before, RenderedBlock after) => before is TableCell { Table: var table } && after is TableCell cell && cell.Table == table;

      ///<summary>How many blank lines are after it decides whether it does.</summary>
      static bool HasAnEmptyLineAtItsEnd(RenderedBlock block) => block is Paragraph && (block.Text.IsEmpty || block.Text.Value is [.., '\n']);

      int ColumnOf(RenderedBlock block) => IndentedLine.Of(block, _document, block.Containers).Column;

      ///<summary>The number of an item is that of the first item of its list, counted on from there, whatever is written before it.</summary>
      static bool IsNumberedAsItsWritten(RenderedBlock block) => block.Containers.OutermostFirst.OfType<ListItem>().All(it => it.ShownNumber is not {} number || number == it.PrefixOfItsFirstLine.TrimEnd());
   }
}
