using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>To markdown, text after a fence on its line is the language of the code, and isn't shown, and all that follows is code up to another fence.</summary>
public class Typing_a_code_fence
{
   [XF] public void before_text_makes_the_text_code() => Of("‸b c", Type("```")).Must().Be("```\n‸b c\n```");
   [XF] public void before_text_leaves_what_follows_the_paragraph_as_it_is() => Of("‸b\nc\n\nd", Type("```")).Must().Be("```\n‸b\nc\n```\n\nd");
   [XF] public void before_text_right_before_a_heading_leaves_the_heading_as_it_is() => Of("‸b\n# c", Type("```")).Must().Be("```\n‸b\n```\n# c");
   [XF] public void before_a_later_line_leaves_the_lines_before_it_text() => Of("a\n‸b", Type("```")).Must().Be("a\n```\n‸b\n```");
   [XF] public void before_the_last_line_of_bold_text_leaves_the_line_before_it_bold() => Of("**a\n‸b**", Type("```")).Must().Be("**a**\n```\n‸b\n```");
   [XF] public void before_text_in_a_quote_makes_it_code_in_the_quote() => Of("> ‸b\n> c", Type("```")).Must().Be("> ```\n> ‸b\n> c\n> ```");
   [XF] public void before_text_in_a_list_item_makes_it_code_in_the_item() => Of("- ‸b\n- c", Type("```")).Must().Be("- ```\n  ‸b\n  ```\n- c");
   [XF] public void before_text_in_a_list_item_with_a_list_in_it_leaves_that_list_as_it_is() => Of("- ‸b\n  - c", Type("```")).Must().Be("- ```\n  ‸b\n  ```\n  - c");
   [XF] public void before_formatted_text_makes_code_of_what_is_seen_of_it() => Of("‸**b** \\* `c`", Type("```")).Must().Be("```\n‸b * c\n```");
   [XF] public void before_a_line_with_backticks_leaves_it_text() => Of("‸b \\` c", Type("```")).Must().Be("```‸b \\` c");
   [XF] public void before_text_with_a_fence_on_a_later_line_gets_a_longer_one() => Of("‸b\n\\`\\`\\`", Type("```")).Must().Be("````\n‸b\n```\n````");
   [XF] public void before_text_with_windows_line_breaks_adds_more_of_them() => Of("‸b\r\nc", Type("```")).Must().Be("```\r\n‸b\r\nc\r\n```");
   [XF] public void in_a_heading_leaves_it_a_heading_and_what_follows_as_it_is() => Of("# ‸\n\nb", Type("```")).Must().Be("# ```‸\n\nb");
   [XF] public void of_tildes_leaves_what_follows_the_paragraph_as_it_is() => Of("‸\n\nb", Type("~~~")).Must().Be("```\n‸\n```\n\nb");
   [XF] public void and_then_text_writes_that_in_the_code() => Of("‸b", Type("```x")).Must().Be("```\nx‸b\n```");
   [XF] public void before_text_is_undone_at_once() => Of("a\n‸b\n\nc", Type("```"), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "a\nb\n\nc");

   public class in_code
   {
      [XF] public void on_an_empty_last_line_goes_to_a_new_paragraph_after_the_code() => Of("```x\na\n‸\n```\n\nb", Type("```")).Must().Be("```x\na\n```\n\n‸\n\nb");
      [XF] public void on_an_empty_last_line_does_what_the_Enter_key_does_there() => Of("```\na\n‸\n```", Type("```")).Must().Be(Of("```\na\n‸\n```", Type("\n")));
      [XF] public void on_an_empty_last_line_goes_to_the_empty_paragraph_that_is_after_the_code() => Of("```\na\n‸\n```\n\n\nb", Type("```")).Must().Be(Of("```\na\n‸\n```\n\n\nb", Type("\n")));
      [XF] public void on_an_empty_last_line_in_a_list_item_goes_to_a_new_paragraph_in_the_item() => Of("- ```\n  a\n  ‸\n  ```", Type("```")).Must().Be(Of("- ```\n  a\n  ‸\n  ```", Type("\n")));
      [XF] public void that_no_fence_ends_ends_it() => Of("```\na\n‸", Type("```")).Must().Be("```\na\n```\n\n‸");
      [XF] public void that_no_fence_ends_between_two_lines_ends_it_there() => Of("```\na\n‸\nb", Type("```")).Must().Be("```\na\n```‸\nb");
      [XF] public void that_a_fence_of_tildes_ends_goes_to_a_new_paragraph_after_it_too() => Of("~~~\na\n‸\n~~~", Type("```")).Must().Be("~~~\na\n~~~\n\n‸");
      [XF] public void on_an_empty_last_line_is_undone_at_once() => Of("```\na\n‸\n```\n\nb", Type("```"), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "```\na\n\n```\n\nb");

      [XF] public void after_other_code_on_the_last_line_writes_it_there() => Of("```\na\nb‸\n```\n\nc", Type("```")).Must().Be("```\na\nb```‸\n```\n\nc");
      [XF] public void between_two_lines_writes_it_there_and_gets_longer_ones_around_the_code() => Of("```x\na\n‸\nb\n```\n\nc", Type("```")).Must().Be("````x\na\n```‸\nb\n````\n\nc");
      [XF] public void in_an_empty_block_writes_it_there_and_gets_longer_ones_around_it() => Of("```\n‸\n```\n\nb", Type("```")).Must().Be("````\n```‸\n````\n\nb");
      [XF] public void with_a_longer_one_around_it_as_there_are_fences_in_it_writes_it_there() => Of("````\n```\na\n‸\n````\n\nb", Type("```")).Must().Be("````\n```\na\n```‸\n````\n\nb");
      [XF] public void as_long_as_the_longer_ones_around_the_code_makes_those_longer_still() => Of("````\n```\na\n‸\n````\n\nb", Type("````")).Must().Be("`````\n```\na\n````‸\n`````\n\nb");
      [XF] public void in_a_quote_gets_longer_ones_in_the_quote() => Of("> ```\n> a\n> ‸\n> b\n> ```\n\nc", Type("```")).Must().Be("> ````\n> a\n> ```‸\n> b\n> ````\n\nc");
      [XF] public void of_tildes_between_those_of_tildes_makes_them_longer() => Of("~~~\na\n‸\nb\n~~~", Type("~~~")).Must().Be("~~~~\na\n~~~‸\nb\n~~~~");
      [XF] public void by_deleting_what_is_before_it_on_its_line_gets_longer_ones_around_the_code() => Of("```\nx‸```\na\n```\n\nb", it => it.DeleteCharacterBefore()).Must().Be("````\n‸```\na\n````\n\nb");
      [XF] public void that_is_pasted_with_code_in_it_gets_longer_ones_around_all_of_it() => Of("```\na‸\n```\n\nb", it => it.Paste("\n```\nc\n```\nd")).Must().Be("````\na\n```\nc\n```\nd‸\n````\n\nb");
      [XF] public void that_is_pasted_on_an_empty_last_line_is_code() => Of("```\na\n‸\n```\n\nb", it => it.Paste("```")).Must().Be("````\na\n```‸\n````\n\nb");
   }
}
