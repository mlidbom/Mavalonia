using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;
using static Compze.Must.MustActions;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

public class A_table_that_is_not_rendered_any_more
{
   static void IsRejectedBy(Action<RenderedEditor, Table> edit)
   {
      using var editor = EditorOf("a\n\n| b |\n|---|\n| 1‸ |");
      var table = editor.Tables.SelectedCells!.Table;
      editor.Document.Insert(0, "x");
      Invoking(() => edit(editor, table)).Must().Throw<ArgumentException>();
      editor.Document.Text.Must().Be("xa\n\n| b |\n|---|\n| 1 |");
   }

   [XF] public void can_not_get_rows() => IsRejectedBy((editor, table) => editor.Tables.InsertRows(table, index: 1));
   [XF] public void can_not_be_given_another_order() => IsRejectedBy((editor, table) => editor.Tables.MoveRow(table, from: 1, to: 0));
   [XF] public void can_not_be_deleted() => IsRejectedBy((editor, table) => editor.Tables.Delete(table));
}
