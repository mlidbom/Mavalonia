using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering.Blocks;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Pasting
{
   static string Paste(string markdown, string into) => Of(into, it => it.Paste(markdown));

   [XF] public void text_inserts_it() => Paste("x", into: "a‸b").Must().Be("ax‸b");
   [XF] public void text_replaces_what_is_selected() => Paste("x", into: "a⟦b⟧c").Must().Be("ax‸c");
   [XF] public void markdown_formats_it() => Paste("**x**", into: "a ‸b").Must().Be("a **x**‸b");
   [XF] public void several_lines_into_a_quote_puts_them_all_in_the_quote() => Paste("x\ny", into: "> a ‸").Must().Be("> a x\n> y‸");
   [XF] public void several_paragraphs_into_an_empty_paragraph_of_a_quote_puts_them_all_in_the_quote() => Paste("x\n\ny", into: "> a\n>\n> ‸").Must().Be("> a\n>\n> x\n>\n> y‸");
   [XF] public void a_list_into_an_empty_paragraph_adds_the_list() => Paste("- x\n- y", into: "a\n\n‸").Must().Be("a\n\n- x\n- y‸");
   [XF] public void a_list_in_a_list_into_an_empty_paragraph_that_is_further_in_than_it_has_to_be_leaves_it_in_that_list() => Paste("- x\n  - y", into: "- a\n\n    ‸").Must().Be("- a\n\n    - x\n      - y‸");
   [XF] public void a_list_in_a_list_before_a_paragraph_that_is_further_in_than_it_has_to_be_leaves_it_in_that_list() => Paste("- x\n  - y", into: "- a\n\n    ‸b").Must().Be("- a\n\n    - x\n      - y‸\n\n  b");
   [XF] public void a_list_into_a_paragraph_that_is_as_far_in_as_code_would_be_adds_the_list() => Paste("- x\n  - y", into: "a\n\n    ‸b").Must().Be("a\n\n- x\n  - y‸\n\nb");
   [XF] public void a_list_in_the_middle_of_a_paragraph_puts_it_between_the_two_halves() => Paste("- x\n- y", into: "a‸b").Must().Be("a\n\n- x\n- y‸\n\nb");
   [XF] public void a_table_into_a_quote_puts_it_in_the_quote() => Paste("| A |\n|---|\n| 1 |", into: "> a‸").Must().Be("> a\n>\n> | A |\n> |---|\n> | 1 |‸");
   [XF] public void several_lines_into_code_in_a_quote_puts_them_all_in_the_code() => Paste("x\n- y", into: "> ```\n> ‸\n> ```").Must().Be("> ```\n> x\n> - y‸\n> ```");
   [XF] public void several_lines_into_a_cell_puts_them_on_one_line() => Paste("x\ny|z", into: "| ‸ |\n|---|").Must().Be("| x y\\|z‸ |\n|---|");
   [XF] public void blocks_at_the_start_of_a_heading_puts_them_before_it() => Paste("- x", into: "# ‸a").Must().Be("- x‸\n\n# a");
   [XF] public void blocks_in_the_middle_of_bold_text_leaves_both_halves_bold() => Paste("- x", into: "**a‸b**").Must().Be("**a**\n\n- x‸\n\n**b**");

   [XF] public void a_line_with_its_line_break_before_another_line_puts_an_empty_line_between_them() => Paste("x\n", into: "a‸\nb").Must().Be("ax\n‸\\\nb");
   [XF] public void a_windows_line_break_before_another_line_puts_an_empty_line_between_them() => Paste("\r\n", into: "a‸\r\nb").Must().Be("a\r\n‸\\\r\nb");
   [XF] public void a_line_with_its_line_break_at_the_end_of_a_paragraph_adds_a_last_line_to_it() => Paste("x\n", into: "a‸\n\nb").Must().Be("ax\n‸\n\nb");
   [XF] public void a_line_with_its_line_break_at_the_end_of_a_heading_starts_a_paragraph_after_it() => Paste("x\n", into: "# a‸\n\nb").Must().Be("# ax\n\n‸\n\nb");

   [XF] public void text_over_the_first_word_of_a_paragraph_keeps_the_space_after_it() => Paste("Xy", into: "a\n\n⟦Here⟧ the").Must().Be("a\n\nXy‸ the");
   [XF] public void text_over_the_first_word_of_a_heading_keeps_the_space_after_it() => Paste("Xy", into: "# ⟦Here⟧ the").Must().Be("# Xy‸ the");
   [XF] public void text_over_the_first_word_of_a_later_line_keeps_the_space_after_it() => Paste("Xy", into: "a\n⟦Here⟧ the").Must().Be("a\nXy‸ the");
   [XF] public void text_over_the_last_word_of_a_cell_keeps_the_space_before_it() => Paste("Xy", into: "| the ⟦Here⟧ |\n|---|").Must().Be("| the Xy‸ |\n|---|");
   [XF] public void markdown_over_the_first_word_keeps_its_formatting_and_the_space_after_it() => Paste("**Xy**", into: "⟦Here⟧ the").Must().Be("**Xy**‸ the");
   [XF] public void text_over_all_of_a_bold_text_is_not_made_bold() => Paste("Xy", into: "a **⟦b⟧** c").Must().Be("a Xy‸ c");
   [XF] public void text_over_a_bold_first_word_is_not_made_bold_and_keeps_the_space_after_it() => Paste("Xy", into: "**⟦Here⟧** the").Must().Be("Xy‸ the");
   [XF] public void text_over_the_first_word_of_bold_text_leaves_the_rest_of_it_bold() => Paste("Xy", into: "**⟦Here⟧ the** b").Must().Be("Xy‸ **the** b");
   [XF] public void text_over_a_part_of_an_italic_word_in_a_link_leaves_it_one_link() => Paste("Xy", into: "[a *⟦l⟧ink*](u)").Must().Be("[a Xy‸*ink*](u)");
   [XF] public void text_over_the_last_word_of_a_cell_after_code_is_not_code() => Paste("Xy", into: "| `cc` ⟦dd⟧ |\n|---|").Must().Be("| `cc` Xy‸ |\n|---|");
   [XF] public void a_dash_over_the_first_word_shows_the_dash() => Paste("-", into: "⟦Here⟧ the").Must().Be("\\-‸ the");
   [XF] public void a_dash_over_the_first_line_of_a_paragraph_leaves_it_one_paragraph() => Paste("-", into: "⟦Here⟧\nb").Must().Be("\\-‸\nb");
   [XF] public void the_number_of_a_list_item_alone_over_the_first_word_shows_it() => Paste("1.", into: "⟦Here⟧ the").Must().Be("1\\.‸ the");
   [XF] public void a_list_over_the_first_word_puts_it_before_the_rest() => Paste("- x\n- y", into: "⟦Here⟧ the").Must().Be(" - x\n - y‸\n\nthe");

   [XF] public void a_list_over_a_bold_first_word_puts_it_before_the_rest() => Paste("- x\n- y", into: "**⟦Here⟧** the").Must().Be(" - x\n - y‸\n\nthe");

   [XF] public void a_link_after_an_exclamation_mark_leaves_it_a_link() => Paste("[x](y)", into: "a!‸").Must().Be("a\\![x](y)‸");
   [XF] public void a_link_after_an_exclamation_mark_in_code_shows_it_as_it_is_written() => Paste("[x](y)", into: "`a!‸`").Must().Be("`a![x](y)‸`");
   [XF] public void a_link_that_has_to_be_written_otherwise_puts_the_caret_after_it() => Of("a!‸", it => it.Paste("[x](y)"), Type("z")).Must().Be("a\\![x](y)z‸");

   static string WrittenByPasting(string markdown, string into) => WrittenBy(it => it.Paste(markdown), into);

   [XF] public void tells_what_it_wrote() => WrittenByPasting("x", into: "a‸b").Must().Be("a⟦x⟧b");
   [XF] public void tells_what_it_wrote_in_place_of_what_was_selected() => WrittenByPasting("x", into: "a⟦b⟧c").Must().Be("a⟦x⟧c");
   [XF] public void tells_all_that_it_wrote_when_some_of_it_is_the_same_as_what_was_selected() => WrittenByPasting("Image 2", into: "a\n\n⟦Image 1⟧ b").Must().Be("a\n\n⟦Image 2⟧ b");
   [XF] public void tells_all_that_it_wrote_in_code_when_some_of_it_is_the_same_as_what_was_selected() => WrittenByPasting("Image 2", into: "```\n⟦Image 1⟧ b\n```").Must().Be("```\n⟦Image 2⟧ b\n```");
   [XF] public void tells_all_that_it_wrote_in_a_cell_when_some_of_it_is_the_same_as_what_was_selected() => WrittenByPasting("Image 2", into: "| a ⟦Image 1⟧ |\n|---|").Must().Be("| a ⟦Image 2⟧ |\n|---|");
   [XF] public void tells_what_it_wrote_into_a_quote_with_the_marks_of_the_lines_of_the_quote() => WrittenByPasting("x\ny", into: "> a ‸").Must().Be("> a ⟦x\n> y⟧");
   [XF] public void tells_what_it_wrote_with_the_markup_around_it_that_it_wrote_anew() => WrittenByPasting("- x", into: "**a‸b**").Must().Be("**a⟦**\n\n- x\n\n**⟧b**");
   [XF] public void over_a_carriage_return_reports_the_whole_Windows_line_break_before_the_paste() =>
      WrittenByPasting("> x", into: "a‸\rb\r\nc").Must().Be("a⟦\r\n\r\n> x\r\n\r\n⟧b\r\nc");

   [XF] public void anywhere_tells_what_it_wrote_and_leaves_the_markdown_before_and_after_that_as_it_was()
   {
      const string markdown = "# h\n\na **b** c\n\n> q\n\n- i\n- j\n\n```\nc\n```\n\n| A |\n|---|\n| 1 |";
      foreach(var pasted in new[] { "x", "x\ny", "- a\n- b", "**x**" })
         for(var offset = 0; offset <= markdown.Length; offset++)
         {
            using var editor = EditorOf(markdown.Insert(offset, "‸"));
            var written = editor.Paste(pasted);
            var after = editor.Document.Text;
            new { Before = after[..written.Start], After = after[written.End..] }
               .Must().Satisfy(it => markdown.StartsWith(it.Before, StringComparison.Ordinal) && markdown.EndsWith(it.After, StringComparison.Ordinal));
         }
   }

   [XF] public void a_quote_anywhere_in_a_paragraph_or_a_heading_adds_a_quote_with_nothing_else_in_it_and_puts_the_caret_in_it_and_keeps_how_all_other_text_looks()
   {
      foreach(var insertion in InsertionOfAQuote.AtEachOffset(it => it is Paragraph or Heading, it => it.Paste("> " + InsertionOfAQuote.TextOfTheQuote)))
         insertion.Must().Satisfy(it => it.CountOfQuotes == 1 && it.IsTheCaretInTheQuote && it.OtherTextAfterwards == it.OtherTextBefore);
   }
}
