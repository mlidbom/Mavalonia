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
}