using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

public class Deleting_rows_and_columns
{
   static string Rows(string markdown) => Of(markdown, it => it.Tables.DeleteSelectedRows());
   static string Columns(string markdown) => Of(markdown, it => it.Tables.DeleteSelectedColumns());
   static string Table(string markdown) => Of(markdown, it => it.Tables.Delete(it.Tables.SelectedCells!.Table));

   [XF] public void deletes_the_row_that_the_caret_is_in_and_puts_the_caret_in_the_one_that_comes_there() => Rows("| a | b |\n|---|---|\n| 1 | 2‸ |\n| 3 | 4 |").Must().Be("| a | b |\n|---|---|\n| 3 | 4‸ |");
   [XF] public void deletes_the_last_row_and_puts_the_caret_in_the_same_column_of_the_one_before_it() => Rows("| a | b |\n|---|---|\n| 1‸ | 2 |").Must().Be("| a‸ | b |\n|---|---|");
   [XF] public void deletes_all_rows_that_are_selected() => Rows("| a |\n|---|\n| 1⟦2 |\n| 3⟧ |\n| 4 |").Must().Be("| a |\n|---|\n| 4‸ |");
   [XF] public void deletes_the_header_and_makes_the_next_row_that() => Rows("| a‸ | b |\n|:--|---|\n| 1 | 2 |\n| 3 | 4 |").Must().Be("| 1‸ | 2 |\n|:--|---|\n| 3 | 4 |");
   [XF] public void deletes_the_header_and_gives_the_next_row_all_cells_as_a_header_needs_them() => Rows("| a‸ | b |\n|---|---|\n| 1 |").Must().Be("| 1‸ |  |\n|---|---|");
   [XF] public void deletes_the_table_with_its_only_row() => Rows("b\n\n| a‸ |\n|---|\n\nc").Must().Be("b\n\n‸c");
   [XF] public void deletes_the_table_with_all_of_its_rows() => Rows("| ⟦a |\n|---|\n| 1⟧ |").Must().Be("‸");

   [XF] public void deletes_the_column_that_the_caret_is_in_and_puts_the_caret_in_the_one_that_comes_there() => Columns("| a‸ | b |\n|:--|--:|\n| 1 | 2 |").Must().Be("| b‸ |\n|--:|\n| 2 |");
   [XF] public void deletes_the_last_column_and_puts_the_caret_in_the_one_before_it() => Columns("| a | b |\n|---|---|\n| 1 | 2‸ |").Must().Be("| a |\n|---|\n| 1‸ |");
   [XF] public void deletes_all_columns_that_are_selected() => Columns("| a | b | c |\n|---|---|---|\n| 1 | ⟦2 | 3⟧ |").Must().Be("| a |\n|---|\n| 1‸ |");
   [XF] public void deletes_the_table_with_its_only_column() => Columns("b\n\n| a‸ |\n|---|\n| 1 |").Must().Be("b‸");

   [XF] public void deletes_the_table_and_leaves_what_is_around_it() => Table("b\n\n| a‸ |\n|---|\n| 1 |\n\nc").Must().Be("b\n\n‸c");
   [XF] public void deletes_the_table_at_the_end_and_puts_the_caret_after_what_is_before_it() => Table("b\n\n| a |\n|---|\n| 1‸ |").Must().Be("b‸");
   [XF] public void deletes_the_table_that_is_all_there_is() => Table("| a‸ | b |\n|---|---|").Must().Be("‸");
   [XF] public void deletes_the_table_in_a_list_item_with_something_after_it_and_leaves_the_item() => Table("- | a‸ |\n  |---|\n\n  b").Must().Be("- ‸b");
   [XF] public void is_undone_at_once() => Of("| a |\n|---|\n| 1‸ |", it => it.Tables.DeleteSelectedRows(), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "| a |\n|---|\n| 1 |");
}
