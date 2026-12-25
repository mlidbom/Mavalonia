using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Containers;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>It has a line of its own, as any other item without text has, which the caret can be on.</summary>
public class An_empty_list_item_with_a_list_in_it
{
   [XF] public void has_the_caret_after_its_last_letter_is_deleted() => Of("- a\n- b‸\n  - c", it => it.DeleteCharacterBefore()).Must().Be("- a\n- ‸\n  - c");
   [XF] public void gets_the_text_that_is_typed_after_its_last_letter_is_deleted() => Of("- a\n- b‸\n  - c", it => it.DeleteCharacterBefore(), Type("d")).Must().Be("- a\n- d‸\n  - c");
   [XF] public void has_the_caret_moved_down_from_the_item_before_it() => Of("- a‸\n- \n  - c", it => it.Move(CaretMovement.ToTheBlockAfter)).Must().Be("- a\n- ‸\n  - c");
   [XF] public void becomes_an_item_of_a_numbered_list_with_the_others_of_its_list() => Of("- a‸\n- \n  - c", it => it.ToggleList(ListKind.Numbered)).Must().Be("1. a‸\n2. \n   - c");
   [XF] public void goes_into_the_item_before_it_with_the_list_when_it_is_indented() => Of("- a\n- ‸\n  - c", it => it.Indent()).Must().Be("- a\n\n  - ‸\n    - c");

   public class and_no_space_after_its_marker
   {
      [XF] public void gets_one_before_text_that_is_typed_in_it() => Of("- a\n-‸\n  - c", Type("b")).Must().Be("- a\n- b‸\n  - c");
      [XF] public void gets_one_before_text_that_is_pasted_in_it() => Of("- a\n-‸\n  - c", it => it.Paste("b")).Must().Be("- a\n- b‸\n  - c");
      [XF] public void gets_one_before_a_quote_that_is_put_in_it() => Of("- a\n-‸\n  - c", it => it.Quote("b")).Must().Be("- a\n- > b\n\n  ‸\n\n  - c");
   }
}
