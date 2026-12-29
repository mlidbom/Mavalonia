using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing.Tables;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

public class Inserting_columns
{
   static string Left(string markdown) => Of(markdown, it => it.Tables.InsertBeside(CellSide.Left));
   static string Right(string markdown) => Of(markdown, it => it.Tables.InsertBeside(CellSide.Right));

   [XF] public void to_the_left_puts_the_caret_in_the_same_row_of_the_new_column() => Left("| a | b |\n|---|---|\n| 1 | 2‸ |").Must().Be("| a |  | b |\n|---|---|---|\n| 1 | ‸ | 2 |");
   [XF] public void to_the_right_puts_the_caret_in_the_same_row_of_the_new_column() => Right("| a‸ | b |\n|---|---|\n| 1 | 2 |").Must().Be("| a | ‸ | b |\n|---|---|---|\n| 1 |  | 2 |");
   [XF] public void to_the_left_of_the_first_puts_it_first() => Left("| a‸ |\n|---|").Must().Be("| ‸ | a |\n|---|---|");
   [XF] public void to_the_right_of_the_last_puts_it_last() => Right("| a‸ |\n|---|\n| 1 |").Must().Be("| a | ‸ |\n|---|---|\n| 1 |  |");
   [XF] public void beside_the_columns_that_are_selected_inserts_as_many() => Right("| ⟦a | b⟧ | c |\n|---|---|---|").Must().Be("| a | b | ‸ |  | c |\n|---|---|---|---|---|");
   [XF] public void keeps_the_alignment_of_the_others() => Left("| a | b‸ |\n|:--|:-:|").Must().Be("| a | ‸ | b |\n|:--|---|:-:|");
   [XF] public void keeps_the_formatting_of_the_others() => Left("| **a**‸ | `b` [c](d) |\n|---|---|").Must().Be("| ‸ | **a** | `b` [c](d) |\n|---|---|---|");
   [XF] public void in_a_row_with_too_few_cells_gives_it_all_of_them() => Right("| a | b‸ |\n|---|---|\n| 1 |").Must().Be("| a | b | ‸ |\n|---|---|---|\n| 1 |  |  |");
   [XF] public void where_the_rows_have_no_pipes_around_them_writes_those() => Right("a | b‸\n--|--\n1 | 2").Must().Be("|a | b| ‸ |\n|--|--|---|\n|1 | 2|  |");
   [XF] public void beside_a_cell_with_a_pipe_in_code_leaves_that_there() => Right("| `a\\|b`‸ | c |\n|---|---|").Must().Be("| `a\\|b` | ‸ | c |\n|---|---|---|");
   [XF] public void beside_a_cell_with_an_escaped_pipe_leaves_that_there() => Right("| a\\|b‸ | c\\| |\n|---|---|").Must().Be("| a\\|b | ‸ | c\\| |\n|---|---|---|");
   [XF] public void in_a_quote_inserts_them_in_the_quote() => Left("> | a‸ |\n> |---|\n> | 1 |").Must().Be("> | ‸ | a |\n> |---|---|\n> |  | 1 |");
   [XF] public void is_undone_at_once() => Of("| a‸ |\n|---|", it => it.Tables.InsertBeside(CellSide.Left), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "| a |\n|---|");
}
