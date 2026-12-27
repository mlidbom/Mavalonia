using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering.Texts;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class that_is_typed
{
   static string Typing(string text, string into) => Of(into, Type(text));

   [XF] public void after_a_bullet_is_written_as_typed() => Typing("[ ] a", into: "- ‸").Must().Be("- [ ] a‸");
   [XF] public void ticked_is_written_as_typed() => Typing("[x] a", into: "- ‸").Must().Be("- [x] a‸");
   [XF] public void after_a_number_is_written_as_typed() => Typing("[ ] a", into: "1. ‸").Must().Be("1. [ ] a‸");
   [XF] public void from_its_bullet_on_is_written_as_typed() => Typing("- [ ] a", into: "‸").Must().Be("- [ ] a‸");
   [XF] public void before_the_text_of_a_list_item_makes_a_task_of_it() => Typing("[ ] ", into: "- ‸a").Must().Be("- [ ] ‸a");
   [XF] public void with_the_space_before_the_last_bracket_has_the_caret_before_its_text() => Typing("]", into: "- [ ‸ a").Must().Be("- [ ] ‸a");
   [XF] public void with_the_space_between_the_brackets_last_has_the_caret_before_its_text() => Typing(" ", into: "- [‸] a").Must().Be("- [ ] ‸a");
   [XF] public void with_the_x_last_has_the_caret_before_its_text() => Typing("x", into: "- [‸] a").Must().Be("- [x] ‸a");
   [XF] public void one_after_the_other_is_a_list_of_tasks() => Typing("- [ ] a\nb\n\nc", into: "‸").Must().Be("- [ ] a\n- [ ] b\n\nc‸");

   [XF] public void gets_text_after_its_box() => Typing("b", into: "- [ ] ‸a").Must().Be("- [ ] b‸a");
   [XF] public void and_is_empty_gets_text_after_its_box() => Typing("a b", into: "- [x] ‸").Must().Be("- [x] a b‸");
   [XF] public void gets_text_in_place_of_all_of_its_text() => Typing("b", into: "- [ ] ⟦a⟧").Must().Be("- [ ] b‸");
   [XF] public void gets_what_would_be_another_block_elsewhere_as_text() => Typing("# - a", into: "- [ ] ‸").Must().Be("- [ ] # - a‸");
   [XF] public void gets_a_box_as_text() => Typing("[ ] a", into: "- [ ] ‸").Must().Be("- [ ] [ ] a‸");
   [XF] public void gets_formatted_text() => Of("- [ ] ⟦a⟧ b", it => it.Toggle(TextFormats.Bold)).Must().Be("- [ ] ⟦**a⟧** b");
   [XF] public void gets_a_line_break_in_it() => Of("- [ ] a‸b", it => it.BreakLine()).Must().Be("- [ ] a\\\n  ‸b");
   [XF] public void gets_a_line_break_before_its_text() => Of("- [ ] ‸a", it => it.BreakLine()).Must().Be("- [ ] \\\n  ‸a");

   [XF] public void as_a_link_with_the_label_x_is_a_link() => Typing("[x](y) z", into: "- ‸").Must().Be("- [x](y) z‸");
   [XF] public void after_text_is_text() => Typing(" [ ] b", into: "- a‸").Must().Be("- a [ ] b‸");
   [XF] public void outside_a_list_is_text() => Typing("[ ] a", into: "‸").Must().Be("[ ] a‸");

   [XF] public void is_undone_with_the_rest_of_what_is_typed() => Of("- ‸", Type("[ ] a"), it => it.Undo()).Must().Be("- ‸");
}
