using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_list_indented_with_tabs;

public class with_other_blocks_in_it
{
   static void InTheTable(RenderedEditor editor, Action<Table> edit) => edit(((TableCell)editor.CaretPosition.Block).Table);

   const string ListWithATable = "- a\n\t- b\n\n\t\t| A | B |\n\t\t|---|---|\n\t\t| ‸1 | 2 |";

   [XF] public void gets_a_row_of_a_table_with_tabs() => Of(ListWithATable, editor => InTheTable(editor, it => editor.Tables.InsertRows(it, 2))).Must().Be("- a\n\t- b\n\n\t\t| A | B |\n\t\t|---|---|\n\t\t| 1 | 2 |\n\t\t| ‸ |  |");
   [XF] public void has_its_tabs_when_a_column_of_a_table_is_moved() => Of(ListWithATable, editor => InTheTable(editor, it => editor.Tables.MoveColumn(it, 0, 1))).Must().Be("- a\n\t- b\n\n\t\t| B | A |\n\t\t|---|---|\n\t\t| 2 | 1‸ |".Replace("1‸", "‸1", StringComparison.Ordinal));
   [XF] public void has_its_tabs_when_a_table_is_deleted() => Of(ListWithATable + "\n\n\t\tc", editor => InTheTable(editor, editor.Tables.Delete)).Must().Be("- a\n\t- b\n\n\t\t‸c");
   [XF] public void gets_a_table_with_tabs() => Of("- a\n\t- b‸", it => it.AddTable(1, 2)).Must().Be("- a\n\t- b\n\n\t\t| ‸ |\n\t\t|---|\n\t\t|  |");
   [XF] public void gets_a_quote_with_tabs() => Of("- a\n\t- b‸", it => it.Quote("x\ny")).Must().Be("- a\n\t- b\n\n\t\t> x\n\t\t> y\n\n\t\t‸");
   [XF] public void gets_a_line_of_code_with_tabs() => Of("- a\n\t- b\n\t\t```\n\t\tc‸\n\t\t```", it => it.StartNewBlock()).Must().Be("- a\n\t- b\n\t\t```\n\t\tc\n\t\t‸\n\t\t```");
   [XF] public void gets_code_with_tabs_when_a_fence_is_typed() => Of("- a\n\n\t‸", Type("```"), Type("b")).Must().Be("- a\n\n\t```\n\tb‸\n\t```");
   [XF] public void gets_text_at_the_start_of_code_that_starts_inside_a_tab() => Of("- a\n\n  ```\n‸\tb\n  ```", Type("x")).Must().Be("- a\n\n  ```\n  x‸  b\n  ```");
}
