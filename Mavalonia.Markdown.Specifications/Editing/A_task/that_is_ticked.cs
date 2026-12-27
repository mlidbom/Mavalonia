using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class that_is_ticked
{
   static void ToggleTheFirst(RenderedEditor editor) => editor.ToggleTask(editor.Rendered.Blocks.OfType<TaskParagraph>().First());
   static string Toggle(string markdown) => Of(markdown, ToggleTheFirst);

   [XF] public void is_written_with_an_x() => Toggle("- [ ] a‸").Must().Be("- [x] a‸");
   [XF] public void again_is_not_ticked_any_more() => Toggle("- [x] a‸").Must().Be("- [ ] a‸");
   [XF] public void again_is_not_ticked_any_more_when_it_was_written_with_a_capital() => Toggle("- [X] a‸").Must().Be("- [ ] a‸");
   [XF] public void keeps_the_spaces_after_its_box() => Toggle("- [ ]   a‸").Must().Be("- [x]   a‸");
   [XF] public void and_has_no_text_stays_empty() => Toggle("- [ ] ‸").Must().Be("- [x] ‸");
   [XF] public void leaves_the_caret_where_it_is() => Toggle("a‸ b\n\n- [ ] c").Must().Be("a‸ b\n\n- [x] c");
   [XF] public void leaves_the_caret_before_its_text() => Toggle("- [ ] ‸a").Must().Be("- [x] ‸a");
   [XF] public void leaves_what_is_selected_selected() => Toggle("- [ ] a\n- [ ] b ⟦c⟧").Must().Be("- [x] a\n- [ ] b ⟦c⟧");
   [XF] public void is_not_ticked_any_more_when_that_is_undone() => Of("- [ ] ‸a", ToggleTheFirst, it => it.Undo()).Must().Be("- [ ] ‸a");
   [XF] public void is_undone_apart_from_what_was_typed_before() => Of("- [ ] ‸", Type("a"), ToggleTheFirst, it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "- [ ] a");
   [XF] public void can_be_written_in_after_that_is_undone() => Of("a‸\n\n- [ ] b", ToggleTheFirst, it => it.Undo(), Type("c")).Must().Be("a\n\n- [ ] c‸b");
}
