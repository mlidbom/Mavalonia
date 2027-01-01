using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering.Containers;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_list_indented_with_tabs;

public class whose_items_are_moved
{
   static string Indent(string markdown) => Of(markdown, it => it.Indent());
   static string Outdent(string markdown) => Of(markdown, it => it.Outdent());

   [XF] public void further_in_takes_what_is_in_the_item_along() => Indent("- a\n- ‸b\n\n\tc\n\t- d\n- e").Must().Be("- a\n\t- ‸b\n\n\t\tc\n\t\t- d\n- e");
   [XF] public void further_in_makes_an_item_the_next_of_the_list_there() => Indent("- a\n\t- b\n- ‸c").Must().Be("- a\n\t- b\n\t- ‸c");
   [XF] public void further_in_makes_a_numbered_item_the_first_of_a_list_there() => Indent("1. a\n2. ‸b\n\t- c").Must().Be("1. a\n\t1. ‸b\n\t\t- c");
   [XF] public void further_in_beside_an_item_with_spaces_writes_spaces_before_it_and_leaves_the_tab_of_the_next() => Indent("- a\n  - b\n- ‸c\n\t- d").Must().Be("- a\n  - b\n  - ‸c\n\t  - d");
   [XF] public void further_out_leaves_the_items_after_it_in_it() => Outdent("- a\n\t- b\n\t- ‸c\n\t- d").Must().Be("- a\n\t- b\n- ‸c\n\t- d");
   [XF] public void further_out_takes_the_code_in_the_item_along() => Outdent("- a\n\t- ‸b\n\n\t\t```\n\t\tc\n\t\t\td\n\t\t```").Must().Be("- a\n- ‸b\n\n\t```\n\tc\n\t\td\n\t```");
   [XF] public void further_in_and_out_again_are_what_they_were() => Of("- a\n- ‸b\n\t- c\n\t\t- d", it => it.Indent(), it => it.Outdent()).Must().Be("- a\n- ‸b\n\t- c\n\t\t- d");
   [XF] public void into_the_text_before_them_leave_the_list_in_them_where_it_is() => Of("- a\n\t- b\n\t- ‸c\n\t\t- d", it => it.DeleteCharacterBefore()).Must().Be("- a\n\t- b‸c\n\t\t- d");

   public class into_a_list_of_another_kind : whose_items_are_moved
   {
      [XF] public void with_numbers_numbers_all_of_their_list() => Of("- a\n\t- ‸b\n\t- c", it => it.ToggleList(ListKind.Numbered)).Must().Be("- a\n\t1. ‸b\n\t2. c");
      [XF] public void with_numbers_leaves_what_is_in_them_in_them() => Of("- a\n\t- b‸\n\n\t\tc\n\t\t- d", it => it.ToggleList(ListKind.Numbered)).Must().Be("- a\n\t1. b‸\n\n\t\tc\n\t\t- d");
      [XF] public void with_bullets_makes_an_item_of_a_paragraph_in_an_item() => Of("- a\n\n\t‸b", it => it.ToggleList(ListKind.Bulleted)).Must().Be("- a\n\t- ‸b");
      [XF] public void of_tasks_gives_an_item_a_box() => Of("- a\n\t- ‸b\n\t- c", it => it.ToggleTaskList()).Must().Be("- a\n\t- [ ] ‸b\n\t- c");
   }
}
