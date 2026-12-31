using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Tables;

///<summary>Gives a table other rows and columns: inserts new ones, and deletes and moves those that it has.</summary>
///<remarks>
/// The first row of a table in markdown is always its header. So a row that comes first becomes that, and the header an ordinary row when another comes before it.<br/>
/// What is written of the cells is retained, unless their text would then look otherwise, such as where a backtick in one cell makes code with one in the cell that is now next to it. All of the table is written anew then.
///</remarks>
class TableRearrangement
{
   readonly RenderedMarkdown _rendered;
   readonly Table _table;
   readonly TableArrangement _arrangement;

   internal TableRearrangement(RenderedMarkdown rendered, Table table, TableArrangement arrangement)
   {
      _rendered = rendered;
      _table = table;
      _arrangement = arrangement;
   }

   ///<summary>The caret is at the end of the text of a cell of the table as it is afterwards.</summary>
   internal SourceChange CreateChangeWithCaretIn(int row, int column)
   {
      var change = CreateChange();
      return change.WithTheCaretAt(RenderedPosition.AtTheEndOf(GetTableAfter(change).GetNearestCell(row, column)).Offset);
   }

   ///<summary>The caret is in the text that it's in now.</summary>
   ///<param name="caret">Where it is. It isn't in a row or a column that is deleted.</param>
   internal SourceChange CreateChangeRetainingCaret(Caret caret)
   {
      var change = CreateChange();
      if(caret.Block is not TableCell cell || cell.Table != _table) return change.WithTheCaretAt(change.Move(caret.Offset));

      var cellAfterwards = GetTableAfter(change).GetNearestCell(_arrangement.Rows.IndexOf(cell.Row), _arrangement.Columns.IndexOf(cell.Column));
      return change.WithTheCaretAt(new RenderedPosition(cellAfterwards, caret.Index).Offset);
   }

   Table GetTableAfter(SourceChange change) => ((TableCell)change.After.Blocks[_rendered.NumberOf(_table.FirstCell)]).Table;

   SourceChange CreateChange()
   {
      var rearranged = new RearrangedTable(_rendered, _table, _arrangement);
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, _table.FirstCell, _table.LastCell, rearranged.Looks);
      return WaysToWrite(rearranged).FirstOrDefault(it => expectedLooks.AreThoseOf(it.After)) ?? ReplaceTable(rearranged.MarkdownWrittenAnew);
   }

   ///<summary>The one that changes least first.</summary>
   IEnumerable<SourceChange> WaysToWrite(RearrangedTable rearranged)
   {
      yield return ReplaceTable(rearranged.MarkdownRetainingCells);
      yield return ReplaceTable(rearranged.MarkdownWrittenAnew);

      if(_rendered.BlockOnTheLineBefore(_table.FirstCell) is not {} previous) yield break;

      // Right under text, "- |  |" is no list item with an empty header, but text too.
      yield return ReplaceTable(rearranged.MarkdownRetainingCells, previous);
      yield return ReplaceTable(rearranged.MarkdownWrittenAnew, previous);
   }

   SourceChange ReplaceTable(IReadOnlyList<MarkdownPart> markdown) => SourceChange.Replace(_rendered, _table.Source, markdown);

   ///<summary>Writes a blank line after <paramref name="previous"/>, the block on the line before the table, as well.</summary>
   SourceChange ReplaceTable(IReadOnlyList<MarkdownPart> markdown, RenderedBlock previous)
   {
      var blankLine = new LineBreaksInside(_rendered, _table.FirstCell.Containers.SharedWith(previous.Containers)).BlankLine;
      var upToTheTable = new SourceRange(previous.Source.End, _table.Source.Start);
      return SourceChange.Replace(_rendered, new SourceRange(upToTheTable.Start, _table.Source.End), [blankLine, upToTheTable, ..markdown]);
   }
}
