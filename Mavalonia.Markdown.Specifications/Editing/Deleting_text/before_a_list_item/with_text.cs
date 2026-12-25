using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text.before_a_list_item;

///<summary>With the caret before the text of a list item, the Backspace key takes the item's bullet or number away, and puts the text on the line above.</summary>
public class with_text
{
   static readonly Action<RenderedEditor> DeleteBackwards = it => it.DeleteCharacterBefore();

   static string From(string markdown) => Of(markdown, DeleteBackwards);

   [XF] public void joins_the_text_with_that_of_the_item_before_it() => From("- a\n- ‸b\n- c").Must().Be("- a‸b\n- c");
   [XF] public void joins_the_text_of_the_first_item_of_a_list_in_an_item_with_that_of_the_item() => From("- a\n  - ‸b\n  - c").Must().Be("- a‸b\n  - c");
   [XF] public void joins_the_text_with_that_of_the_last_item_of_a_list_in_the_item_before_it() => From("- a\n  - b\n- ‸c").Must().Be("- a\n  - b‸c");
   [XF] public void joins_the_text_with_an_empty_item_before_it() => From("- a\n- \n- ‸b").Must().Be("- a\n- ‸b");
   [XF] public void joins_the_text_with_an_empty_item_that_its_list_is_in() => From("- a\n- \n  - ‸b").Must().Be("- a\n- ‸b");
   [XF] public void joins_the_text_in_a_quote() => From("> 1. a\n> 2. ‸b\n> 3. c").Must().Be("> 1. a‸b\n> 3. c");
   [XF] public void joins_the_text_of_an_item_after_a_blank_line() => From("- a\n\n- ‸b").Must().Be("- a‸b");
   [XF] public void leaves_a_list_in_the_item_in_the_item_before_it() => From("- a\n- ‸b\n  - c").Must().Be("- a‸b\n  - c");
   [XF] public void moves_a_list_in_the_first_item_of_a_list_out_to_that_list() => From("- a\n  - ‸b\n    - c\n  - d").Must().Be("- a‸b\n  - c\n  - d");
   [XF] public void moves_a_list_that_is_indented_by_four_spaces_out_as_a_list() => From("- a\n    - ‸b\n        - c").Must().Be("- a‸b\n    - c");
   [XF] public void moves_a_list_out_in_line_with_the_next_item_where_that_is_indented_further_than_needed() => From("1. a\n    - ‸b\n      - c\n    - d").Must().Be("1. a‸b\n    - c\n    - d");
   [XF] public void leaves_a_list_in_the_item_beside_the_list_in_the_item_before_it() => From("- a\n  - b\n- ‸c\n    - d").Must().Be("- a\n  - b‸c\n  - d");
   [XF] public void leaves_a_numbered_item_after_it_an_item_as_only_a_1_starts_a_list_right_under_text() => From("1. a\n   1. ‸b\n   2. c").Must().Be("1. a‸b\n\n   2. c");
   [XF] public void leaves_an_empty_item_after_it_empty() => From("- a\n  - ‸b\n  - \n  - c").Must().Be("- a‸b\n\n  - \n  - c");
   [XF] public void makes_a_paragraph_of_an_item_after_code() => From("- ```\n  a\n  ```\n- ‸b").Must().Be("- ```\n  a\n  ```\n\n‸b");
   [XF] public void makes_a_paragraph_in_the_item_that_its_list_is_in_of_an_item_after_code() => From("- a\n\n  ```\n  b\n  ```\n\n  - ‸c").Must().Be("- a\n\n  ```\n  b\n  ```\n\n  ‸c");
   [XF] public void makes_a_paragraph_of_the_first_item_of_a_list_after_one_of_another_kind() => From("- a\n\n1. ‸b\n2. c").Must().Be("- a\n\n‸b\n\n2. c");
   [XF] public void restores_the_text_after_it_was_split_in_two_items() => Of("- a‸b\n  - c", it => it.StartNewBlock(), DeleteBackwards).Must().Be("- a‸b\n  - c");
   [XF] public void does_the_same_as_deleting_forwards_from_the_end_of_the_text_before_it() =>
      Of("- a‸\n  - b\n    - c\n  - d", it => it.DeleteCharacterAfter()).Must().Be(From("- a\n  - ‸b\n    - c\n  - d"));
   [XF] public void is_undone_at_once() => Of("- a\n  - ‸b\n    - c", DeleteBackwards, it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "- a\n  - b\n    - c");
}
