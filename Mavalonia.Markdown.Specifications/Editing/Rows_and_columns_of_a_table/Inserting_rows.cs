using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing.Tables;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

public class Inserting_rows
{
   static string Above(string markdown) => Of(markdown, it => it.Tables.InsertBeside(CellSide.Above));
   static string Below(string markdown) => Of(markdown, it => it.Tables.InsertBeside(CellSide.Below));

   [XF] public void above_a_row_puts_the_caret_in_the_same_column_of_the_new_row() => Above("| a | b |\n|---|---|\n| 1 | 2 |\n| 3 | 4‸ |").Must().Be("| a | b |\n|---|---|\n| 1 | 2 |\n|  | ‸ |\n| 3 | 4 |");
   [XF] public void below_a_row_puts_the_caret_in_the_same_column_of_the_new_row() => Below("| a | b |\n|---|---|\n| 1 | 2‸ |\n| 3 | 4 |").Must().Be("| a | b |\n|---|---|\n| 1 | 2 |\n|  | ‸ |\n| 3 | 4 |");
   [XF] public void below_the_last_row_adds_it_at_the_end() => Below("| a |\n|---|\n| 1‸ |\n\nb").Must().Be("| a |\n|---|\n| 1 |\n| ‸ |\n\nb");
   [XF] public void below_the_header_puts_it_after_the_delimiter_row() => Below("| a‸ |\n|---|\n| 1 |").Must().Be("| a |\n|---|\n| ‸ |\n| 1 |");
   [XF] public void below_the_header_of_a_table_with_only_that_adds_the_first_row() => Below("| a‸ |\n|---|").Must().Be("| a |\n|---|\n| ‸ |");
   [XF] public void above_the_header_makes_the_new_row_the_header() => Above("| a‸ | b |\n|:--|---|\n| 1 | 2 |").Must().Be("| ‸ |  |\n|:--|---|\n| a | b |\n| 1 | 2 |");
   [XF] public void above_the_rows_that_are_selected_inserts_as_many() => Above("| a |\n|---|\n| ⟦1 |\n| 2⟧ |").Must().Be("| a |\n|---|\n| ‸ |\n|  |\n| 1 |\n| 2 |");
   [XF] public void below_the_rows_that_are_selected_inserts_as_many() => Below("| a |\n|---|\n| ⟦1 |\n| 2⟧ |").Must().Be("| a |\n|---|\n| 1 |\n| 2 |\n| ‸ |\n|  |");
   [XF] public void in_a_quote_inserts_them_in_the_quote() => Below("> | a |\n> |---|\n> | 1‸ |\n> | 2 |").Must().Be("> | a |\n> |---|\n> | 1 |\n> | ‸ |\n> | 2 |");
   [XF] public void above_the_header_in_a_list_item_keeps_the_table_in_the_item() => Above("- | a‸ |\n  |---|\n  | 1 |\n- b").Must().Be("- | ‸ |\n  |---|\n  | a |\n  | 1 |\n- b");
   [XF] public void above_the_header_in_a_list_item_right_under_text_keeps_the_table_in_the_item() => Above("a\n- | b‸ |\n  |---|").Must().Be("a\n\n- | ‸ |\n  |---|\n  | b |");
   [XF] public void uses_the_line_breaks_of_Windows_where_the_document_does() => Below("| a |\r\n|---|\r\n| 1‸ |").Must().Be("| a |\r\n|---|\r\n| 1 |\r\n| ‸ |");
   [XF] public void changes_nothing_that_is_written_of_the_others() => Below("a | **b**\n:- | -:\n1‸ | `x`").Must().Be("a | **b**\n|:- | -:|\n1 | `x`\n| ‸ |  |");
   [XF] public void is_undone_at_once() => Of("| a |\n|---|\n| 1‸ |", it => it.Tables.InsertBeside(CellSide.Below), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "| a |\n|---|\n| 1 |");
}
