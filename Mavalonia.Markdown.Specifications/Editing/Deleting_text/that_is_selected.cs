using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text;

public class that_is_selected
{
   static string From(string markdown) => Of(markdown, it => it.DeleteCharacterBefore());

   [XF] public void up_to_the_middle_of_a_line_of_a_quote_joins_its_other_lines_too() => From("a⟦b\n\n> c⟧d\n> e").Must().Be("a‸d\ne");
   [XF] public void up_to_the_middle_of_a_line_of_a_list_item_joins_its_other_lines_too() => From("a⟦b\n\n- c⟧d\n  e").Must().Be("a‸d\n  e");
   [XF] public void deletes_what_is_selected_in_a_paragraph() => From("a⟦b⟧c").Must().Be("a‸c");
   [XF] public void deletes_bold_text_with_its_markup() => From("a **⟦b⟧** c").Must().Be("a ‸ c");
   [XF] public void leaves_the_rest_of_the_bold_text_bold() => From("a⟦ **b⟧c**").Must().Be("a‸**c**");
   [XF] public void deletes_a_bold_first_word_with_its_markup() => From("**⟦Here⟧** the").Must().Be(" ‸the");
   [XF] public void deletes_a_first_word_that_is_code_with_its_markup() => From("a\n\n`⟦Here⟧` the").Must().Be("a\n\n ‸the");
   [XF] public void deletes_a_first_word_that_is_a_link_with_its_markup() => From("# [⟦Here⟧](u) the").Must().Be("#  ‸the");
   [XF] public void deletes_a_bold_last_word_of_a_cell_with_its_markup() => From("| the **⟦Here⟧** |\n|---|").Must().Be("| the ‸ |\n|---|");
   [XF] public void deletes_the_first_word_of_bold_text_and_leaves_the_rest_bold() => From("**⟦Here⟧ the** b").Must().Be(" ‸**the** b");
   [XF] public void deletes_the_last_word_of_a_cell_and_leaves_the_caret_after_the_space_before_it() => From("| the ⟦Here⟧   |\n|---|").Must().Be("| the ‸   |\n|---|");
   [XF] public void deletes_the_last_word_of_a_cell_and_what_is_selected_after_it_and_leaves_the_caret_after_the_space_before_it() => From("| the ⟦Here | a⟧ b |\n|---|---|").Must().Be("| the ‸ |  b |\n|---|---|");
   [XF] public void deletes_the_last_word_of_a_line_before_two_spaces_and_leaves_the_caret_after_the_space_before_it() => From("the ⟦Here⟧  \nb").Must().Be("the ‸  \nb");
   [XF] public void joins_what_is_left_of_two_paragraphs() => From("a⟦b\n\nc⟧d").Must().Be("a‸d");
   [XF] public void joins_what_is_left_of_two_paragraphs_with_others_between_them() => From("a⟦b\n\nx\n\n- y\n\nc⟧d").Must().Be("a‸d");
   [XF] public void joins_what_is_left_of_two_list_items() => From("- a⟦b\n- c⟧d").Must().Be("- a‸d");
   [XF] public void deletes_all_of_a_document() => Of("a‸\n\n> b\n\n- c", it => it.SelectAll(), it => it.DeleteCharacterBefore()).Must().Be("‸");
   [XF] public void deletes_the_table_between_two_paragraphs() => From("a⟦b\n\n| A |\n|---|\n\nc⟧d").Must().Be("a‸d");
   [XF] public void deletes_the_text_of_the_cells_of_a_table() => From("| ⟦A | B⟧ |\n|---|---|\n| 1 | 2 |").Must().Be("| ‸ |  |\n|---|---|\n| 1 | 2 |");
   [XF] public void deletes_a_table_whose_cells_are_all_selected() => From("a\n\n| ⟦A |\n|---|\n| 1⟧ |").Must().Be("a‸");
   [XF] public void deletes_a_table_up_to_whose_end_is_selected() => From("a⟦b\n\n| A |\n|---|\n| 1⟧ |").Must().Be("a‸");
   [XF] public void deletes_the_code_between_two_paragraphs() => From("a⟦b\n\n```\nx\n```\n\nc⟧d").Must().Be("a‸d");
   [XF] public void deletes_a_part_of_code_and_leaves_it_code() => From("a⟦b\n\n```\nxy⟧z\n```").Must().Be("a‸\n\n```\nz\n```");

   public class and_is_all_of_the_document : that_is_selected
   {
      static string Delete(string markdown) => Of(markdown, it => it.SelectAll(), it => it.DeleteCharacterBefore());
      static string TypeOver(string markdown) => Of(markdown, it => it.SelectAll(), it => it.Type("x"));

      [XF] public void leaves_nothing_of_a_heading_and_what_follows_it() => Delete("## a‸\n\nb").Must().Be("‸");
      [XF] public void leaves_nothing_of_a_quote_and_what_follows_it() => Delete("> a‸\n\nb").Must().Be("‸");
      [XF] public void leaves_nothing_of_a_list() => Delete("- a‸\n- b").Must().Be("‸");
      [XF] public void leaves_nothing_of_code_and_what_follows_it() => Delete("```\na‸\n```\n\nb").Must().Be("‸");
      [XF] public void leaves_nothing_of_a_table_and_what_follows_it() => Delete("| a‸ |\n|---|\n| b |\n\nc").Must().Be("‸");
      [XF] public void leaves_nothing_of_a_single_heading() => Delete("# a‸").Must().Be("‸");
      [XF] public void leaves_nothing_of_a_single_list_item() => Delete("- a‸").Must().Be("‸");
      [XF] public void is_undone_at_once() => Of("## a‸\n\nb", it => it.SelectAll(), it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "## a\n\nb");
      [XF] public void and_is_typed_over_leaves_only_what_is_typed() => TypeOver("## a‸\n\n> b").Must().Be("x‸");
      [XF] public void and_is_a_single_heading_that_is_typed_over_leaves_it_a_heading() => TypeOver("# a‸").Must().Be("# x‸");
   }
}
