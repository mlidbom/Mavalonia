using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Breaking_the_line
{
   static string BreakingTheLine(string markdown) => Of(markdown, it => it.BreakLine());

   [XF] public void adds_a_line_break_to_a_paragraph() => BreakingTheLine("a‸b").Must().Be("a\\\n‸b");
   [XF] public void adds_a_line_break_at_the_end_of_a_paragraph() => BreakingTheLine("a‸").Must().Be("a\n‸");
   [XF] public void adds_a_line_break_inside_bold_text() => BreakingTheLine("**a‸b**").Must().Be("**a\\\n‸b**");
   [XF] public void adds_a_line_break_in_a_list_item() => BreakingTheLine("- a‸").Must().Be("- a\n  ‸");
   [XF] public void adds_a_line_break_in_a_list_item_with_spaces_and_a_tab_after_its_marker() => BreakingTheLine("-  \ta‸").Must().Be("-  \ta\n    ‸");
   [XF] public void adds_a_line_break_in_a_quote() => BreakingTheLine("> a‸").Must().Be("> a\n> ‸");
   [XF] public void adds_a_line_break_to_code() => BreakingTheLine("```\na‸\n```").Must().Be("```\na\n‸\n```");

   [XF] public void before_another_line_puts_an_empty_line_between_them() => BreakingTheLine("a‸\nb").Must().Be("a\\\n‸\\\nb");
   [XF] public void on_an_empty_line_adds_another() => BreakingTheLine("a\n‸\\\nb").Must().Be("a\n\\\n‸\\\nb");
   [XF] public void at_the_start_of_a_line_puts_an_empty_line_before_it() => BreakingTheLine("a\n‸b").Must().Be("a\n\\\n‸b");
   [XF] public void at_the_start_of_a_paragraph_puts_an_empty_line_before_its_text() => BreakingTheLine("a\n\n‸b").Must().Be("a\n\n\\\n‸b");
   [XF] public void before_another_line_of_a_quote_puts_an_empty_line_between_them() => BreakingTheLine("> a‸\n> b").Must().Be("> a\\\n> ‸\\\n> b");
   [XF] public void before_another_line_of_a_list_item_puts_an_empty_line_between_them() => BreakingTheLine("- a‸\n  b").Must().Be("- a\\\n  ‸\\\n  b");
   [XF] public void before_another_line_of_bold_text_leaves_both_bold() => BreakingTheLine("**a‸\nb**").Must().Be("**a\\\n‸\\\nb**");
   [XF] public void before_a_line_break_written_as_spaces_puts_an_empty_line_there() => BreakingTheLine("a‸  \nb").Must().Be("a\\\n‸\\\nb");
   [XF] public void before_another_line_with_windows_line_breaks_adds_one_of_them() => BreakingTheLine("a‸\r\nb").Must().Be("a\\\r\n‸\\\r\nb");
   [XF] public void at_the_end_of_a_paragraph_before_another_adds_a_last_line_to_the_first() => BreakingTheLine("a‸\n\nb").Must().Be("a\n‸\n\nb");
   [XF] public void at_the_end_of_a_paragraph_before_a_list_adds_a_last_line_to_it() => BreakingTheLine("a‸\n- b").Must().Be("a\n‸\n\n- b");
   [XF] public void at_the_end_of_a_paragraph_before_a_heading_adds_a_last_line_to_it() => BreakingTheLine("a‸\n# b").Must().Be("a\n‸\n\n# b");
   [XF] public void at_the_end_of_a_list_item_before_the_next_adds_a_last_line_to_it() => BreakingTheLine("- a‸\n- b").Must().Be("- a\n  ‸\n\n- b");
   [XF] public void on_the_empty_last_line_of_a_paragraph_starts_another() => BreakingTheLine("a\n‸").Must().Be("a\n\n‸");
   [XF] public void before_a_space_puts_the_caret_at_the_start_of_the_text_on_the_line() => BreakingTheLine("a‸ b").Must().Be("a\\\n ‸b");
   [XF] public void in_code_in_a_line_of_text_ends_the_code_before_it_and_starts_it_again_after() => BreakingTheLine("`a‸b`").Must().Be("`a`\\\n‸`b`");
   [XF] public void after_a_backslash_leaves_the_backslash_shown() => BreakingTheLine("a\\‸b").Must().Be("a\\\\\\\n‸b");
   [XF] public void after_what_would_be_the_number_of_a_list_item_leaves_it_text() => BreakingTheLine("1.‸b").Must().Be("1\\.\\\n‸b");

   [XF] public void starts_a_new_block_in_a_heading() => BreakingTheLine("# a‸").Must().Be("# a\n\n‸");
   [XF] public void changes_nothing_in_a_cell() => BreakingTheLine("| A‸ |\n|---|").Must().Be("| A‸ |\n|---|");

   ///<summary>What is typed after breaking the line.</summary>
   public class followed_by_typing
   {
      static string BreakingTheLineAndTyping(string markdown) => Of(markdown, it => it.BreakLine(), Type("x"));

      [XF] public void before_another_line_writes_on_a_line_between_them() => BreakingTheLineAndTyping("a‸\nb").Must().Be("a\\\nx‸\\\nb");
      [XF] public void at_the_end_of_a_paragraph_before_another_writes_on_the_next_line_of_the_first() => BreakingTheLineAndTyping("a‸\n\nb").Must().Be("a\\\nx‸\n\nb");
      [XF] public void at_the_end_of_a_list_item_before_the_next_writes_on_the_next_line_of_the_first() => BreakingTheLineAndTyping("- a‸\n- b").Must().Be("- a\\\n  x‸\n\n- b");
   }

   [XF] public void and_deleting_the_line_break_leaves_the_lines_as_they_were() => Of("a‸\nb", it => it.BreakLine(), it => it.DeleteCharacterBefore()).Must().Be("a‸\\\nb");
}