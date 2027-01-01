using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_list_indented_with_tabs;

public class in_which_a_new_block_is_started
{
   static string From(string markdown) => Of(markdown, it => it.StartNewBlock());

   [XF] public void after_an_item_gets_another_with_a_tab() => From("- a\n\t- b‸\n\t- c").Must().Be("- a\n\t- b\n\t- ‸\n\t- c");
   [XF] public void after_an_item_two_tabs_in_gets_another_with_two() => From("- a\n\t- b\n\t\t- c‸\n\t\t- d").Must().Be("- a\n\t- b\n\t\t- c\n\t\t- ‸\n\t\t- d");
   [XF] public void after_a_numbered_item_gets_the_next_number() => From("1. a\n\t1. b‸\n\t2. c").Must().Be("1. a\n\t1. b\n\t2. ‸\n\t2. c");
   [XF] public void after_a_task_gets_another() => From("- a\n\t- [x] b‸").Must().Be("- a\n\t- [x] b\n\t- [ ] ‸");
   [XF] public void after_an_item_in_a_quote_gets_another_in_the_quote() => From("> - a\n> \t- b‸").Must().Be("> - a\n> \t- b\n> \t- ‸");
   [XF] public void in_the_middle_of_an_item_gets_the_rest_of_it_as_another() => From("- a\n\t- b‸c\n\t\t- d").Must().Be("- a\n\t- b\n\t- ‸c\n\t\t- d");
   [XF] public void after_a_paragraph_of_an_item_gets_another_in_the_item() => From("- a\n\t- b\n\n\t\tc‸").Must().Be("- a\n\t- b\n\n\t\tc\n\n\t\t‸");
   [XF] public void after_an_item_with_a_list_in_it_gets_a_first_item_of_that() => From("- a‸\n\t- b").Must().Be("- a\n\n\t- ‸\n\t- b");
   [XF] public void in_an_empty_item_gets_an_item_of_the_list_around_its_own() => From("- a\n\t- b\n\t- ‸\n\t- c").Must().Be("- a\n\t- b\n- ‸\n\t- c");
   [XF] public void in_a_quote_in_an_item_gets_another_paragraph_in_that() => From("- a\n\t> b‸").Must().Be("- a\n\t> b\n\t>\n\t> ‸");
   [XF] public void with_Windows_line_breaks_gets_one_of_them() => From("- a\r\n\t- b‸\r\n\t- c").Must().Be("- a\r\n\t- b\r\n\t- ‸\r\n\t- c");
   [XF] public void after_an_item_whose_marker_only_is_followed_by_a_tab_gets_another_with_that() => From("1.\ta‸").Must().Be("1.\ta\n2.\t‸");
   [XF] public void with_a_new_line_in_an_item_gets_that_in_line_with_the_text() => Of("- a\n\t- b‸", it => it.BreakLine(), Type("c")).Must().Be("- a\n\t- b\\\n\t\tc‸");

   public class beside_a_list_that_is_indented_with_spaces : in_which_a_new_block_is_started
   {
      [XF] public void gets_an_item_as_the_one_before_it_has_it() => From("- a\n  - b‸\n- c\n\t- d").Must().Be("- a\n  - b\n  - ‸\n- c\n\t- d");
      [XF] public void gets_an_item_with_a_tab_after_one_with_a_tab() => From("- a\n  - b\n- c\n\t- d‸").Must().Be("- a\n  - b\n- c\n\t- d\n\t- ‸");
   }
}
