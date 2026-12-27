using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class in_which_text_is_deleted
{
   static string Before(string markdown) => Of(markdown, it => it.DeleteCharacterBefore());
   static string WordBefore(string markdown) => Of(markdown, it => it.DeleteWordBefore());
   static string After(string markdown) => Of(markdown, it => it.DeleteCharacterAfter());

   [XF] public void before_all_of_its_text_loses_its_box() => Before("- [ ] ‸a").Must().Be("- ‸a");
   [XF] public void before_all_of_its_text_by_the_word_loses_its_box() => WordBefore("- [x] ‸a").Must().Be("- ‸a");
   [XF] public void before_a_first_line_that_is_empty_loses_its_box_and_has_the_caret_on_the_next() => Before("- [ ] ‸\n  a").Must().Be("- \n  ‸a");
   [XF] public void and_that_is_empty_loses_its_box() => Before("- [ ] a\n- [ ] ‸").Must().Be("- [ ] a\n- ‸");
   [XF] public void twice_before_all_of_its_text_leaves_its_list() => Of("- [ ] ‸a", it => it.DeleteCharacterBefore(), it => it.DeleteCharacterBefore()).Must().Be("‸a");
   [XF] public void and_that_has_a_single_character_becomes_empty() => Before("- [ ] a‸").Must().Be("- [ ] ‸");
   [XF] public void with_no_text_left_can_be_written_in() => Of("- [x] a‸", it => it.DeleteCharacterBefore(), Type("b")).Must().Be("- [x] b‸");
   [XF] public void after_the_item_before_it_joins_that() => After("- a‸\n- [ ] b").Must().Be("- a‸b");
   [XF] public void after_another_task_joins_that_as_it_is() => After("- [ ] a‸\n- [x] b").Must().Be("- [ ] a‸b");
   [XF] public void and_that_is_empty_after_another_goes_away() => After("- [ ] a‸\n- [x] ").Must().Be("- [ ] a‸");
   [XF] public void and_that_is_selected_with_a_part_of_another_joins_that() => Before("- [x] a⟦b\n- [ ] c⟧d").Must().Be("- [x] a‸d");
   [XF] public void and_that_is_all_there_is_leaves_nothing() => Before("⟦- [ ] a\n- [x] b⟧").Must().Be("‸");

   [XF] public void is_not_made_of_text_by_deleting_what_is_in_its_brackets() => Before("- [x5‸] a").Must().Be(@"- \[x‸] a");
   [XF] public void is_not_made_of_text_by_deleting_what_is_after_its_brackets() => Before("- [x]5‸ a").Must().Be(@"- \[x]‸ a");
   [XF] public void and_whose_box_is_deleted_gets_it_back_when_that_is_undone() => Of("- [x] ‸a", it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Be("- [x] ‸a");
}
