using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Containers;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.A_task;

public class that_is_moved
{
   [XF] public void into_the_item_before_it_stays_a_task() => Of("- [ ] a\n- [x] b‸", it => it.Indent()).Must().Be("- [ ] a\n  - [x] b‸");
   [XF] public void into_the_list_around_its_own_stays_a_task() => Of("- [ ] a\n  - [x] b‸", it => it.Outdent()).Must().Be("- [ ] a\n- [x] b‸");
   [XF] public void out_of_all_lists_loses_its_box() => Of("- [x] a‸", it => it.Outdent()).Must().Be("a‸");
   [XF] public void out_of_its_list_in_a_quote_loses_its_box() => Of("> - [ ] a‸", it => it.Outdent()).Must().Be("> a‸");
   [XF] public void into_a_numbered_list_stays_a_task() => Of("- [ ] a\n- [x] b‸", it => it.ToggleList(ListKind.Numbered)).Must().Be("1. [ ] a\n2. [x] b‸");
   [XF] public void out_of_its_list_by_toggling_that_loses_its_box() => Of("- [ ] ⟦a\n- [x] b⟧", it => it.ToggleList(ListKind.Bulleted)).Must().Be("⟦a\n\nb⟧");

   [XF] public void with_the_caret_has_it_before_its_text_after_the_block_before_it() => Of("a‸\n\n- [ ] b", it => it.Move(CaretMovement.ToTheCharacterAfter)).Must().Be("a\n\n- [ ] ‸b");
   [XF] public void with_the_caret_has_it_in_the_block_before_it_after_the_start_of_its_text() => Of("a\n\n- [ ] ‸b", it => it.Move(CaretMovement.ToTheCharacterBefore)).Must().Be("a‸\n\n- [ ] b");
}
