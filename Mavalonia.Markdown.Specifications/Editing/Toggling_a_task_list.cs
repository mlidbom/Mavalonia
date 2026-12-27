using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Toggling_a_task_list
{
   static string Tasks(string markdown) => Of(markdown, it => it.ToggleTaskList());

   [XF] public void makes_the_paragraph_at_the_caret_a_task() => Tasks("a‸").Must().Be("- [ ] a‸");
   [XF] public void leaves_the_caret_where_it_is_in_the_text() => Tasks("a‸b").Must().Be("- [ ] a‸b");
   [XF] public void makes_an_empty_document_a_task_to_write_in() => Tasks("‸").Must().Be("- [ ] ‸");
   [XF] public void makes_each_selected_paragraph_a_task_of_one_list() => Tasks("⟦a\n\nb⟧").Must().Be("- [ ] ⟦a\n- [ ] b⟧");
   [XF] public void makes_a_paragraph_of_several_lines_one_task() => Tasks("a‸\nb").Must().Be("- [ ] a‸\n  b");
   [XF] public void makes_a_paragraph_in_a_quote_a_task_in_the_quote() => Tasks("> a‸").Must().Be("> - [ ] a‸");
   [XF] public void makes_the_paragraph_after_a_bulleted_list_a_task_of_that_list() => Tasks("* a\n\nb‸").Must().Be("* a\n* [ ] b‸");
   [XF] public void makes_the_paragraph_after_a_numbered_list_a_task_of_a_bulleted_one() => Tasks("1. a\n\nb‸").Must().Be("1. a\n\n- [ ] b‸");
   [XF] public void makes_a_paragraph_after_the_first_of_a_list_item_a_task_of_a_list_inside_the_item() => Tasks("- a\n\n  b‸").Must().Be("- a\n  - [ ] b‸");
   [XF] public void keeps_the_line_breaks_of_Windows() => Tasks("⟦a\r\n\r\nb⟧").Must().Be("- [ ] ⟦a\r\n- [ ] b⟧");

   [XF] public void gives_an_item_of_a_bulleted_list_a_box_after_its_bullet() => Tasks("* a‸").Must().Be("* [ ] a‸");
   [XF] public void gives_an_item_of_a_numbered_list_a_box_after_its_number() => Tasks("3) a‸").Must().Be("3) [ ] a‸");
   [XF] public void gives_only_the_selected_items_a_box() => Tasks("- a\n- ⟦b\n- c⟧\n- d").Must().Be("- a\n- [ ] ⟦b\n- [ ] c⟧\n- d");
   [XF] public void gives_an_item_a_box_and_leaves_the_list_in_it() => Tasks("- a‸\n  - b").Must().Be("- [ ] a‸\n  - b");
   [XF] public void gives_an_empty_item_a_box() => Tasks("- a\n- ‸").Must().Be("- a\n- [ ] ‸");
   [XF] public void gives_an_empty_item_without_a_space_after_its_bullet_a_box_after_one() => Tasks("- a\n-‸\n  - b").Must().Be("- a\n- [ ] ‸\n  - b");
   [XF] public void gives_each_selected_item_of_lists_in_lists_a_box() => Tasks("- ⟦a\n  1. b\n     - c⟧").Must().Be("- [ ] ⟦a\n  1. [ ] b\n     - [ ] c⟧");

   [XF] public void gives_an_empty_item_right_above_a_paragraph_a_box_and_a_blank_line_after_it() => Tasks("- ‸\na").Must().Be("- [ ] ‸\n\na");
   [XF] public void gives_an_empty_item_right_above_a_list_in_it_whose_first_item_is_empty_a_box_and_a_blank_line_after_it() => Tasks("- ‸\n  - ").Must().Be("- [ ] ‸\n\n  - ");

   [XF] public void leaves_the_tasks_ticked_that_are_when_some_that_is_selected_is_no_task() => Tasks("- [x] ⟦a\n- [ ] b\n- c\n\nd⟧").Must().Be("- [x] ⟦a\n- [ ] b\n- [ ] c\n- [ ] d⟧");
   [XF] public void makes_a_paragraph_that_starts_as_a_task_does_the_task_that_it_says() => Tasks("⟦[ ] a\n\n[x] b⟧").Must().Be("- [ ] ⟦a\n- [x] b⟧");

   [XF] public void leaves_a_heading_as_it_is() => Tasks("# a‸").Must().Be("# a‸");
   [XF] public void leaves_a_heading_in_a_list_as_it_is() => Tasks("- # a‸").Must().Be("- # a‸");
   [XF] public void makes_the_paragraphs_below_a_selected_heading_tasks() => Tasks("# ⟦a\n\nb\n\nc⟧").Must().Be("# ⟦a\n\n- [ ] b\n- [ ] c⟧");
   [XF] public void leaves_code_blocks_alone() => Tasks("```\na‸\n```").Must().Be("```\na‸\n```");
   [XF] public void leaves_tables_alone() => Tasks("| a‸ |\n|---|").Must().Be("| a‸ |\n|---|");

   [XF] public void makes_a_paragraph_of_the_task_at_the_caret() => Tasks("- [ ] a‸").Must().Be("a‸");
   [XF] public void makes_a_paragraph_of_a_ticked_task() => Tasks("- [x] a‸").Must().Be("a‸");
   [XF] public void makes_a_paragraph_of_a_numbered_task() => Tasks("1. [ ] a‸").Must().Be("a‸");
   [XF] public void makes_a_paragraph_of_a_task_in_the_middle_of_a_list() => Tasks("- [ ] a\n- [ ] b‸\n- [ ] c").Must().Be("- [ ] a\n\nb‸\n\n- [ ] c");
   [XF] public void makes_paragraphs_of_the_selected_tasks_when_all_that_is_selected_are_tasks() => Tasks("- [ ] ⟦a\n- [x] b⟧").Must().Be("⟦a\n\nb⟧");
   [XF] public void makes_paragraphs_of_the_selected_tasks_also_below_a_heading() => Tasks("# ⟦a\n\n- [ ] b⟧").Must().Be("# ⟦a\n\nb⟧");
   [XF] public void makes_a_paragraph_of_a_task_whose_text_starts_with_what_starts_a_list_outside_it() => Tasks("- [ ] 1. a‸").Must().Be("1\\. a‸");
   [XF] public void makes_a_paragraph_of_a_task_whose_text_starts_with_what_starts_a_heading_outside_it() => Tasks("- [ ] # a‸").Must().Be("\\# a‸");
   [XF] public void takes_a_task_of_a_list_inside_another_task_into_the_list_of_that_task() => Tasks("- [ ] a\n  - [ ] b‸").Must().Be("- [ ] a\n- [ ] b‸");

   [XF] public void is_undone_as_one() => Of("⟦a\n\n1. b⟧", it => it.ToggleTaskList(), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "a\n\n1. b");
   [XF] public void again_makes_the_paragraphs_again() => Of("⟦a\n\nb⟧", it => it.ToggleTaskList(), it => it.ToggleTaskList()).Must().Be("⟦a\n\nb⟧");
}
