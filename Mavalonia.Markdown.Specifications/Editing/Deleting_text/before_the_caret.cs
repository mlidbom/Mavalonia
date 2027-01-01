using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text;

public class before_the_caret
{
   static string From(string markdown) => Of(markdown, it => it.DeleteCharacterBefore());

   [XF] public void deletes_the_character_before_it() => From("ab‸c").Must().Be("a‸c");
   [XF] public void deletes_a_character_of_bold_text() => From("**ab‸c**").Must().Be("**a‸c**");
   [XF] public void deletes_the_markup_with_the_last_character_of_bold_text() => From("a **b‸** c").Must().Be("a ‸ c");
   [XF] public void deletes_the_markup_with_the_last_character_of_bold_text_before_a_space_at_the_start() => From("**a‸** b").Must().Be(" ‸b");
   [XF] public void that_leaves_a_space_at_the_start_of_a_paragraph_puts_the_caret_in_that_paragraph() => From("a\n\nb‸ c").Must().Be("a\n\n ‸c");
   [XF] public void after_a_space_typed_at_the_end_of_a_line_before_two_spaces_deletes_that_space() => Of("a‸  \nb", Type(" "), it => it.DeleteCharacterBefore()).Must().Be("a‸  \nb");
   [XF] public void that_leaves_a_dash_before_a_space_leaves_it_text() => From("a\n\n-5‸ b").Must().Be("a\n\n\\-‸ b");
   [XF] public void that_leaves_a_number_sign_before_a_space_leaves_it_text() => From("#5‸ b").Must().Be("\\#‸ b");
   [XF] public void that_leaves_the_number_of_a_list_item_before_a_space_leaves_it_text() => From("1.5‸ b").Must().Be("1\\.‸ b");
   [XF] public void that_leaves_a_dash_before_a_space_in_a_heading_escapes_nothing() => From("# -5‸ b").Must().Be("# -‸ b");
   [XF] public void that_leaves_an_exclamation_mark_before_a_link_leaves_it_a_link() => From("!a‸[b](c)").Must().Be("\\!‸[b](c)");
   [XF] public void that_leaves_a_backslash_before_a_link_leaves_it_a_link() => From("\\a‸[b](c)").Must().Be("\\\\‸[b](c)");
   [XF] public void leaves_the_rest_bold_when_it_ends_with_a_space() => From("**a b‸**").Must().Be("**a** ‸");
   [XF] public void deletes_an_emoji_of_several_chars_as_one() => From("a👩‍👩‍👧‸b").Must().Be("a‸b");
   [XF] public void deletes_an_entity_as_one() => From("a&amp;‸b").Must().Be("a‸b");
   [XF] public void deletes_an_escaped_character_with_its_backslash() => From(@"a\*‸b").Must().Be("a‸b");
   [XF] public void deletes_the_character_between_a_backslash_and_a_line_break_and_leaves_the_backslash_shown() => From("a\\x‸\nb").Must().Be("a\\\\‸\nb");
   [XF] public void deletes_a_line_break() => From("a\n‸b").Must().Be("a‸b");
   [XF] public void deletes_a_line_break_in_a_quote_with_the_quote_mark_after_it() => From("> a\n> ‸b").Must().Be("> a‸b");
   [XF] public void at_the_start_of_a_quote_takes_the_text_out_of_it_with_code_that_goes_on_to_the_next_line() => From("> ‸`a\n> b` c").Must().Be("‸`a\nb` c");
   [XF] public void at_the_start_of_the_document_changes_nothing() => From("‸a").Must().Be("‸a");

   [XF] public void deletes_the_last_character_of_a_line_between_two_and_leaves_it_an_empty_line() => From("a\nx‸\nb").Must().Be("a\n‸\\\nb");
   [XF] public void deletes_the_last_character_of_a_first_line_and_leaves_it_an_empty_line() => From("x‸\nb").Must().Be("‸\\\nb");
   [XF] public void deletes_the_last_character_of_a_last_line_before_another_paragraph_and_leaves_it_an_empty_line() => From("a\nx‸\n\nb").Must().Be("a\n‸\n\nb");
   [XF] public void deletes_the_last_character_of_a_last_line_before_the_next_list_item_and_leaves_it_an_empty_line() => From("- a\n  x‸\n- b").Must().Be("- a\n  ‸\n\n- b");
   [XF] public void deletes_the_last_character_after_an_empty_line_and_leaves_an_empty_paragraph() => From("a\n\\\nx‸").Must().Be("a\n\n‸");
   [XF] public void deletes_the_last_character_of_a_paragraph_right_after_a_heading_and_leaves_it_an_empty_paragraph() => From("# a\nx‸\n\nb").Must().Be("# a\n\n‸\n\nb");
   [XF] public void deletes_the_last_character_of_a_bold_paragraph_right_before_a_heading_and_leaves_it_an_empty_paragraph() => From("**x‸**\n# b").Must().Be("‸\n\n# b");
   [XF] public void deletes_an_empty_line_inside_a_paragraph() => From("a\n\\\n‸b").Must().Be("a\n‸b");
   [XF] public void deletes_the_empty_last_line_of_a_paragraph() => From("a\n‸\n\nb").Must().Be("a‸\n\nb");

   [XF] public void leaves_a_list_item_that_becomes_empty_a_list_item() => From("- a\n- b‸").Must().Be("- a\n- ‸");
   [XF] public void leaves_the_item_of_a_list_in_a_list_that_becomes_empty_a_list_item() => From("- a\n  - b‸").Must().Be("- a\n\n  - ‸");
   [XF] public void joins_two_paragraphs() => From("a\n\n‸b").Must().Be("a‸b");
   [XF] public void joins_two_bold_paragraphs_as_bold_text() => From("**a**\n\n‸**b**").Must().Be("**a‸b**");
   [XF] public void joins_two_paragraphs_of_a_quote() => From("> a\n>\n> ‸b").Must().Be("> a‸b");
   [XF] public void deletes_an_empty_paragraph() => From("a\n\n‸").Must().Be("a‸");
   [XF] public void deletes_an_empty_paragraph_between_two() => From("a\n\n‸\n\nb").Must().Be("a‸\n\nb");
   [XF] public void deletes_an_empty_paragraph_before_a_heading() => From("a\n\n\n\n# ‸b").Must().Be("a\n\n\n\n‸b");
   [XF] public void deletes_an_empty_paragraph_before_a_paragraph() => From("a\n\n\n\n‸b").Must().Be("a\n\n‸b");
   [XF] public void makes_an_empty_heading_right_before_a_paragraph_an_empty_paragraph() => From("# ‸\na").Must().Be("‸\n\na");
   [XF] public void makes_a_heading_a_paragraph() => From("# ‸a").Must().Be("‸a");
   [XF] public void deletes_a_thematic_break() => From("a\n\n---\n\n‸b").Must().Be("a\n\n‸b");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_deletes_that_and_leaves_the_paragraph() => From("a\n\n---\n\n‸").Must().Be("a\n\n‸");
   [XF] public void in_an_empty_paragraph_between_a_thematic_break_and_a_paragraph_deletes_the_thematic_break() => From("a\n\n---\n\n‸\n\nb").Must().Be("a\n\n‸\n\nb");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_that_the_document_starts_with_leaves_the_paragraph_alone() => From("---\n\n‸").Must().Be("‸");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_of_asterisks_deletes_that_too() => From("a\n\n***\n\n‸").Must().Be("a\n\n‸");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_of_underscores_deletes_that_too() => From("a\n\n_ _ _\n\n‸").Must().Be("a\n\n‸");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_right_after_a_heading_leaves_the_paragraph() => From("# a\n---\n\n‸").Must().Be("# a\n\n‸");
   [XF] public void in_an_empty_paragraph_after_two_thematic_breaks_deletes_the_last_of_them() => From("***\n\n---\n\n‸").Must().Be("***\n\n‸");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_in_a_quote_leaves_the_paragraph_in_the_quote() => From("> ---\n>\n> ‸").Must().Be("> ‸");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_in_a_list_item_leaves_the_paragraph_in_the_item() => From("- a\n\n  ---\n\n  ‸").Must().Be("- a\n\n  ‸");
   [XF] public void in_an_empty_paragraph_after_a_thematic_break_that_a_list_item_starts_with_leaves_the_paragraph_in_the_item() => From("* a\n* ---\n\n  ‸").Must().Be("* a\n* ‸");
   [XF] public void deletes_a_thematic_break_after_a_list_and_leaves_an_indented_paragraph_after_it_out_of_the_list() => From("- a\n- ---\n\n  ‸b").Must().Be("- a\n\n‸b");
   [XF] public void deletes_a_thematic_break_after_a_list_and_leaves_all_paragraphs_after_it_out_of_the_list() => From("- a\n\n---\n\n  ‸b\n\n  c").Must().Be("- a\n\n‸b\n\n  c");
   [XF] public void deletes_a_thematic_break_after_a_list_and_leaves_all_lines_of_the_paragraph_after_it_out_of_the_list() => From("- a\n\n---\n\n  ‸b\n  c\nd").Must().Be("- a\n\n‸b\nc\nd");
   [XF] public void in_an_indented_empty_paragraph_after_a_thematic_break_after_a_list_leaves_the_paragraph_out_of_the_list() => From("- a\n\n---\n\n  ‸").Must().Be("- a\n\n‸");
   [XF] public void in_an_indented_empty_paragraph_between_a_thematic_break_after_a_list_and_a_paragraph_leaves_both_out_of_the_list() => From("- a\n\n---\n\n  ‸\n\n  b").Must().Be("- a\n\n‸\n\nb");
   [XF] public void deletes_a_thematic_break_after_a_list_in_a_quote_and_leaves_the_paragraph_after_it_in_the_quote_alone() => From("> - a\n> - ---\n>\n>   ‸b").Must().Be("> - a\n>\n> ‸b");
   [XF] public void deletes_a_thematic_break_after_a_list_in_a_list_item_and_leaves_the_paragraph_after_it_in_that_item() => From("- a\n  - b\n  - ---\n\n    ‸c").Must().Be("- a\n  - b\n\n  ‸c");
   [XF] public void at_a_thematic_break_goes_to_the_paragraph_before_it() => From("a\n\n---‸").Must().Be("a‸\n\n---");
   [XF] public void deletes_an_empty_code_block() => From("a\n\n```\n‸\n```").Must().Be("a\n\n‸");
   [XF] public void deletes_an_empty_code_block_right_before_a_paragraph_and_leaves_an_empty_paragraph() => From("```\n‸\n```\na").Must().Be("‸\n\na");
   [XF] public void after_a_code_block_goes_to_its_end() => From("```\na\n```\n\n‸b").Must().Be("```\na‸\n```\n\nb");
   [XF] public void deletes_an_empty_paragraph_after_a_code_block() => From("```\na\n```\n\n‸").Must().Be("```\na‸\n```");
   [XF] public void after_a_table_goes_to_its_last_cell() => From("| A |\n|---|\n| 1 |\n\n‸b").Must().Be("| A |\n|---|\n| 1‸ |\n\nb");
   [XF] public void in_an_empty_cell_goes_to_the_cell_before() => From("| A | ‸ |\n|---|---|").Must().Be("| A‸ |  |\n|---|---|");
   [XF] public void deletes_the_last_character_of_a_cell() => From("| A | B‸ |\n|---|---|").Must().Be("| A | ‸ |\n|---|---|");

   [XF] public void takes_a_paragraph_out_of_a_list() => From("- ‸a").Must().Be("‸a");
   [XF] public void takes_the_first_item_out_of_a_list_after_a_paragraph() => From("a\n\n- ‸b\n- c").Must().Be("a\n\n‸b\n\n- c");
   [XF] public void takes_a_paragraph_of_several_lines_out_of_a_list() => From("- ‸a\n  b").Must().Be("‸a\nb");
   [XF] public void joins_a_second_paragraph_of_a_list_item_with_the_first() => From("- a\n\n  ‸b").Must().Be("- a‸b");
   [XF] public void takes_a_paragraph_out_of_a_quote() => From("> ‸a").Must().Be("‸a");
   [XF] public void takes_a_link_with_its_target_on_the_next_line_out_of_a_quote() => From("> ‸[a](\n> b)").Must().Be("‸[a](\nb)");
   [XF] public void takes_a_link_whose_text_ends_with_a_line_break_out_of_a_quote() => From("> ‸[a\n> ](b)").Must().Be("‸[a\n](b)");
   [XF] public void takes_a_link_whose_text_ends_with_a_line_break_of_Windows_out_of_a_quote() => From("> ‸[a\r\n> ](b)").Must().Be("‸[a\r\n](b)");
   [XF] public void takes_a_link_with_its_target_on_a_line_without_a_quote_mark_out_of_a_quote() => From("> ‸[a](\nb)").Must().Be("‸[a](\nb)");
   [XF] public void takes_code_that_starts_and_ends_with_a_line_break_out_of_a_quote() => From("> ‸`\n> a\n> `").Must().Be("‸`\na\n`");
   [XF] public void takes_a_link_with_its_target_after_a_line_break_of_Windows_out_of_a_quote() => From("> ‸[a](\r\n> b)").Must().Be("‸[a](\r\nb)");
   [XF] public void takes_a_paragraph_out_of_a_quote_with_a_line_far_in_that_would_start_a_list_otherwise() => From("> ‸a\n>      - b").Must().Be("‸a\n     - b");
   [XF] public void takes_a_paragraph_of_several_lines_out_of_a_quote() => From("> ‸a\n> b").Must().Be("‸a\nb");
   [XF] public void takes_the_first_paragraph_out_of_a_quote() => From("> ‸a\n>\n> b").Must().Be("‸a\n\n> b");
   [XF] public void takes_a_paragraph_out_of_a_quote_after_another_paragraph() => From("x\n\n> ‸a").Must().Be("x\n\n‸a");
}
