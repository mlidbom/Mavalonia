using Mavalonia.Markdown.Editing.Tables;

namespace Mavalonia.Markdown.Controls;

partial class MarkdownEditor
{
   ///<summary>The rows and columns of a table that are selected, or those that the caret is in, in either view. Null when what is selected isn't all in one table.</summary>
   public SelectedCells? SelectedCells => ReadInEitherView(it => it.Tables.SelectedCells);

   ///<summary>Inserts a row or a column on <paramref name="side"/> of the <see cref="SelectedCells"/>, or as many as are selected, and puts the caret in the first new cell beside them. Does nothing when there are none.</summary>
   ///<remarks>The first row of a table is always its header in markdown. So a row that is inserted above that becomes the header.</remarks>
   public void InsertBesideSelectedCells(CellSide side) => EditSelectedCells(it => it.InsertBeside(side));

   ///<summary>Deletes the rows of the <see cref="SelectedCells"/>, and with all of its rows the table. Does nothing when there are none.</summary>
   ///<remarks>The first row of a table is always its header in markdown. So the row after a header that is deleted becomes the header.</remarks>
   public void DeleteSelectedRows() => EditSelectedCells(it => it.DeleteSelectedRows());

   ///<summary>Deletes the columns of the <see cref="SelectedCells"/>, and with all of its columns the table. Does nothing when there are none.</summary>
   public void DeleteSelectedColumns() => EditSelectedCells(it => it.DeleteSelectedColumns());

   ///<summary>Deletes the table that the <see cref="SelectedCells"/> are in. Does nothing when there are none.</summary>
   public void DeleteTable() => EditSelectedCells(it => it.Delete(it.SelectedCells!.Table));

   void EditSelectedCells(Action<TableEditor> edit)
   {
      if(SelectedCells is not null) EditInViewShown(it => edit(it.Tables));
   }

   ///<summary>Puts an empty table in place of the selection, in a block of its own, and the caret in its first cell. Where there can't be one, such as in code or in another table, it goes after that.</summary>
   ///<param name="columnCount">How many columns it has: one at least.</param>
   ///<param name="rowCount">How many rows it has, with the header, which every table has: one at least.</param>
   public void InsertTable(int columnCount, int rowCount)
   {
      ArgumentOutOfRangeException.ThrowIfLessThan(columnCount, 1);
      ArgumentOutOfRangeException.ThrowIfLessThan(rowCount, 1);
      EditInViewShown(it => it.AddTable(columnCount, rowCount));
   }
}
