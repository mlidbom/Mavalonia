using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Specifications.Rendering;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Markdown shows no white space at the start of a line, nor at either end of a cell, so the space beside a word there is easily lost.</summary>
public class Typing_over_a_word
{
   static string TypeOver(string markdown) => Of(markdown, Type("Xy"));

   [XF] public void at_the_start_of_a_paragraph_keeps_the_space_after_it() => TypeOver("# Delegating\n\n⟦Here⟧ the delegator").Must().Be("# Delegating\n\nXy‸ the delegator");
   [XF] public void with_a_space_over_all_of_a_paragraph_right_before_a_heading_leaves_the_caret_in_an_empty_paragraph() => Of("⟦**Here**⟧\n# a", Type(" ")).Must().Be(" ‸\n\n# a");
   [XF] public void with_a_space_over_all_of_a_line_between_two_leaves_the_caret_on_that_line() => Of("a\n⟦Here⟧\nb", Type(" x")).Must().Be("a\nx‸\\\nb");
   [XF] public void later_in_a_paragraph_keeps_the_spaces_around_it() => TypeOver("briefs an ⟦aigent⟧ here").Must().Be("briefs an Xy‸ here");
   [XF] public void at_the_start_of_a_heading_keeps_the_space_after_it() => TypeOver("# ⟦Here⟧ the").Must().Be("# Xy‸ the");
   [XF] public void at_the_end_of_a_heading_with_marks_after_it_keeps_the_spaces_around_it() => TypeOver("# the ⟦Here⟧ ##").Must().Be("# the Xy‸ ##");
   [XF] public void at_the_start_of_a_list_item_keeps_the_space_after_it() => TypeOver("- a\n- ⟦Here⟧ the").Must().Be("- a\n- Xy‸ the");
   [XF] public void at_the_start_of_a_quote_keeps_the_space_after_it() => TypeOver("> ⟦Here⟧ the").Must().Be("> Xy‸ the");
   [XF] public void at_the_start_of_a_line_of_a_paragraph_keeps_the_space_after_it() => TypeOver("a\n⟦Here⟧ the").Must().Be("a\nXy‸ the");
   [XF] public void after_a_line_break_with_a_backslash_keeps_the_space_after_it() => TypeOver("a\\\n⟦Here⟧ the").Must().Be("a\\\nXy‸ the");
   [XF] public void that_is_all_of_a_line_of_a_paragraph_leaves_it_a_line_of_that_paragraph() => TypeOver("a\n⟦Here⟧\nb").Must().Be("a\nXy‸\nb");
   [XF] public void at_the_start_of_a_cell_keeps_the_space_after_it() => TypeOver("| ⟦Here⟧ the |\n|---|").Must().Be("| Xy‸ the |\n|---|");
   [XF] public void at_the_end_of_a_cell_keeps_the_space_before_it() => TypeOver("| the ⟦Here⟧ |\n|---|").Must().Be("| the Xy‸ |\n|---|");
   [XF] public void at_the_start_of_code_keeps_the_space_after_it() => TypeOver("```\n⟦Here⟧ the\n```").Must().Be("```\nXy‸ the\n```");
   [XF] public void keeps_all_of_several_spaces_after_it() => TypeOver("⟦Here⟧   the").Must().Be("Xy‸   the");

   [XF] public void that_is_bold_keeps_it_bold_and_the_space_after_it() => TypeOver("**⟦Here⟧** the").Must().Be("**Xy‸** the");
   [XF] public void that_is_code_keeps_it_code_and_the_space_after_it() => TypeOver("`⟦Here⟧` the").Must().Be("`Xy‸` the");
   [XF] public void that_is_a_link_keeps_it_a_link_and_the_space_after_it() => TypeOver("[⟦Here⟧](u) the").Must().Be("[Xy‸](u) the");
   [XF] public void that_is_bold_at_the_end_of_a_cell_keeps_it_bold_and_the_space_before_it() => TypeOver("| the **⟦Here⟧** |\n|---|").Must().Be("| the **Xy‸** |\n|---|");
   [XF] public void that_starts_bold_text_keeps_all_of_that_bold() => TypeOver("**⟦Here⟧ the** b").Must().Be("**Xy‸ the** b");

   [XF] public void and_on_into_the_next_paragraph_keeps_the_space_after_it() => TypeOver("⟦Here\n\nc⟧ d").Must().Be("Xy‸ d");
   [XF] public void and_on_into_the_next_cell_keeps_the_space_before_it() => TypeOver("| a ⟦b | c⟧ d |\n|---|---|").Must().Be("| a Xy‸ |  d |\n|---|---|");
   [XF] public void and_on_into_code_keeps_the_space_before_it() => TypeOver("| a ⟦b |\n|---|\n\n```\nc⟧ d\n```").Must().Be("| a Xy‸ |\n|---|\n\n```\n d\n```");

   [XF] public void is_undone_at_once() => Of("a\n\n⟦Here⟧ the", Type("Xy"), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "a\n\nHere the");
   [XF] public void with_a_space_leaves_the_caret_at_the_start_of_the_text_that_is_left() => Of("a\n\n⟦Here⟧ the", Type(" ")).Must().Be("a\n\n  ‸the");
   [XF] public void with_a_space_on_a_later_line_leaves_the_caret_at_the_start_of_that_line() => Of("a\n⟦Here⟧ the", Type(" ")).Must().Be("a\n  ‸the");

   ///<summary>The space that is there already doesn't make a list item of a dash, or a heading of a number sign. A space that is typed does.</summary>
   public class with_what_may_become_markup : Typing_over_a_word
   {
      static IReadOnlyList<string> Blocks(string typed, string over)
      {
         using var editor = EditorOf(over);
         Type(typed)(editor);
         return editor.Rendered.Described;
      }

      static IReadOnlyList<string> BlocksAfterTypingOverTheFirstWord(string typed) => Blocks(typed, over: "a\n\n⟦Here⟧ the");

      [XF] public void such_as_a_dash_shows_the_dash() => BlocksAfterTypingOverTheFirstWord("-").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"- the\""]);
      [XF] public void such_as_a_dash_and_a_digit_shows_them() => Of("⟦Here⟧ the", Type("-5")).Must().Be("-5‸ the");
      [XF] public void such_as_a_number_sign_and_a_digit_shows_them() => Of("⟦Here⟧ the", Type("#5")).Must().Be("#5‸ the");
      [XF] public void such_as_a_dash_and_a_digit_that_is_deleted_and_typed_anew_shows_them() => Of("a\n\n⟦Here⟧ the", Type("-5"), it => it.DeleteCharacterBefore(), Type("4")).Must().Be("a\n\n-4‸ the");
      [XF] public void such_as_two_number_signs_and_a_digit_shows_them() => Of("⟦Here⟧ the", Type("##5")).Must().Be("##5‸ the");
      [XF] public void such_as_a_number_with_a_decimal_shows_it() => Of("⟦Here⟧ the", Type("1.5")).Must().Be("1.5‸ the");
      [XF] public void such_as_a_dash_and_a_digit_on_a_later_line_shows_them() => Of("a\n⟦Here⟧ the", Type("-5")).Must().Be("a\n-5‸ the");
      [XF] public void such_as_a_dash_and_a_digit_in_a_quote_shows_them() => Of("> ⟦Here⟧ the", Type("-5")).Must().Be("> -5‸ the");
      [XF] public void such_as_a_number_sign_and_a_digit_over_a_line_that_ends_in_spaces_shows_them() => Of("a\\\n⟦Here⟧  \nb", Type("#5")).Must().Be("a\\\n#5‸  \nb");
      [XF] public void such_as_a_dash_and_a_digit_over_a_line_of_a_paragraph_shows_them() => Of("a\n⟦Here⟧\nb", Type("-5")).Must().Be("a\n-5‸\nb");
      [XF] public void such_as_a_number_sign_and_a_digit_over_the_first_line_of_a_paragraph_shows_them() => Of("a\n\n⟦Here⟧\nb", Type("#5")).Must().Be("a\n\n#5‸\nb");
      [XF] public void such_as_a_dash_in_html_escapes_nothing() => Of("<div>\n⟦Here⟧ the\n</div>", Type("-")).Must().Be("<div>\n-‸ the\n</div>");
      [XF] public void such_as_a_dash_in_a_heading_escapes_nothing() => Of("# ⟦Here⟧ the", Type("-")).Must().Be("# -‸ the");

      [XF] public void such_as_a_dash_and_a_space_makes_a_list_item_of_the_rest() => Of("a\n\n⟦Here⟧ the", Type("- ")).Must().Be("a\n\n- ‸the");
      [XF] public void such_as_a_number_sign_and_a_space_makes_a_heading_of_the_rest() => Of("a\n\n⟦Here⟧ the", Type("# ")).Must().Be("a\n\n# ‸the");
      [XF] public void such_as_two_number_signs_and_a_space_makes_a_heading_of_the_rest() => Of("a\n\n⟦Here⟧ the", Type("## ")).Must().Be("a\n\n## ‸the");
      [XF] public void such_as_a_number_a_dot_and_a_space_makes_a_numbered_list_item_of_the_rest() => Of("a\n\n⟦Here⟧ the", Type("1. ")).Must().Be("a\n\n1. ‸the");
      [XF] public void such_as_a_number_that_starts_no_list_there_a_dot_and_a_space_shows_them() => Blocks("2. ", over: "a\n⟦Here⟧ the").Must().SequenceEqual(["paragraph \"a\n2.  the\""]);
      [XF] public void such_as_a_quote_mark_and_text_makes_a_quote_of_the_rest() => BlocksAfterTypingOverTheFirstWord(">b").Must().SequenceEqual(["paragraph \"a\"", "quote > paragraph \"bthe\""]);

      [XF] public void such_as_text_between_asterisks_makes_it_italic() => Of("⟦Here⟧ the", Type("*b*")).Must().Be("*b*‸ the");
      [XF] public void such_as_text_between_double_asterisks_makes_it_bold() => Of("⟦Here⟧ the", Type("**b**")).Must().Be("**b**‸ the");
      [XF] public void such_as_text_between_backticks_makes_it_code() => Of("⟦Here⟧ the", Type("`b`")).Must().Be("`b`‸ the");
      [XF] public void such_as_an_asterisk_over_a_bold_word_shows_it_in_bold() => Of("a **b ⟦Here⟧** c", Type("*")).Must().Be("a **b \\*‸** c");
   }
}
