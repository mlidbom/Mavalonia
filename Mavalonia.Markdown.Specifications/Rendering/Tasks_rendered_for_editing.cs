using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Specifications.Rendering;

public class Tasks_rendered_for_editing
{
   static IReadOnlyList<string> BlocksOf(string markdown) => RenderedMarkdown.Of(markdown).Described;
   static string TextOf(string markdown) => RenderedMarkdown.Of(markdown).Blocks.Single().Text.DescribedWithFormatting;

   [XF] public void have_a_box_that_is_not_in_their_text() => BlocksOf("- [ ] a\n- [x] b\n- [X] c").Must().SequenceEqual(["• > task \"a\"", "• > ticked task \"b\"", "• > ticked task \"c\""]);
   [XF] public void may_be_in_a_numbered_list() => BlocksOf("1. [ ] a").Must().SequenceEqual(["1. > task \"a\""]);
   [XF] public void may_be_in_a_quote() => BlocksOf("> - [x] a").Must().SequenceEqual(["quote > • > ticked task \"a\""]);
   [XF] public void may_be_in_a_list_in_a_list() => BlocksOf("- [ ] a\n  - [x] b").Must().SequenceEqual(["• > task \"a\"", "• > • > ticked task \"b\""]);
   [XF] public void may_have_no_text() => BlocksOf("- [ ] a\n- [ ] ").Must().SequenceEqual(["• > task \"a\"", "• > task \"\""]);
   [XF] public void may_have_several_lines() => BlocksOf("- [ ] a\n  b").Must().SequenceEqual(["• > task \"a\nb\""]);
   [XF] public void may_have_a_second_paragraph_which_is_no_task() => BlocksOf("- [ ] a\n\n  [ ] b").Must().SequenceEqual(["• > task \"a\"", "• > paragraph \"[ ] b\""]);
   [XF] public void show_none_of_the_spaces_after_their_box() => BlocksOf("- [ ]   a\n- [ ]\tb").Must().SequenceEqual(["• > task \"a\"", "• > task \"b\""]);
   [XF] public void show_the_spaces_that_are_typed_after_their_text() => BlocksOf("- [ ] a ").Must().SequenceEqual(["• > task \"a \""]);
   [XF] public void show_the_line_break_that_is_typed_after_their_text() => BlocksOf("- [x] a\n").Must().SequenceEqual(["• > ticked task \"a\n\""]);
   [XF] public void show_their_text_with_its_formatting() => TextOf("- [ ] **a** [b](c)").Must().Be("[Bold: a] [link to c: b]");
   [XF] public void are_tasks_also_when_a_link_has_the_same_label() => BlocksOf("- [x] a\n\n[x]: /b")[0].Must().Be("• > ticked task \"a\"");

   [XF] public void need_a_space_after_their_box_as_a_list_item_does_after_its_bullet() => BlocksOf("- [ ]\n- [x]a").Must().SequenceEqual(["• > paragraph \"[ ]\"", "• > paragraph \"[x]a\""]);
   [XF] public void are_only_in_lists() => BlocksOf("[ ] a\n\n> [x] b").Must().SequenceEqual(["paragraph \"[ ] a\"", "quote > paragraph \"[x] b\""]);
   [XF] public void have_their_box_before_all_of_their_text() => BlocksOf("- a [x] b\n- c\n  [ ] d\n- **[ ] e**").Must().SequenceEqual(["• > paragraph \"a [x] b\"", "• > paragraph \"c\n[ ] d\"", "• > paragraph \"[ ] e\""]);
   [XF] public void are_none_when_the_box_is_escaped() => BlocksOf("- \\[ ] a").Must().SequenceEqual(["• > paragraph \"[ ] a\""]);
   [XF] public void are_no_headings() => BlocksOf("- # [ ] a").Must().SequenceEqual(["• > heading 1 \"[ ] a\""]);
   [XF] public void are_no_tables() => BlocksOf("- [ ] a | b\n  ---|---").Must().SequenceEqual(["• > header 0,0 \"[ ] a\"", "• > header 0,1 \"b\""]);
   [XF] public void are_no_links_with_the_label_x() => TextOf("- [x](a) b").Must().Be("[link to a: x] b");
}
