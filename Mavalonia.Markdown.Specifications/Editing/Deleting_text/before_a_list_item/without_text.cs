using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text.before_a_list_item;

///<summary>With the caret in an empty list item, the Backspace key removes the item.</summary>
public class without_text
{
   static readonly Action<RenderedEditor> DeleteBackwards = it => it.DeleteCharacterBefore();

   static string From(string markdown) => Of(markdown, DeleteBackwards);

   [XF] public void removes_the_item_and_goes_to_the_end_of_the_item_before_it() => From("- a\n- ‸\n- b").Must().Be("- a‸\n- b");
   [XF] public void removes_the_last_item() => From("- a\n- ‸").Must().Be("- a‸");
   [XF] public void removes_the_first_item_of_a_list_in_an_item_and_goes_to_the_end_of_the_text_of_that_item() => From("- a\n\n  - ‸\n  - b").Must().Be("- a‸\n  - b");
   [XF] public void removes_the_only_item_of_a_list_in_an_item() => From("- a\n\n  - ‸\n- b").Must().Be("- a‸\n- b");
   [XF] public void goes_to_the_end_of_a_list_in_the_item_before_it() => From("- a\n  - b\n- ‸").Must().Be("- a\n  - b‸");
   [XF] public void leaves_a_list_in_the_item_in_the_item_before_it() => From("- a\n- ‸\n  - b").Must().Be("- a‸\n  - b");
   [XF] public void moves_a_list_in_the_first_item_of_a_list_out_to_that_list() => From("- a\n\n  - ‸\n    - b\n  - c").Must().Be("- a‸\n  - b\n  - c");
   [XF] public void leaves_an_empty_item_after_it_empty() => From("- a\n\n  - ‸\n  - \n  - b").Must().Be("- a‸\n\n  - \n  - b");
   [XF] public void leaves_an_empty_item_of_a_list_in_the_item_empty() => From("- a\n- ‸\n  - \n  - b").Must().Be("- a‸\n\n  - \n  - b");
   [XF] public void removes_an_item_after_code_and_goes_to_the_end_of_the_code() => From("- ```\n  a\n  ```\n- ‸").Must().Be("- ```\n  a‸\n  ```");
   [XF] public void makes_a_paragraph_of_the_first_item_after_a_paragraph() => From("a\n\n- ‸\n- b").Must().Be("a\n\n‸\n\n- b");
   [XF] public void with_all_text_before_it_deleted_one_character_at_a_time_removes_the_item_and_leaves_the_next_where_it_was() =>
      Of("- parent\n  - ab‸\n  - child2", DeleteBackwards, DeleteBackwards, DeleteBackwards).Must().Be("- parent‸\n  - child2");
}
