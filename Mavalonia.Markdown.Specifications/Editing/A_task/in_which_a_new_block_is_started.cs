using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class in_which_a_new_block_is_started
{
   static string From(string markdown) => Of(markdown, it => it.StartNewBlock());

   [XF] public void at_its_end_is_followed_by_another() => From("- [ ] a‸").Must().Be("- [ ] a\n- [ ] ‸");
   [XF] public void at_its_end_is_followed_by_one_that_is_not_ticked() => From("- [x] a‸").Must().Be("- [x] a\n- [ ] ‸");
   [XF] public void in_its_middle_becomes_two() => From("- [ ] a‸b").Must().Be("- [ ] a\n- [ ] ‸b");
   [XF] public void in_the_middle_of_bold_text_leaves_both_parts_bold() => From("- [ ] **a‸b**").Must().Be("- [ ] **a**\n- [ ] ‸**b**");
   [XF] public void before_a_space_leaves_the_space_out() => From("- [ ] a‸ b").Must().Be("- [ ] a\n- [ ] ‸b");
   [XF] public void at_its_start_gets_an_empty_one_before_it() => From("- [ ] ‸a").Must().Be("- [ ] \n- [ ] ‸a");
   [XF] public void at_its_start_stays_ticked() => From("- [x] ‸a").Must().Be("- [ ] \n- [x] ‸a");
   [XF] public void in_a_numbered_list_is_followed_by_the_next_number() => From("9. [ ] a‸").Must().Be("9. [ ] a\n10. [ ] ‸");
   [XF] public void at_its_start_in_a_numbered_list_gets_the_next_number() => From("1. [x] ‸a").Must().Be("1. [ ] \n2. [x] ‸a");
   [XF] public void in_a_quote_is_followed_by_another_in_the_quote() => From("> - [ ] a‸").Must().Be("> - [ ] a\n> - [ ] ‸");
   [XF] public void at_its_start_in_a_quote_gets_an_empty_one_before_it_in_the_quote() => From("> - [x] ‸a").Must().Be("> - [ ] \n> - [x] ‸a");
   [XF] public void with_line_breaks_of_Windows_is_followed_by_one_of_them() => From("- [ ] a\r\n- [ ] b‸").Must().Be("- [ ] a\r\n- [ ] b\r\n- [ ] ‸");
   [XF] public void and_that_has_several_lines_splits_there() => From("- [ ] a‸\n  b").Must().Be("- [ ] a\n- [ ] ‸b");
   [XF] public void after_its_second_paragraph_gets_a_third() => From("- [ ] a\n\n  b‸").Must().Be("- [ ] a\n\n  b\n\n  ‸");
   [XF] public void that_is_written_as_a_row_of_a_table_is_followed_by_another() => From("- [ ] | a | b |‸").Must().Be("- [ ] | a | b |\n- [ ] ‸");

   [XF] public void at_its_end_with_a_list_of_tasks_in_it_gets_a_first_task_in_that_list() => From("- [ ] a‸\n  - [ ] b").Must().Be("- [ ] a\n  - [ ] ‸\n  - [ ] b");
   [XF] public void at_its_end_with_a_list_of_tasks_in_it_gets_a_first_one_that_is_not_ticked() => From("- [x] a‸\n  - [x] b").Must().Be("- [x] a\n  - [ ] ‸\n  - [x] b");
   [XF] public void at_its_end_with_a_numbered_list_of_tasks_in_it_gets_a_first_one_with_the_number_that_list_starts_with() => From("- [ ] a‸\n\n  3. [ ] b").Must().Be("- [ ] a\n\n  3. [ ] ‸\n  3. [ ] b");
   [XF] public void at_its_end_with_a_list_of_other_items_in_it_gets_a_first_item_without_a_box() => From("- [ ] a‸\n  - b").Must().Be("- [ ] a\n\n  - ‸\n  - b");
   [XF] public void at_its_end_with_a_list_in_it_whose_first_item_starts_with_a_list_of_tasks_gets_a_first_item_without_a_box() => From("- [ ] a‸\n  - - [ ] b").Must().Be("- [ ] a\n\n  - ‸\n  - - [ ] b");
   [XF] public void after_an_item_that_is_no_task_with_a_list_of_tasks_in_it_is_a_first_task_in_that_list() => From("- a‸\n  - [ ] b").Must().Be("- a\n  - [ ] ‸\n  - [ ] b");

   [XF] public void and_that_is_empty_ends_the_list() => From("- [ ] a\n- [ ] ‸").Must().Be("- [ ] a\n\n‸");
   [XF] public void and_that_is_empty_and_ticked_ends_the_list() => From("- [ ] a\n- [x] ‸").Must().Be("- [ ] a\n\n‸");
   [XF] public void and_that_is_empty_in_the_middle_ends_one_list_and_starts_another() => From("- [ ] a\n- [ ] ‸\n- [ ] b").Must().Be("- [ ] a\n\n‸\n\n- [ ] b");
   [XF] public void and_that_is_all_there_is_leaves_an_empty_document() => From("- [ ] ‸").Must().Be("‸");
   [XF] public void and_that_is_empty_in_a_list_in_a_list_becomes_a_task_of_the_outer_list() => From("- [ ] a\n  - [ ] b\n  - [ ] ‸").Must().Be("- [ ] a\n  - [ ] b\n- [ ] ‸");
   [XF] public void and_that_is_empty_in_a_quote_leaves_an_empty_paragraph_there() => From("> - [ ] ‸").Must().Be("> ‸");

   [XF] public void is_as_before_when_that_is_undone() => Of("- [x] a‸", it => it.StartNewBlock(), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "- [x] a");
}
