using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

///<summary>The text of each cell of a table, with its formats, as a specification expects it to be after an edit.</summary>
class TableTexts
{
   const string TextOfANewCell = "";

   readonly List<List<string>> _rows;

   internal TableTexts(Table table) => _rows = [..Enumerable.Range(0, table.RowCount).Select(row => Enumerable.Range(0, table.ColumnCount).Select(column => Describe(FindCell(table, row, column))).ToList())];

   internal string Description => string.Join("\n", _rows.Select(it => string.Join(" | ", it)));

   internal void InsertRow(int index) => _rows.Insert(index, [.._rows[0].Select(_ => TextOfANewCell)]);
   internal void InsertColumn(int index) => _rows.ForEach(it => it.Insert(index, TextOfANewCell));
   internal void DeleteRow(int index) => _rows.RemoveAt(index);
   internal void DeleteColumn(int index) => _rows.ForEach(it => it.RemoveAt(index));
   internal void MoveRow(int from, int to) => Move(_rows, from, to);
   internal void MoveColumn(int from, int to) => _rows.ForEach(it => Move(it, from, to));

   static void Move<T>(List<T> list, int from, int to)
   {
      var moved = list[from];
      list.RemoveAt(from);
      list.Insert(to, moved);
   }

   ///<summary>Null where the row has too few cells.</summary>
   static TableCell? FindCell(Table table, int row, int column) => table.Cells.FirstOrDefault(it => it.Row == row && it.Column == column);

   static string Describe(TableCell? cell) =>
      cell is null ? "" : string.Concat(cell.Text.StretchesOfTheSameFormatting.Select(it => $"{cell.Text.Value.Substring(it.Start, it.Length)}{{{it.Formatting.Formats} {it.Formatting.Link?.Target}}}"));
}
