using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

///<summary>Inserts, deletes and moves rows and columns of tables whose cells have markup that may mean something else beside other cells. The tables and the edits are the same each time the specification runs.</summary>
public class At_random
{
   [XF] public void gives_the_table_the_cells_that_it_is_to_have_and_leaves_all_else() => Enumerable.Range(0, 3000).Select(FindFaultOfAnEdit).Where(it => it is not null).Must().BeEmpty();

   ///<summary>The document before and after an edit that does something else than it's to do. Null when it does what it is to.</summary>
   static string? FindFaultOfAnEdit(int seed)
   {
      var random = new Random(seed);
      using var editor = new RenderedEditor(new TextDocument(RandomTableDocument.Create(random)), TextSelection.CaretAt(0));
      if(FindTable(editor) is not {} table) return null; // The markup in one cell goes on in another, so that it isn't one.

      var (markdown, textAround) = (editor.Document.Text, GetTextAround(editor));
      var expected = new TableTexts(table);
      Edit(editor, table, expected, random);

      var isRight = FindTable(editor) is {} after && new TableTexts(after).Description == expected.Description && GetTextAround(editor) == textAround && editor.CaretPosition.Offset <= editor.Document.TextLength;
      return isRight ? null : $"{seed}: {markdown} => {editor.Document.Text}";
   }

   ///<summary>Makes the same edit, any of them, to <paramref name="table"/> and to the texts that are <paramref name="expected"/> of it.</summary>
   static void Edit(RenderedEditor editor, Table table, TableTexts expected, Random random)
   {
      switch(random.Next(6))
      {
         case 0: InsertRow(random.Next(table.RowCount + 1)); break;
         case 1: InsertColumn(random.Next(table.ColumnCount + 1)); break;
         case 2: MoveRow(from: random.Next(table.RowCount), to: random.Next(table.RowCount)); break;
         case 3: MoveColumn(from: random.Next(table.ColumnCount), to: random.Next(table.ColumnCount)); break;
         case 4 when table.RowCount > 1: DeleteRowOf(AnyCell()); break;
         case 5 when table.ColumnCount > 1: DeleteColumnOf(AnyCell()); break;
      }

      void PutCaretIn(TableCell cell) => editor.Select(TextSelection.CaretAt(cell.Text.Source.Start));

      TableCell AnyCell() => table.Cells[random.Next(table.Cells.Count)];

      void InsertRow(int index)
      {
         editor.Tables.InsertRows(table, index);
         expected.InsertRow(index);
      }

      void InsertColumn(int index)
      {
         editor.Tables.InsertColumns(table, index);
         expected.InsertColumn(index);
      }

      void MoveRow(int from, int to)
      {
         editor.Tables.MoveRow(table, from, to);
         expected.MoveRow(from, to);
      }

      void MoveColumn(int from, int to)
      {
         editor.Tables.MoveColumn(table, from, to);
         expected.MoveColumn(from, to);
      }

      void DeleteRowOf(TableCell cell)
      {
         PutCaretIn(cell);
         editor.Tables.DeleteSelectedRows();
         expected.DeleteRow(cell.Row);
      }

      void DeleteColumnOf(TableCell cell)
      {
         PutCaretIn(cell);
         editor.Tables.DeleteSelectedColumns();
         expected.DeleteColumn(cell.Column);
      }
   }

   static Table? FindTable(RenderedEditor editor) => editor.Rendered.Blocks.OfType<TableCell>().FirstOrDefault()?.Table;

   static string GetTextAround(RenderedEditor editor) => string.Join("\n", editor.Rendered.Blocks.Where(it => it is not TableCell).Select(it => it.Text.Value));
}
