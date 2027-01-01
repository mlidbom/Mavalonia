using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Starting_a_new_block
{
   static string From(string markdown) => Of(markdown, it => it.StartNewBlock());

   [XF] public void at_the_end_of_a_paragraph_adds_an_empty_one() => From("a‸").Must().Be("a\n\n‸");
   [XF] public void in_the_middle_of_a_paragraph_makes_it_two() => From("a‸b").Must().Be("a\n\n‸b");
   [XF] public void before_a_space_leaves_the_space_out() => From("a‸ b").Must().Be("a\n\n‸b");
   [XF] public void at_the_start_of_a_paragraph_adds_an_empty_one_before_it() => From("a\n\n‸b").Must().Be("a\n\n\n\n‸b");
   [XF] public void between_two_paragraphs_adds_an_empty_one() => From("a‸\n\nb").Must().Be("a\n\n‸\n\nb");
   [XF] public void in_an_empty_document_adds_an_empty_paragraph() => From("‸").Must().Be("\n\n‸");
   [XF] public void in_the_middle_of_bold_text_leaves_both_parts_bold() => From("**a‸b**").Must().Be("**a**\n\n‸**b**");
   [XF] public void after_bold_text_leaves_the_markup_with_it() => From("**a‸** b").Must().Be("**a**\n\n‸b");
   [XF] public void at_a_line_break_replaces_the_line_break() => From("a‸\nb").Must().Be("a\n\n‸b");
   [XF] public void after_the_line_break_at_the_end_replaces_the_line_break() => From("a\n‸").Must().Be("a\n\n‸");
   [XF] public void on_an_empty_line_inside_a_paragraph_makes_an_empty_paragraph_of_it() => From("a\n‸\\\nb").Must().Be("a\n\n‸\n\nb");
   [XF] public void on_the_empty_last_line_of_a_paragraph_makes_an_empty_paragraph_of_it() => From("a\n‸\n\nb").Must().Be("a\n\n‸\n\nb");
   [XF] public void with_windows_line_breaks_adds_one_of_them() => From("a\r\n\r\nb‸").Must().Be("a\r\n\r\nb\r\n\r\n‸");

   [XF] public void at_the_end_of_a_heading_adds_an_empty_paragraph() => From("# a‸").Must().Be("# a\n\n‸");
   [XF] public void in_the_middle_of_a_heading_makes_a_paragraph_of_the_rest() => From("# a‸b").Must().Be("# a\n\n‸b");
   [XF] public void at_the_start_of_a_heading_adds_an_empty_paragraph_before_it() => From("# ‸a").Must().Be("\n\n# ‸a");
   [XF] public void in_an_empty_heading_right_before_a_paragraph_makes_it_an_empty_paragraph() => From("# ‸\na").Must().Be("‸\n\na");
   [XF] public void in_an_empty_heading_makes_it_a_paragraph() => From("# ‸").Must().Be("‸");

   [XF] public void in_a_list_item_adds_another() => From("- a‸").Must().Be("- a\n- ‸");
   [XF] public void in_the_middle_of_a_list_item_makes_it_two() => From("- a‸b").Must().Be("- a\n- ‸b");
   [XF] public void in_a_heading_with_marks_after_its_text_leaves_them_out() => From("# a‸b #").Must().Be("# a\n\n‸b");
   [XF] public void in_a_list_item_with_a_tab_after_its_marker_adds_another() => From("-\ta‸").Must().Be("-\ta\n-\t‸");
   [XF] public void in_a_numbered_list_item_adds_the_next_number() => From("9. a‸").Must().Be("9. a\n10. ‸");
   [XF] public void in_a_numbered_list_item_with_a_parenthesis_adds_the_next_number_with_one() => From("9) a‸").Must().Be("9) a\n10) ‸");
   [XF] public void in_a_list_item_of_a_list_in_a_list_adds_another_to_the_inner_list() => From("- a\n  - b‸").Must().Be("- a\n  - b\n  - ‸");
   [XF] public void in_a_list_item_that_is_further_in_than_it_has_to_be_adds_another_as_far_in() => From("- a\n    - b‸\n    - c").Must().Be("- a\n    - b\n    - ‸\n    - c");
   [XF] public void in_a_numbered_list_item_that_is_further_in_than_it_has_to_be_adds_the_next_number_as_far_in() => From("1. a\n\n     9. b‸\n     10. c").Must().Be("1. a\n\n     9. b\n     10. ‸\n     10. c");
   [XF] public void in_a_task_that_is_further_in_than_it_has_to_be_adds_another_as_far_in() => From("- a\n    - [x] b‸").Must().Be("- a\n    - [x] b\n    - [ ] ‸");
   [XF] public void in_a_list_item_in_a_quote_that_is_further_in_than_it_has_to_be_adds_another_as_far_in() => From("> - a\n>     - b‸").Must().Be("> - a\n>     - b\n>     - ‸");
   [XF] public void in_an_empty_list_item_of_a_list_that_is_further_in_than_it_has_to_be_leaves_the_item_after_it_an_item() => From("- a\n    - b\n    - ‸\n    - c").Must().Be("- a\n    - b\n- ‸\n    - c");
   [XF] public void in_a_list_item_in_a_quote_adds_another_in_the_quote() => From("> - a‸").Must().Be("> - a\n> - ‸");
   [XF] public void in_a_second_paragraph_of_a_list_item_adds_a_third() => From("- a\n\n  b‸").Must().Be("- a\n\n  b\n\n  ‸");
   [XF] public void in_an_empty_list_item_at_the_end_ends_the_list() => From("- a\n- ‸").Must().Be("- a\n\n‸");
   [XF] public void in_an_empty_list_item_in_the_middle_ends_one_list_and_starts_another() => From("- a\n- ‸\n- b").Must().Be("- a\n\n‸\n\n- b");
   [XF] public void in_an_empty_list_item_that_is_all_there_is_leaves_an_empty_document() => From("- ‸").Must().Be("‸");
   [XF] public void in_an_empty_list_item_of_a_list_in_a_list_makes_it_an_item_of_the_outer_list() => From("- a\n  - b\n  - ‸").Must().Be("- a\n  - b\n- ‸");
   [XF] public void in_an_empty_numbered_list_item_of_a_list_in_a_list_makes_it_the_next_item_of_the_outer_list() => From("1. a\n   - b\n   - ‸").Must().Be("1. a\n   - b\n2. ‸");

   [XF] public void at_the_end_of_a_list_item_with_a_list_in_it_adds_a_first_item_to_that_list_after_a_blank_line() => From("- a\n  - b‸\n    - c").Must().Be("- a\n  - b\n\n    - ‸\n    - c");
   [XF] public void at_the_end_of_a_list_item_with_a_list_after_a_blank_line_in_it_adds_a_first_item_after_that_blank_line() => From("- a‸\n\n  - b").Must().Be("- a\n\n  - ‸\n  - b");
   [XF] public void at_the_end_of_a_list_item_with_a_list_in_it_in_a_quote_adds_a_first_item_in_the_quote() => From("> - a‸\n>   - b").Must().Be("> - a\n>\n>   - ‸\n>   - b");
   [XF] public void at_the_end_of_a_list_item_with_a_numbered_list_in_it_gives_the_first_item_the_number_that_list_starts_with() => From("- a‸\n\n  3) b\n  4) c").Must().Be("- a\n\n  3) ‸\n  3) b\n  4) c");
   [XF] public void at_the_end_of_a_list_item_with_a_list_in_it_that_is_indented_further_than_needed_adds_a_first_item_as_far_in() => From("- a‸\n    - b").Must().Be("- a\n\n    - ‸\n    - b");
   [XF] public void at_the_end_of_a_list_item_with_a_list_in_it_that_is_indented_with_a_tab_adds_a_first_item_with_a_tab() => From("- a‸\n\t- b").Must().Be("- a\n\n\t- ‸\n\t- b");
   [XF] public void at_the_end_of_a_list_item_with_a_list_in_it_with_windows_line_breaks_adds_those() => From("- a‸\r\n  - b").Must().Be("- a\r\n\r\n  - ‸\r\n  - b");
   [XF] public void at_the_end_of_a_heading_in_a_list_item_with_a_list_in_it_adds_a_first_item_to_that_list() => From("- # a‸\n  - b").Must().Be("- # a\n  - ‸\n  - b");
   [XF] public void on_the_empty_last_line_of_a_list_item_with_a_list_in_it_makes_a_first_item_of_it() => From("- a\n  ‸\n\n  - b").Must().Be("- a\n\n  - ‸\n  - b");
   [XF] public void in_the_middle_of_a_list_item_with_a_list_in_it_leaves_the_list_in_the_second_of_the_two() => From("- a‸b\n  - c").Must().Be("- a\n- ‸b\n  - c");
   [XF] public void in_a_second_paragraph_of_a_list_item_right_before_a_list_adds_a_third() => From("- a\n\n  b‸\n  - c").Must().Be("- a\n\n  b\n\n  ‸\n\n  - c");
   [XF] public void at_the_start_of_the_first_item_of_a_list_in_a_list_item_adds_an_empty_one_before_it_after_a_blank_line() => From("- a\n  - ‸b").Must().Be("- a\n\n  - \n  - ‸b");
   [XF] public void at_the_start_of_an_item_after_another_adds_an_empty_one_between_them() => From("- a\n- ‸b").Must().Be("- a\n- \n- ‸b");
   [XF] public void in_an_empty_list_item_with_a_list_in_it_makes_it_an_item_of_the_outer_list_with_that_list_in_it() => From("- a\n  - b\n\n    - ‸\n    - c").Must().Be("- a\n  - b\n  - ‸\n    - c");
   [XF] public void at_the_end_of_a_list_item_with_a_list_in_it_again_and_again_takes_that_list_out_of_the_lists_with_the_new_item() =>
      Of("- a\n  - b‸\n    - c", it => it.StartNewBlock(), it => it.StartNewBlock(), it => it.StartNewBlock(), it => it.StartNewBlock(), Type("d")).Must().Be("- a\n  - b\n\nd‸\n\n- c");

   [XF] public void in_a_quote_adds_a_paragraph_to_it() => From("> a‸").Must().Be("> a\n>\n> ‸");
   [XF] public void in_an_empty_paragraph_at_the_end_of_a_quote_leaves_the_quote() => From("> a\n>\n> ‸").Must().Be("> a\n\n‸");
   [XF] public void in_an_empty_paragraph_in_the_middle_of_a_quote_makes_it_two_quotes() => From("> a\n>\n> ‸\n>\n> b").Must().Be("> a\n\n‸\n\n> b");
   [XF] public void in_an_empty_quote_makes_it_a_paragraph() => From("> ‸").Must().Be("‸");
   [XF] public void in_an_empty_paragraph_of_a_quote_in_a_quote_leaves_the_inner_quote() => From("> > a\n> >\n> > ‸").Must().Be("> > a\n>\n> ‸");

   [XF] public void in_code_adds_a_line() => From("```\na‸b\n```").Must().Be("```\na\n‸b\n```");
   [XF] public void in_code_in_a_quote_adds_a_line_in_the_quote() => From("> ```\n> a‸\n> ```").Must().Be("> ```\n> a\n> ‸\n> ```");
   [XF] public void on_an_empty_last_line_of_code_leaves_the_code() => From("```\na\n‸\n```").Must().Be("```\na\n```\n\n‸");
   [XF] public void on_an_empty_last_line_of_code_before_a_paragraph_adds_a_paragraph_between_them() => From("```\na\n‸\n```\n\nb").Must().Be("```\na\n```\n\n‸\n\nb");
   [XF] public void on_an_empty_last_line_of_code_that_is_not_closed_closes_it() => From("```\na\n‸").Must().Be("```\na\n```\n\n‸");
   [XF] public void on_the_only_line_of_code_adds_a_line() => From("```\n‸\n```").Must().Be("```\n\n‸\n```");

   [XF] public void in_a_cell_goes_to_the_cell_below() => From("| A | B |\n|---|---|\n| 1‸ | 2 |\n| 3 | 4 |").Must().Be("| A | B |\n|---|---|\n| 1 | 2 |\n| 3‸ | 4 |");
   [XF] public void in_a_cell_of_the_last_row_adds_a_paragraph_after_the_table() => From("| A |\n|---|\n| 1‸ |").Must().Be("| A |\n|---|\n| 1 |\n\n‸");
   [XF] public void in_a_cell_of_the_last_row_before_an_empty_paragraph_goes_there() => From("| A |\n|---|\n| 1‸ |\n\n").Must().Be("| A |\n|---|\n| 1 |\n\n‸");
   [XF] public void at_a_thematic_break_adds_a_paragraph_after_it() => From("a\n\n---‸\n\nb").Must().Be("a\n\n---\n\n‸\n\nb");
   [XF] public void at_a_thematic_break_before_an_empty_paragraph_goes_there() => From("---‸\n\n").Must().Be("---\n\n‸");
   [XF] public void at_a_thematic_break_in_a_list_item_adds_a_paragraph_to_the_item() => From("* ---‸").Must().Be("* ---\n\n  ‸");

   [XF] public void after_what_is_selected_replaces_it() => From("a⟦b⟧c").Must().Be("a\n\n‸c");

   [XF] public void after_a_line_that_is_written_as_the_header_of_a_table_makes_a_table_with_an_empty_row() => From("| a | b |‸").Must().Be("| a | b |\n|---|---|\n| ‸ |  |");
   [XF] public void after_a_header_and_the_line_under_it_makes_a_table_with_an_empty_row() => Of("‸", Type("| a | b |"), it => it.BreakLine(), Type("|---|---|"), it => it.StartNewBlock()).Must().Be("| a | b |\n|---|---|\n| ‸ |  |");
   [XF] public void after_all_the_lines_of_a_table_makes_a_table_with_an_empty_row_after_them() => Of("‸", Type("| a | b |"), it => it.BreakLine(), Type("| :-- | - |"), it => it.BreakLine(), Type("| 1 | 2 |"), it => it.StartNewBlock()).Must().Be("| a | b |\n|---|---|\n| 1 | 2 |\n| ‸ |  |");
   [XF] public void that_makes_a_table_keeps_the_formatting_of_the_cells() => From("| **a** | `b` [c](d) |‸").Must().Be("| **a** | `b` [c](d) |\n|---|---|\n| ‸ |  |");
   [XF] public void that_makes_a_table_with_HTML_and_with_cells_that_would_be_markup_together_keeps_the_formatting() => From("| \\[ | \\](x) | <b> | **c** |‸").Must().Be("| \\[ | \\]\\(x\\) | <b> | **c** |\n|---|---|---|---|\n| ‸ |  |  |  |");
   [XF] public void that_makes_a_table_in_a_quote_makes_it_there() => From("> | a | b |‸").Must().Be("> | a | b |\n> |---|---|\n> | ‸ |  |");
   [XF] public void that_makes_a_table_in_a_list_item_makes_it_there() => From("- | a | b |‸").Must().Be("- | a | b |\n  |---|---|\n  | ‸ |  |");
   [XF] public void that_makes_a_table_before_a_list_leaves_the_list_after_it() => From("| a | b |‸\n- c").Must().Be("| a | b |\n|---|---|\n| ‸ |  |\n\n- c");
   [XF] public void that_makes_a_table_is_undone_at_once() => Of("| a | b |‸", it => it.StartNewBlock(), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "| a | b |");
   [XF] public void after_a_line_with_a_single_cell_starts_a_paragraph() => From("| a |‸").Must().Be("| a |\n\n‸");
   [XF] public void after_a_line_with_a_pipe_in_it_starts_a_paragraph() => From("a | b | c‸").Must().Be("a | b | c\n\n‸");
   [XF] public void after_text_and_a_line_that_is_written_as_the_header_of_a_table_starts_a_paragraph() => From("a\n| b | c |‸").Must().Be("a\n| b | c |\n\n‸");
   [XF] public void in_an_empty_last_row_of_a_table_removes_the_row_and_adds_a_paragraph_after_the_table() => From("| a | b |\n|---|---|\n| 1 | 2 |\n|  | ‸ |").Must().Be("| a | b |\n|---|---|\n| 1 | 2 |\n\n‸");
   [XF] public void in_an_empty_last_row_of_a_table_with_line_breaks_of_Windows_removes_the_row() => From("| a |\r\n|---|\r\n| ‸ |").Must().Be("| a |\r\n|---|\r\n\r\n‸");
   [XF] public void in_a_header_without_text_adds_a_paragraph_after_the_table() => From("| ‸ |  |\n|---|---|").Must().Be("|  |  |\n|---|---|\n\n‸");
}
