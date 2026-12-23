using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class that_is_copied
{
   static string Copied(string markdown, Func<RenderedEditor, string> copy)
   {
      using var editor = EditorOf(markdown);
      return copy(editor);
   }

   static string Markdown(string markdown) => Copied(markdown, it => it.SelectedMarkdown);
   static string Text(string markdown) => Copied(markdown, it => it.SelectedText);

   [XF] public void with_another_has_its_box() => Markdown("- [ ] ⟦a\n- [x] b⟧").Must().Be("- [ ] a\n- [x] b");
   [XF] public void in_a_quote_with_another_has_its_box() => Markdown("> - [ ] ⟦a\n> - [x] b⟧").Must().Be("- [ ] a\n- [x] b");
   [XF] public void with_its_second_paragraph_has_its_box() => Markdown("- [x] ⟦a\n\n  b⟧").Must().Be("- [x] a\n\n  b");
   [XF] public void by_itself_is_its_text() => Markdown("- [ ] ⟦a **b**⟧").Must().Be("a **b**");
   [XF] public void in_part_with_another_has_no_box() => Markdown("- [ ] a⟦b\n- [x] c⟧").Must().Be("- b\n- [x] c");

   [XF] public void as_text_with_another_has_its_box_after_the_bullet() => Text("- [ ] ⟦a\n- [x] b⟧").Must().Be("• ☐ a\n• ☑ b");
   [XF] public void as_text_with_several_lines_has_its_box_on_the_first() => Text("⟦x\n\n- [ ] a\n  b⟧").Must().Be("x\n\n• ☐ a\n  b");
   [XF] public void as_text_in_part_with_another_has_no_box() => Text("- [ ] a⟦b\n- [x] c⟧").Must().Be("b\n• ☑ c");
   [XF] public void as_text_by_itself_is_its_text() => Text("- [ ] ⟦a⟧").Must().Be("a");

   [XF] public void as_rich_text_has_its_box() => Copied("- [ ] ⟦a\n- [x] b⟧", it => it.SelectedHtml).Must().Satisfy(it => it.Split("type=\"checkbox\"").Length == 3 && it.Split("checked=\"checked\"").Length == 2);
}
