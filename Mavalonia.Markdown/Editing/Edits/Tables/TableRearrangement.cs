using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits.Tables;

///<summary>Gives a table other rows and columns: inserts new ones, and deletes and moves those that it has.</summary>
///<remarks>
/// The first row of a table in markdown is always its header. So a row that comes first becomes that, and the header an ordinary row when another comes before it.<br/>
/// What is written of the cells is retained, unless their text would then look otherwise, such as where a backtick in one cell makes code with one in the cell that is now next to it. All of the table is written anew then.
///</remarks>
class TableRearrangement
{
   const string EmptyCell = "  ";
   const string NewDelimiter = "---";

   readonly RenderedMarkdown _rendered;
   readonly Table _table;
   readonly TableArrangement _arrangement;
   readonly TableSource _source;

   internal TableRearrangement(RenderedMarkdown rendered, Table table, TableArrangement arrangement)
   {
      _rendered = rendered;
      _table = table;
      _arrangement = arrangement;
      _source = new TableSource(rendered.Source, table);
   }

   ///<summary>Puts the caret at the end of the text of a cell of the table as it is afterwards.</summary>
   internal SourceChange PuttingTheCaretIn(int row, int column)
   {
      var change = Change();
      return change.WithTheCaretAt(RenderedPosition.AtTheEndOf(TableAfter(change).NearestCellTo(row, column)).Offset);
   }

   ///<summary>Leaves the caret in the text that it's in.</summary>
   ///<param name="caret">Where it is. It isn't in a row or a column that is deleted.</param>
   internal SourceChange LeavingTheCaretInItsText(Caret caret)
   {
      var change = Change();
      if(caret.Block is not TableCell cell || cell.Table != _table) return change.WithTheCaretAt(change.Move(caret.Offset));

      var cellAfterwards = TableAfter(change).NearestCellTo(_arrangement.Rows.IndexOf(cell.Row), _arrangement.Columns.IndexOf(cell.Column));
      return change.WithTheCaretAt(new RenderedPosition(cellAfterwards, caret.Index).Offset);
   }

   Table TableAfter(SourceChange change) => ((TableCell)change.After.Blocks[_rendered.NumberOf(_table.FirstCell)]).Table;

   SourceChange Change()
   {
      var retaining = ReplaceTheTableWith([RowRetaining(0), DelimiterRow, ..Enumerable.Range(1, _arrangement.Rows.Count - 1).Select(RowRetaining)]);
      return ExpectedLooks.OfReplacing(_rendered, _table.FirstCell, _table.LastCell, [..LooksOfTheCells]).AreThoseOf(retaining.After) ? retaining : ReplaceTheTableWith(LinesWrittenAnew);
   }

   SourceChange ReplaceTheTableWith(IReadOnlyList<IReadOnlyList<MarkdownPart>> lines)
   {
      var newLine = new LineBreaksInside(_rendered, _table.FirstCell.Containers).NewLine;
      return SourceChange.Replace(_rendered, _table.Source, [..lines.SelectMany((line, number) => number == 0 ? line : line.Prepend(newLine))]);
   }

   IReadOnlyList<MarkdownPart> RowRetaining(int index) => IsRetainedAsWritten(index) ? [_source.GetRow(_arrangement.Rows[index]!.Value)] : LineOf(_arrangement.Columns.Select(it => CellRetaining(index, it)));

   ///<summary>Whether nothing changes in the row at <paramref name="index"/>. A header has to have all of the cells, which other rows may have too few of.</summary>
   bool IsRetainedAsWritten(int index) => _arrangement.Rows[index] is {} row && _arrangement.HasTheColumnsOf(_table) && (index > 0 || _table.CellsOfRow(row).Count() == _table.ColumnCount);

   MarkdownPart CellRetaining(int index, int? column) => _arrangement.Rows[index] is {} row && column is {} number && _source.FindCell(row, number) is {} cell ? cell : EmptyCell;

   IReadOnlyList<MarkdownPart> DelimiterRow => LineOf(_arrangement.Columns.Select(it => it is {} number && _source.FindDelimiter(number) is {} delimiter ? delimiter : (MarkdownPart)NewDelimiter));

   static IReadOnlyList<MarkdownPart> LineOf(IEnumerable<MarkdownPart> cells) => ["|", ..cells.SelectMany(it => new[] { it, "|" })];

   IReadOnlyList<IReadOnlyList<MarkdownPart>> LinesWrittenAnew
   {
      get
      {
         IReadOnlyList<IReadOnlyList<FormattedText>> rows = [.._arrangement.Rows.Select(row => (IReadOnlyList<FormattedText>)[.._arrangement.Columns.Select(column => TextOf(FindCell(row, column)))])];
         var lines = new MarkdownOfATable(rows, _rendered.Dialect.OfAPart).Lines;
         return [[lines[0]], DelimiterRow, ..lines.Skip(2).Select(it => (IReadOnlyList<MarkdownPart>)[it])];
      }
   }

   IEnumerable<BlockLooks> LooksOfTheCells =>
      from row in Enumerable.Range(0, _arrangement.Rows.Count)
      from column in Enumerable.Range(0, _arrangement.Columns.Count)
      let cell = FindCell(_arrangement.Rows[row], _arrangement.Columns[column])
      where cell is not null || !IsRetainedAsWritten(row)
      select BlockLooks.Of(new TableCell(_table.FirstCell.Containers, RenderedText.EmptyAt(0), _table, row, column, isInTheHeader: row == 0), TextOf(cell));

   ///<summary>The cell of the table as it is now. Null for one of a new row or column, and where the row has too few.</summary>
   TableCell? FindCell(int? row, int? column) => _table.Cells.FirstOrDefault(it => it.Row == row && it.Column == column);

   FormattedText TextOf(TableCell? cell) => cell is null ? FormattedText.Empty : FormattedText.Of(_rendered, cell);
}
