using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Deletion;
using Mavalonia.Markdown.Editing.Edits.Tables;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Tables;

///<summary>Edits the rows and columns of the tables in the document of a <see cref="RenderedEditor"/>. Each edit is one step to undo.</summary>
///<remarks>A <see cref="Table"/> that is passed to it is one of those that are rendered now. Rows and columns are numbered from 0, and row 0 is the header.</remarks>
public sealed class TableEditor
{
   readonly RenderedEditor _editor;
   readonly Action<SourceChange> _make;

   ///<param name="editor">The editor.</param>
   ///<param name="make">Makes a change to its document, as one step to undo.</param>
   internal TableEditor(RenderedEditor editor, Action<SourceChange> make)
   {
      _editor = editor;
      _make = make;
   }

   ///<summary>Null when what is selected isn't all in one table, or the caret isn't in one.</summary>
   public SelectedCells? SelectedCells => SelectedCells.In(_editor.Selected);

   ///<summary>Inserts as many rows or columns as are selected on <paramref name="side"/> of the <see cref="SelectedCells"/>, of which there must be some. The caret goes in the first new cell beside them.</summary>
   public void InsertBeside(CellSide side)
   {
      var cells = SelectedCells!;
      switch(side)
      {
         case CellSide.Above: InsertRows(cells.Table, cells.FirstRow, cells.RowCount, cells.FirstColumn); break;
         case CellSide.Below: InsertRows(cells.Table, cells.FirstRow + cells.RowCount, cells.RowCount, cells.FirstColumn); break;
         case CellSide.Left: InsertColumns(cells.Table, cells.FirstColumn, cells.ColumnCount, cells.FirstRow); break;
         case CellSide.Right: InsertColumns(cells.Table, cells.FirstColumn + cells.ColumnCount, cells.ColumnCount, cells.FirstRow); break;
         default: throw new ArgumentOutOfRangeException(nameof(side), side, null);
      }
   }

   ///<summary>Inserts empty rows, the first of them as row number <paramref name="index"/>, and puts the caret in that, in <paramref name="caretColumn"/>.</summary>
   public void InsertRows(Table table, int index, int count = 1, int caretColumn = 0) =>
      _make(Rearrange(table, it => it.InsertRows(index, count)).PuttingTheCaretIn(index, caretColumn));

   ///<summary>Inserts empty columns, the first of them as column number <paramref name="index"/>, and puts the caret in that, in <paramref name="caretRow"/>.</summary>
   public void InsertColumns(Table table, int index, int count = 1, int caretRow = 0) =>
      _make(Rearrange(table, it => it.InsertColumns(index, count)).PuttingTheCaretIn(caretRow, index));

   ///<summary>Deletes the rows of the <see cref="SelectedCells"/>, of which there must be some, and with all of its rows the table.</summary>
   public void DeleteSelectedRows()
   {
      var cells = SelectedCells!;
      Delete(cells, it => it.DeleteRows(cells.FirstRow, cells.RowCount));
   }

   ///<summary>Deletes the columns of the <see cref="SelectedCells"/>, of which there must be some, and with all of its columns the table.</summary>
   public void DeleteSelectedColumns()
   {
      var cells = SelectedCells!;
      Delete(cells, it => it.DeleteColumns(cells.FirstColumn, cells.ColumnCount));
   }

   void Delete(SelectedCells cells, Func<TableArrangement, TableArrangement> delete)
   {
      var left = delete(TableArrangement.Of(cells.Table));
      if(left.IsEmpty) Delete(cells.Table);
      else _make(Rearrange(cells.Table, delete).PuttingTheCaretIn(Math.Min(cells.FirstRow, left.Rows.Count - 1), Math.Min(cells.FirstColumn, left.Columns.Count - 1)));
   }

   ///<summary>Deletes all of <paramref name="table"/>. The caret goes to what was after it, or else to the end of what was before.</summary>
   public void Delete(Table table)
   {
      var number = Rendered.NumberOf(table.FirstCell);
      _make(new RemovingBlocks(RenderedRange.OfAll(Rendered, table.FirstCell, table.LastCell)).Change().WithTheCaretAt(PositionByNumbers.AtTheStartOf(number)));
   }

   ///<summary>Has row number <paramref name="from"/> be number <paramref name="to"/> instead. The caret stays in the text that it's in.</summary>
   public void MoveRow(Table table, int from, int to) => Move(table, it => it.MoveRow(from, to));

   ///<summary>Has column number <paramref name="from"/> be number <paramref name="to"/> instead. The caret stays in the text that it's in.</summary>
   public void MoveColumn(Table table, int from, int to) => Move(table, it => it.MoveColumn(from, to));

   void Move(Table table, Func<TableArrangement, TableArrangement> move) => _make(Rearrange(table, move).LeavingTheCaretInItsText(_editor.Caret));

   TableRearrangement Rearrange(Table table, Func<TableArrangement, TableArrangement> rearrange) => new(Rendered, table, rearrange(TableArrangement.Of(table)));

   RenderedMarkdown Rendered => _editor.Rendered;
}
