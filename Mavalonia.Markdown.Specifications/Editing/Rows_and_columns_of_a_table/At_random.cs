using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

///<summary>Inserts, deletes and moves rows and columns of tables whose cells have markup that may mean something else beside other cells. The tables and the edits are the same each time the specification runs.</summary>
public class At_random
{
   static readonly string[] Cells = ["", "a", "**b**", "`c`", "`", "``", "*", "**", "[", "](x)", "[d](e)", "\\|", "`f\\|g`", "\\", "C:\\h\\", "<b>", "!", "&amp;", "~~", "- i", "# j", "---", "~~k~~ l", "[ ](x)", "https://m.n"];
   static readonly string[] Before = ["", "o\n\n", "> ", "- ", "1. p\n2. "];
   static readonly string[] After = ["", "\n\nq"];

   [XF] public void gives_the_table_the_cells_that_it_is_to_have_and_leaves_all_else() => Enumerable.Range(0, 3000).Select(WhatIsWrongAfterAnEdit).Where(it => it is not null).Must().BeEmpty();

   static string? WhatIsWrongAfterAnEdit(int seed)
   {
      var random = new Random(seed);
      using var editor = new RenderedEditor(new TextDocument(AnyDocument(random)), TextSelection.CaretAt(0));
      if(editor.Rendered.Blocks.OfType<TableCell>().FirstOrDefault()?.Table is not {} table) return null; // The markup in one cell goes on in another, so that it isn't one.

      var before = editor.Document.Text;
      var grid = GridOf(table);
      var around = TextAround(editor);
      switch(random.Next(6))
      {
         case 0: Insert(grid, Index(table.RowCount + 1), out var row, () => EmptyRow(table)); editor.Tables.InsertRows(table, row); break;
         case 1: ForEachRowInsert(grid, Index(table.ColumnCount + 1), out var column); editor.Tables.InsertColumns(table, column); break;
         case 2: MoveIn(grid, Index(table.RowCount), Index(table.RowCount), out var rows); editor.Tables.MoveRow(table, rows.From, rows.To); break;
         case 3:
            var columns = (From: Index(table.ColumnCount), To: Index(table.ColumnCount));
            foreach(var cells in grid) MoveIn(cells, columns.From, columns.To, out _);
            editor.Tables.MoveColumn(table, columns.From, columns.To);
            break;
         case 4 when table.RowCount > 1:
            var deletedRow = table.Cells[Index(table.Cells.Count)];
            grid.RemoveAt(deletedRow.Row);
            editor.Select(TextSelection.CaretAt(deletedRow.Text.Source.Start));
            editor.Tables.DeleteSelectedRows();
            break;
         case 5 when table.ColumnCount > 1:
            var deletedColumn = table.Cells[Index(table.Cells.Count)];
            foreach(var cells in grid) cells.RemoveAt(deletedColumn.Column);
            editor.Select(TextSelection.CaretAt(deletedColumn.Text.Source.Start));
            editor.Tables.DeleteSelectedColumns();
            break;
         default: return null;
      }

      var after = editor.Rendered.Blocks.OfType<TableCell>().FirstOrDefault()?.Table;
      var isRight = after is not null && Described(GridOf(after)) == Described(grid) && TextAround(editor) == around && editor.CaretPosition.Offset <= editor.Document.TextLength;
      return isRight ? null : $"{seed}: {before} => {editor.Document.Text}";

      int Index(int count) => random.Next(count);
   }

   static string AnyDocument(Random random)
   {
      var (before, after) = (Before[random.Next(Before.Length)], After[random.Next(After.Length)]);
      var prefix = before is "> " ? "> " : before is "- " ? "  " : before.EndsWith("2. ", StringComparison.Ordinal) ? "   " : "";
      var columnCount = random.Next(1, 4);
      var lines = Enumerable.Range(0, random.Next(1, 4)).Select(row => Line(row > 0 && random.Next(4) == 0 ? random.Next(1, columnCount + 1) : columnCount, () => $" {Cells[random.Next(Cells.Length)]} ")).ToList();
      lines.Insert(1, Line(columnCount, () => random.Next(3) == 0 ? ":-:" : "---"));

      return before + string.Join($"\n{prefix}", lines) + after;

      static string Line(int cellCount, Func<string> cell) => "|" + string.Concat(Enumerable.Range(0, cellCount).Select(_ => $"{cell()}|"));
   }

   ///<summary>The text of each cell, with its formats, row by row.</summary>
   static List<List<string>> GridOf(Table table) =>
      [..Enumerable.Range(0, table.RowCount).Select(row => Enumerable.Range(0, table.ColumnCount).Select(column => Described(table.Cells.FirstOrDefault(it => it.Row == row && it.Column == column))).ToList())];

   static string Described(TableCell? cell) => cell is null ? "" : string.Concat(cell.Text.StretchesOfTheSameFormatting.Select(it => $"{cell.Text.Value.Substring(it.Start, it.Length)}{{{it.Formatting.Formats} {it.Formatting.Link?.Target}}}"));
   static string Described(IEnumerable<IEnumerable<string>> grid) => string.Join("\n", grid.Select(it => string.Join(" | ", it)));
   static string TextAround(RenderedEditor editor) => string.Join("\n", editor.Rendered.Blocks.Where(it => it is not TableCell).Select(it => it.Text.Value));

   static List<string> EmptyRow(Table table) => [..Enumerable.Repeat("", table.ColumnCount)];

   static void Insert(List<List<string>> grid, int index, out int insertedAt, Func<List<string>> row)
   {
      insertedAt = index;
      grid.Insert(index, row());
   }

   static void ForEachRowInsert(List<List<string>> grid, int index, out int insertedAt)
   {
      insertedAt = index;
      foreach(var row in grid) row.Insert(index, "");
   }

   static void MoveIn<T>(List<T> list, int from, int to, out (int From, int To) moved)
   {
      var item = list[from];
      list.RemoveAt(from);
      list.Insert(to, item);
      moved = (from, to);
   }
}
