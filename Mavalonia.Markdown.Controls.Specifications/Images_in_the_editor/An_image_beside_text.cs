using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>To the caret and the keys, an image that is shown is one character, and what is written beside it leaves its markup as it is.</summary>
public class An_image_beside_text
{
   readonly ViewWithLoadedImages _view = new();

   string After(string markdown, params Action<RenderedEditor>[] edits) => _view.After(markdown, edits);

   [XFOnUIThread] public void is_passed_by_the_caret_in_one_step_forwards() => After("a‸![b c](i.png)d", it => it.Move(CaretMovement.ToTheCharacterAfter)).Must().Be("a![b c](i.png)‸d");
   [XFOnUIThread] public void is_passed_by_the_caret_in_one_step_backwards() => After("a![b c](i.png)‸d", it => it.Move(CaretMovement.ToTheCharacterBefore)).Must().Be("a‸![b c](i.png)d");
   [XFOnUIThread] public void is_a_word_of_its_own_forwards() => After("a‸![b c](i.png)d", it => it.Move(CaretMovement.ToTheWordAfter)).Must().Be("a![b c](i.png)‸d");
   [XFOnUIThread] public void is_a_word_of_its_own_backwards() => After("a![b c](i.png)‸d", it => it.Move(CaretMovement.ToTheWordBefore)).Must().Be("a‸![b c](i.png)d");
   [XFOnUIThread] public void is_a_word_apart_from_another_image() => After("![b](i.png)![c](j.png)‸", it => it.Move(CaretMovement.ToTheWordBefore)).Must().Be("![b](i.png)‸![c](j.png)");
   [XFOnUIThread] public void is_selected_in_one_step() => After("a‸![b c](i.png)d", it => it.Move(CaretMovement.ToTheCharacterAfter, extendSelection: true)).Must().Be("a⟦![b c](i.png)⟧d");

   [XFOnUIThread] public void is_deleted_as_a_whole_backwards() => After("a![b c](i.png)‸d", it => it.DeleteCharacterBefore()).Must().Be("a‸d");
   [XFOnUIThread] public void is_deleted_as_a_whole_forwards() => After("a‸![b c](i.png)d", it => it.DeleteCharacterAfter()).Must().Be("a‸d");
   [XFOnUIThread] public void is_deleted_without_the_word_before_it() => After("a![b c](i.png)‸", it => it.DeleteWordBefore()).Must().Be("a‸");
   [XFOnUIThread] public void stays_when_the_character_after_it_is_deleted() => After("![b c](i.png)d‸", it => it.DeleteCharacterBefore()).Must().Be("![b c](i.png)‸");
   [XFOnUIThread] public void comes_back_when_deleting_it_is_undone() => After("a![b c](i.png)‸d", it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Be("a![b c](i.png)‸d");
   [XFOnUIThread] public void that_comes_back_is_shown() => _view.ShownAfter("a![b c](i.png)‸d", it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Be("a▣d");
   [XFOnUIThread] public void that_is_all_there_is_leaves_nothing_when_it_is_deleted() => After("![b c](i.png)‸", it => it.DeleteCharacterBefore()).Must().Be("‸");

   [XFOnUIThread] public void has_what_is_typed_before_it_before_it() => After("‸![b c](i.png)", it => it.Type("x")).Must().Be("x‸![b c](i.png)");
   [XFOnUIThread] public void has_what_is_typed_after_it_after_it() => After("![b c](i.png)‸", it => it.Type("x")).Must().Be("![b c](i.png)x‸");
   [XFOnUIThread] public void is_replaced_by_what_is_typed_over_it() => After("a ⟦![b c](i.png)⟧ d", it => it.Type("x")).Must().Be("a x‸ d");
   [XFOnUIThread] public void is_not_escaped_by_a_backslash_that_is_typed_before_it() => _view.ShownAfter("a‸![b](i.png)", it => it.Type("\\")).Must().Be("a\\▣");
   [XFOnUIThread] public void in_a_cell_is_not_escaped_by_a_backslash_that_is_typed_before_it() => _view.ShownAfter("| a‸![b](i.png) |\n|---|", it => it.Type("\\")).Must().Be("a\\▣");
   [XFOnUIThread] public void is_not_escaped_by_a_backslash_that_is_pasted_before_it() => _view.ShownAfter("a‸![b](i.png)", it => it.Paste("c\\")).Must().Be("ac\\▣");
   [XFOnUIThread] public void is_not_escaped_by_a_backslash_that_comes_to_be_before_it() => _view.ShownAfter("a\\x‸![b](i.png)", it => it.DeleteCharacterBefore()).Must().Be("a\\▣");

   [XFOnUIThread] public void starts_a_block_when_one_is_started_before_it() => After("a‸![b c](i.png)", it => it.StartNewBlock()).Must().Be("a\n\n‸![b c](i.png)");
   [XFOnUIThread] public void ends_a_block_when_one_is_started_after_it() => After("![b c](i.png)‸a", it => it.StartNewBlock()).Must().Be("![b c](i.png)\n\n‸a");
   [XFOnUIThread] public void becomes_an_item_of_a_list() => After("![b c](i.png)‸", it => it.ToggleList(ListKind.Bulleted)).Must().Be("- ![b c](i.png)‸");

   [XFOnUIThread] public void whose_description_goes_on_to_the_next_line_of_a_quote_leaves_the_quote_with_all_of_it() => After("> ‸![b\n> c](i.png) d", it => it.DeleteCharacterBefore()).Must().Be("‸![b\nc](i.png) d");
   [XFOnUIThread] public void whose_description_goes_on_to_the_next_line_of_a_quote_joins_the_text_before_the_quote_with_all_of_it() => After("a\n\n> ‸![b\n> c](i.png) d", it => it.DeleteCharacterBefore(), it => it.DeleteCharacterBefore()).Must().Be("a‸![b\nc](i.png) d");
   [XFOnUIThread] public void whose_description_goes_on_to_the_next_line_becomes_an_item_of_a_list_with_all_of_it() => After("![b\nc](i.png)‸", it => it.ToggleList(ListKind.Bulleted)).Must().Be("- ![b\n  c](i.png)‸");

   public class that_is_selected_with_it : An_image_beside_text
   {
      [XFOnUIThread] public void is_among_what_is_made_bold() => After("⟦a ![b](i.png) c⟧", it => it.Toggle(TextFormats.Bold)).Must().Be("⟦**a ![b](i.png) c⟧**");
      [XFOnUIThread] public void at_the_end_is_left_after_what_is_made_bold() => After("⟦a ![b](i.png)⟧c", it => it.Toggle(TextFormats.Bold)).Must().Be("⟦**a** ![b](i.png)⟧c");
      [XFOnUIThread] public void is_left_between_what_is_made_code() => _view.ShownAfter("⟦a![b](i.png)c⟧", it => it.Toggle(TextFormats.Code)).Must().Be("a▣c");
      [XFOnUIThread] public void does_not_keep_the_code_beside_it_from_being_made_text_again() => After("⟦`a`![b](i.png)`c`⟧", it => it.Toggle(TextFormats.Code)).Must().Be("⟦a![b](i.png)c⟧");
   }

   [XFOnUIThread] public void that_is_all_that_is_selected_is_given_no_format() => After("a ⟦![b](i.png)⟧ c", it => it.Toggle(TextFormats.Bold)).Must().Be("a ⟦![b](i.png)⟧ c");
   [XFOnUIThread] public void that_is_pasted_is_shown() => _view.ShownAfter("a‸", it => it.Paste("![b](i.png)")).Must().Be("a▣");
   [XFOnUIThread] public void that_is_pasted_with_blocks_is_shown() => After("a‸b", it => it.Paste("- c\n- ![d](i.png)")).Must().Be("a\n\n- c\n- ![d](i.png)‸\n\nb");
   [XFOnUIThread] public void that_is_quoted_is_shown_in_the_quote() => _view.ShownAfter("a‸", it => it.Quote("![b](i.png)")).Must().Contain("▣");
   [XFOnUIThread] public void stays_in_its_cell_when_a_table_is_made_by_typing() =>
      After("| ![b|c](i.png) | d |‸", it => it.StartNewBlock()).Must().Satisfy(it => it.Contains(@"| ![b\|c](i.png) | d |", StringComparison.Ordinal));

   [XFOnUIThread] public void whose_description_has_a_hard_line_break_is_written_with_a_space_for_it_beside_text_that_is_made_bold() => After("⟦a ![b\\\nc](i.png) d⟧", it => it.Toggle(TextFormats.Bold)).Must().Be("⟦**a ![b c](i.png) d⟧**");
   [XFOnUIThread] public void whose_description_has_two_spaces_before_a_line_break_is_written_with_a_space_for_them_beside_text_that_is_made_bold() => After("⟦a ![b  \nc](i.png) d⟧", it => it.Toggle(TextFormats.Bold)).Must().Be("⟦**a ![b c](i.png) d⟧**");
   [XFOnUIThread] public void whose_description_has_an_escaped_backslash_before_a_line_break_keeps_it_beside_text_that_is_made_bold() => After("⟦a ![b\\\\\nc](i.png) d⟧", it => it.Toggle(TextFormats.Bold)).Must().Be("⟦**a ![b\\\\ c](i.png) d⟧**");

   [XFOnUIThread] public void in_a_link_stays_in_it() => After("[![b](i.png)‸](c)", it => it.Type("x")).Must().Be("[![b](i.png)x‸](c)");
}
