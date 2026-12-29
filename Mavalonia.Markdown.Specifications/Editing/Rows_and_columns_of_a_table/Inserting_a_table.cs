using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

public class Inserting_a_table
{
   static string Into(string markdown, int columnCount = 2, int rowCount = 2) => Of(markdown, it => it.AddTable(columnCount, rowCount));

   [XF] public void puts_the_caret_in_its_first_cell() => Into("‸", columnCount: 3, rowCount: 3).Must().Be("| ‸ |  |  |\n|---|---|---|\n|  |  |  |\n|  |  |  |");
   [XF] public void with_one_column_and_one_row_makes_a_header() => Into("‸", columnCount: 1, rowCount: 1).Must().Be("| ‸ |\n|---|");
   [XF] public void after_text_puts_it_in_a_block_of_its_own() => Into("a‸\n\nb").Must().Be("a\n\n| ‸ |  |\n|---|---|\n|  |  |\n\nb");
   [XF] public void between_two_words_puts_it_between_them() => Into("a ‸b").Must().Be("a \n\n| ‸ |  |\n|---|---|\n|  |  |\n\nb");
   [XF] public void over_what_is_selected_replaces_that() => Into("⟦a⟧").Must().Be("| ‸ |  |\n|---|---|\n|  |  |");
   [XF] public void in_a_list_item_puts_it_there() => Into("- a‸").Must().Be("- a\n\n  | ‸ |  |\n  |---|---|\n  |  |  |");
   [XF] public void in_code_puts_it_after_the_code() => Into("```\na‸\n```").Must().Be("```\na\n```\n\n| ‸ |  |\n|---|---|\n|  |  |");
   [XF] public void in_another_table_puts_it_after_that() => Into("| a‸ |\n|---|").Must().Be("| a |\n|---|\n\n| ‸ |  |\n|---|---|\n|  |  |");
   [XF] public void is_undone_at_once() => Of("a‸", it => it.AddTable(2, 2), it => it.Undo()).Must().Be("a‸");
}
