using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>What is typed on a line across the page makes text of it. So the dash that completes one goes past it, to the paragraph after it.</summary>
public class Typing_a_thematic_break
{
   [XF] public void in_an_empty_document_goes_to_a_paragraph_after_it() => Of("‸", Type("---")).Must().Be("---\n\n‸");
   [XF] public void and_then_text_writes_that_after_it() => Of("‸", Type("---x")).Must().Be("---\n\nx‸");
   [XF] public void between_two_paragraphs_goes_to_a_paragraph_between_it_and_the_second() => Of("a\n\n‸\n\nb", Type("---")).Must().Be("a\n\n---\n\n‸\n\nb");
   [XF] public void before_an_empty_paragraph_goes_to_that() => Of("‸\n\n\n\nb", Type("---")).Must().Be("---\n\n‸\n\nb");
   [XF] public void right_before_a_heading_goes_to_a_paragraph_between_them() => Of("--‸\n# b", Type("-")).Must().Be("---\n\n‸\n\n# b");
   [XF] public void on_the_line_before_text_goes_to_a_paragraph_between_them() => Of("--‸\nb", Type("-")).Must().Be("---\n\n‸\n\nb");
   [XF] public void with_windows_line_breaks_adds_more_of_them() => Of("a\r\n\r\n‸", Type("---")).Must().Be("a\r\n\r\n---\r\n\r\n‸");
   [XF] public void between_two_dashes_goes_past_them_all() => Of("-‸-", Type("-")).Must().Be("---\n\n‸");
   [XF] public void before_a_space_goes_past_that_too() => Of("--‸ ", Type("-")).Must().Be("--- \n\n‸");
   [XF] public void over_what_is_selected_goes_past_it() => Of("--⟦x⟧", Type("-")).Must().Be("---\n\n‸");
   [XF] public void with_all_three_dashes_at_once_goes_past_it() => Of("‸", it => it.Type("---")).Must().Be("---\n\n‸");

   [XF] public void in_a_quote_goes_to_a_paragraph_in_the_quote() => Of("> ‸", Type("---")).Must().Be("> ---\n>\n> ‸");
   [XF] public void in_a_list_item_goes_to_a_paragraph_in_the_item() => Of("* a\n* ‸\n* b", Type("---")).Must().Be("* a\n* ---\n\n  ‸\n\n* b");
   [XF] public void in_a_second_paragraph_of_a_list_item_goes_to_a_third() => Of("- a\n\n  ‸", Type("---")).Must().Be("- a\n\n  ---\n\n  ‸");

   [XF] public void is_undone_at_once() => Of("a\n\n‸\n\nb", Type("---"), it => it.Undo()).Must().Be("a\n\n‸\n\nb");
   [XF] public void by_a_dash_after_two_that_were_there_is_undone_with_the_paragraph_that_was_added() => Of("--‸", Type("-"), it => it.Undo()).Must().Be("--‸");
   [XF] public void by_a_dash_after_two_that_were_there_before_an_empty_paragraph_is_undone_with_the_caret_after_the_two() => Of("--‸\n\n", Type("-"), it => it.Undo()).Must().Be("--‸\n\n");
   [XF] public void and_deleting_backwards_leaves_the_empty_paragraph_that_it_was_typed_in() => Of("* a\n* ‸", Type("---"), it => it.DeleteCharacterBefore()).Must().Be("* a\n* ‸");

   ///<summary>There, the dash of the item is one of those of the line across the page, so that two more are enough for it.</summary>
   public class in_a_list_item_written_with_a_dash
   {
      [XF] public void goes_to_a_paragraph_after_it_with_the_third_dash_typed() => Of("- ‸", Type("---")).Must().Be("- ---\n\n‸");
      [XF] public void stays_there_with_the_second_dash_typed() => Of("- ‸", Type("--")).Must().Be("- --‸");
      [XF] public void leaves_text_that_starts_with_two_dashes_the_text_of_the_item() => Of("- a\n- ‸", Type("--verbose")).Must().Be("- a\n- --verbose‸");
   }

   public class does_not_go_past
   {
      [XF] public void asterisks() => Of("‸", Type("***")).Must().Be("***‸");
      [XF] public void asterisks_that_bold_and_italic_text_starts_with() => Of("‸", Type("***both***")).Must().Be("***both***‸");
      [XF] public void underscores() => Of("‸", Type("___")).Must().Be("___‸");
      [XF] public void one_that_was_there_with_another_dash() => Of("---‸", Type("-")).Must().Be("----‸");
      [XF] public void one_that_was_there_with_text_which_makes_text_of_it() => Of("---‸", Type("x")).Must().Be("---x‸");
      [XF] public void one_that_is_pasted() => Of("a\n\n‸", it => it.Paste("---")).Must().Be("a\n\n---‸");
   }

   public class is_not_what_happens_to_dashes
   {
      [XF] public void before_text() => Of("‸b", Type("---")).Must().Be("---‸b");
      [XF] public void under_a_line_of_text() => Of("a\n‸", Type("---")).Must().Be("a\n---‸");
      [XF] public void in_a_heading() => Of("# ‸", Type("---")).Must().Be("# ---‸");
      [XF] public void in_code() => Of("```\n‸\n```", Type("---")).Must().Be("```\n---‸\n```");
      [XF] public void with_spaces_between_them() => Of("‸", Type("- - -")).Must().Be("- - \\-‸");
   }
}
