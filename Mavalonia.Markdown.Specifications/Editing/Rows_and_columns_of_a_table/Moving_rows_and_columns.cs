using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering.Blocks;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

public class Moving_rows_and_columns
{
   const string Table = "| a | b | c |\n|:--|--:|---|\n| 1 | 2‸ | 3 |\n| 4 | 5 | 6 |";

   static string Row(int from, int to, string markdown = Table) => Of(markdown, it => it.Tables.MoveRow(TableIn(it.Rendered.Blocks), from, to));
   static string Column(int from, int to, string markdown = Table) => Of(markdown, it => it.Tables.MoveColumn(TableIn(it.Rendered.Blocks), from, to));

   static Table TableIn(IReadOnlyList<RenderedBlock> blocks) => blocks.OfType<TableCell>().First().Table;

   [XF] public void moves_a_row_down_and_the_caret_with_its_text() => Row(1, 2).Must().Be("| a | b | c |\n|:--|--:|---|\n| 4 | 5 | 6 |\n| 1 | 2‸ | 3 |");
   [XF] public void moves_a_row_up_and_leaves_the_caret_in_its_text() => Row(2, 1).Must().Be("| a | b | c |\n|:--|--:|---|\n| 4 | 5 | 6 |\n| 1 | 2‸ | 3 |");
   [XF] public void makes_a_row_that_is_moved_first_the_header() => Row(2, 0).Must().Be("| 4 | 5 | 6 |\n|:--|--:|---|\n| a | b | c |\n| 1 | 2‸ | 3 |");
   [XF] public void makes_the_row_after_a_header_that_is_moved_the_header() => Row(0, 2).Must().Be("| 1 | 2‸ | 3 |\n|:--|--:|---|\n| 4 | 5 | 6 |\n| a | b | c |");
   [XF] public void moves_a_column_with_its_alignment() => Column(1, 0).Must().Be("| b | a | c |\n|--:|:--|---|\n| 2‸ | 1 | 3 |\n| 5 | 4 | 6 |");
   [XF] public void moves_a_column_last() => Column(0, 2).Must().Be("| b | c | a |\n|--:|---|:--|\n| 2‸ | 3 | 1 |\n| 5 | 6 | 4 |");
   [XF] public void escapes_what_would_be_markup_together_with_the_cell_that_comes_after_it() => Column(1, 0, "| ](x) | **a** [b‸ |\n|:--|---|").Must().Be("| **a** \\[b‸ | \\]\\(x\\) |\n|---|:--|");
   [XF] public void leaves_the_caret_after_the_table_where_it_is() => Row(1, 2, "| a |\n|---|\n| 1 |\n| 23 |\n\nb‸c").Must().Be("| a |\n|---|\n| 23 |\n| 1 |\n\nb‸c");
   [XF] public void is_undone_at_once() => Of(Table, it => it.Tables.MoveRow(TableIn(it.Rendered.Blocks), 0, 1), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == Table.Replace("‸", "", StringComparison.Ordinal));
}
