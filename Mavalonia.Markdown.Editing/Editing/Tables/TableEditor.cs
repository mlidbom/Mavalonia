using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits;
using Mavalonia.Markdown.Editing.Edits.Deletion;
using Mavalonia.Markdown.Editing.Edits.Tables;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Tables;

///<summary>Edits the rows and columns of the tables in the document of a <see cref="RenderedEditor"/>. Each edit is one step to undo.</summary>
///<remarks>
/// A <see cref="Table"/> that is passed to it is one of those that are rendered now: another is rejected with an <see cref="ArgumentException"/>.<br/>
/// Rows and columns are numbered from 0, and row 0 is the header.
///</remarks>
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

   RenderedMarkdown Rendered => _editor.Rendered;

   ///<summary>Null when what is selected isn't all in one table, or the caret isn't in one.</summary>
   public SelectedCells? SelectedCells => SelectedCells.FindIn(_editor.Selected);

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
      _make(Rearrange(table, TableArrangement.From(table).InsertRows(index, count), it => it.CreateChangeWithCaretIn(index, caretColumn)));

   ///<summary>Inserts empty columns, the first of them as column number <paramref name="index"/>, and puts the caret in that, in <paramref name="caretRow"/>.</summary>
   public void InsertColumns(Table table, int index, int count = 1, int caretRow = 0) =>
      _make(Rearrange(table, TableArrangement.From(table).InsertColumns(index, count), it => it.CreateChangeWithCaretIn(caretRow, index)));

   ///<summary>Deletes the rows of the <see cref="SelectedCells"/>, of which there must be some, and with all of its rows the table.</summary>
   public void DeleteSelectedRows()
   {
      var cells = SelectedCells!;
      DeleteAllBut(TableArrangement.From(cells.Table).DeleteRows(cells.FirstRow, cells.RowCount), cells);
   }

   ///<summary>Deletes the columns of the <see cref="SelectedCells"/>, of which there must be some, and with all of its columns the table.</summary>
   public void DeleteSelectedColumns()
   {
      var cells = SelectedCells!;
      DeleteAllBut(TableArrangement.From(cells.Table).DeleteColumns(cells.FirstColumn, cells.ColumnCount), cells);
   }

   ///<summary>Leaves <paramref name="remaining"/> of the table that <paramref name="deleted"/> are in, and puts the caret in the cell that comes in their place, or else in the last before them.</summary>
   void DeleteAllBut(TableArrangement remaining, SelectedCells deleted)
   {
      if(remaining.IsEmpty) Delete(deleted.Table);
      else _make(Rearrange(deleted.Table, remaining, it => it.CreateChangeWithCaretIn(Math.Min(deleted.FirstRow, remaining.Rows.Count - 1), Math.Min(deleted.FirstColumn, remaining.Columns.Count - 1))));
   }

   ///<summary>Deletes all of <paramref name="table"/>. The caret goes to what was after it, or else to the end of what was before.</summary>
   public void Delete(Table table)
   {
      AssertIsRendered(table);
      var number = Rendered.NumberOf(table.FirstCell);
      var removal = PartOfADocument.WorkOut(RenderedRange.OfAll(Rendered, table.FirstCell, table.LastCell), it => new RemovingBlocks(it).Change());
      _make(removal.WithTheCaretAt(PositionByNumbers.AtTheStartOf(number)));
   }

   ///<summary>Has row number <paramref name="from"/> be number <paramref name="to"/> instead. The caret stays in the text that it's in.</summary>
   public void MoveRow(Table table, int from, int to) => Move(table, TableArrangement.From(table).MoveRow(from, to));

   ///<summary>Has column number <paramref name="from"/> be number <paramref name="to"/> instead. The caret stays in the text that it's in.</summary>
   public void MoveColumn(Table table, int from, int to) => Move(table, TableArrangement.From(table).MoveColumn(from, to));

   void Move(Table table, TableArrangement arrangement)
   {
      var caret = _editor.Caret;
      var cell = caret.Block as TableCell;
      if(cell?.Table == table) _make(Rearrange(table, arrangement, it => it.CreateChangeRetainingCaretIn(cell, caret.Index)));
      else
      {
         var change = Rearrange(table, arrangement, it => it.CreateChange());
         _make(change.WithTheCaretAt(change.Move(caret.Offset)));
      }
   }

   SourceChange Rearrange(Table table, TableArrangement arrangement, Func<TableRearrangement, SourceChange> createChange)
   {
      AssertIsRendered(table);
      var number = Rendered.NumberOf(table.FirstCell);
      return PartOfADocument.WorkOut(Rendered, table.FirstCell, table.LastCell, part => createChange(new TableRearrangement(part.Rendered, ((TableCell)part.BlockWithNumber(number)).Table, arrangement)));
   }

   ///<summary>What another table says of where it is in the markdown is of an earlier text.</summary>
   void AssertIsRendered(Table table)
   {
      if(!Rendered.Blocks.Contains(table.FirstCell)) throw new ArgumentException("It isn't one of the tables that are rendered now.", nameof(table));
   }
}
