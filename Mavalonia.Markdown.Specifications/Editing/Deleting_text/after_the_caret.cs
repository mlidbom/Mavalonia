using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text;

public class after_the_caret
{
   static string From(string markdown) => Of(markdown, it => it.DeleteCharacterAfter());

   [XF] public void deletes_the_character_after_it() => From("a‸bc").Must().Be("a‸c");
   [XF] public void deletes_an_emoji_of_several_chars_as_one() => From("a‸👩‍👩‍👧b").Must().Be("a‸b");
   [XF] public void joins_two_paragraphs() => From("a‸\n\nb").Must().Be("a‸b");
   [XF] public void joins_an_item_of_a_list_with_the_next() => From("- a‸\n- b").Must().Be("- a‸b");
   [XF] public void deletes_an_empty_paragraph() => From("a‸\n\n").Must().Be("a‸");
   [XF] public void deletes_the_last_character_of_a_line_between_two_and_leaves_it_an_empty_line() => From("a\n‸x\nb").Must().Be("a\n‸\\\nb");
   [XF] public void deletes_an_empty_list_item_after_an_empty_paragraph_and_leaves_the_paragraph() => From("a\n\n‸\n\n- \n- b").Must().Be("a\n\n‸\n\n- b");
   [XF] public void deletes_an_empty_list_item_with_a_list_in_it_and_leaves_that_list_in_the_item_before() => From("- a‸\n- \n  - b").Must().Be("- a‸\n  - b");
   [XF] public void at_a_thematic_break_before_an_empty_paragraph_deletes_the_paragraph() => From("a\n\n---‸\n\n").Must().Be("a\n\n---‸");
   [XF] public void at_a_thematic_break_after_a_list_leaves_an_indented_list_after_it_a_list_of_its_own() => From("- a\n\n---‸\n\n  1. b\n     - c").Must().Be("- a\n\n1. ‸b\n   - c");
   [XF] public void at_a_thematic_break_after_a_list_leaves_indented_code_blocks_after_it_out_of_the_list() => From("- a\n\n---‸\n\n  ```\n  b\n  ```").Must().Be("- a\n\n```\n‸b\n```");
   [XF] public void at_a_thematic_break_before_a_paragraph_deletes_the_thematic_break() => From("a\n\n---‸\n\nb").Must().Be("a\n\n‸b");
   [XF] public void at_the_end_of_the_document_changes_nothing() => From("a‸").Must().Be("a‸");
}
