using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing.Tables;
using static Compze.Must.MustActions;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

///<summary>What an application's own buttons do with the tables of a <see cref="MarkdownEditor"/>.</summary>
public class What_the_application_can_do
{
   static string After(Action<MarkdownEditor> edit, string markdown, bool inTheSource)
   {
      var editor = new EditorInAWindow(markdown) { Editor = { ShowsSource = inTheSource } };
      edit(editor.Editor);
      return editor.Markdown;
   }

   static string InATable(Action<MarkdownEditor> edit, bool inTheSource = false) => After(edit, "| a | b |\n|---|---|\n| 1‸ | 2 |", inTheSource);
   static string InText(Action<MarkdownEditor> edit) => After(edit, "a‸", inTheSource: false);

   [XFOnUIThread] public void inserts_beside_the_cell_that_the_caret_is_in() => InATable(it => it.InsertBesideSelectedCells(CellSide.Right)).Must().Be("| a |  | b |\n|---|---|---|\n| 1 | ‸ | 2 |");
   [XFOnUIThread] public void inserts_in_the_source_view_too() => InATable(it => it.InsertBesideSelectedCells(CellSide.Above), inTheSource: true).Must().Be("| a | b |\n|---|---|\n| ‸ |  |\n| 1 | 2 |");
   [XFOnUIThread] public void deletes_the_row() => InATable(it => it.DeleteSelectedRows()).Must().Be("| a‸ | b |\n|---|---|");
   [XFOnUIThread] public void deletes_the_column() => InATable(it => it.DeleteSelectedColumns()).Must().Be("| b |\n|---|\n| 2‸ |");
   [XFOnUIThread] public void deletes_the_table() => InATable(it => it.DeleteTable()).Must().Be("‸");

   [XFOnUIThread] public void changes_nothing_outside_a_table() => InText(it =>
   {
      it.InsertBesideSelectedCells(CellSide.Above);
      it.DeleteSelectedRows();
      it.DeleteSelectedColumns();
      it.DeleteTable();
   }).Must().Be("a‸");

   [XFOnUIThread] public void inserts_no_table_without_columns_or_rows()
   {
      var editor = new EditorInAWindow("a‸").Editor;
      Invoking(() => editor.InsertTable(columnCount: 0, rowCount: 1)).Must().Throw<ArgumentOutOfRangeException>();
      Invoking(() => editor.InsertTable(columnCount: 1, rowCount: 0)).Must().Throw<ArgumentOutOfRangeException>();
   }
}
