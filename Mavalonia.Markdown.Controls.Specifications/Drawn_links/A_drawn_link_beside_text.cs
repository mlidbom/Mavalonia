using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>To the caret and the keys, a link that is drawn is one character, and what is written beside it leaves its markup as it is.</summary>
public class A_drawn_link_beside_text
{
   readonly ViewWithDrawnLinks _view = new();

   string After(string markdown, params Action<RenderedEditor>[] edits) => _view.After(markdown, edits);
   string ShownAfter(string markdown, params Action<RenderedEditor>[] edits) => _view.ShownAfter(markdown, edits);

   [XFOnUIThread] public void is_passed_by_the_caret_in_one_step_forwards() => After("a‸[b c](chip:i)d", it => it.Move(CaretMovement.ToTheCharacterAfter)).Must().Be("a[b c](chip:i)‸d");
   [XFOnUIThread] public void is_passed_by_the_caret_in_one_step_backwards() => After("a[b c](chip:i)‸d", it => it.Move(CaretMovement.ToTheCharacterBefore)).Must().Be("a‸[b c](chip:i)d");
   [XFOnUIThread] public void is_a_word_of_its_own() => After("a[b c](chip:i)‸d", it => it.Move(CaretMovement.ToTheWordBefore)).Must().Be("a‸[b c](chip:i)d");
   [XFOnUIThread] public void is_selected_in_one_step() => After("a‸[b c](chip:i)d", it => it.Move(CaretMovement.ToTheCharacterAfter, extendSelection: true)).Must().Be("a⟦[b c](chip:i)⟧d");

   [XFOnUIThread] public void is_deleted_as_a_whole_backwards() => After("a[b c](chip:i)‸d", it => it.DeleteCharacterBefore()).Must().Be("a‸d");
   [XFOnUIThread] public void is_deleted_as_a_whole_forwards() => After("a‸[b c](chip:i)d", it => it.DeleteCharacterAfter()).Must().Be("a‸d");
   [XFOnUIThread] public void is_deleted_without_the_word_before_it() => After("a[b c](chip:i)‸", it => it.DeleteWordBefore()).Must().Be("a‸");
   [XFOnUIThread] public void comes_back_when_deleting_it_is_undone() => After("a[b c](chip:i)‸d", it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Be("a[b c](chip:i)‸d");
   [XFOnUIThread] public void that_comes_back_is_drawn() => ShownAfter("a[b c](chip:i)‸d", it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Be("a▣d");

   [XFOnUIThread] public void has_what_is_typed_before_it_before_it() => After("‸[b c](chip:i)", it => it.Type("x")).Must().Be("x‸[b c](chip:i)");
   [XFOnUIThread] public void has_what_is_typed_after_it_after_it_and_not_in_it() => After("[b c](chip:i)‸", it => it.Type("x")).Must().Be("[b c](chip:i)x‸");
   [XFOnUIThread] public void that_is_not_drawn_has_what_is_typed_after_its_text_in_it() => After("[b c‸](d)", it => it.Type("x")).Must().Be("[b cx‸](d)");
   [XFOnUIThread] public void is_replaced_by_what_is_typed_over_it() => After("a ⟦[b c](chip:i)⟧ d", it => it.Type("x")).Must().Be("a x‸ d");
   [XFOnUIThread] public void starts_a_block_when_one_is_started_before_it() => After("a‸[b c](chip:i)", it => it.StartNewBlock()).Must().Be("a\n\n‸[b c](chip:i)");
   [XFOnUIThread] public void becomes_an_item_of_a_list() => After("[b c](chip:i)‸", it => it.ToggleList(ListKind.Bulleted)).Must().Be("- [b c](chip:i)‸");
   [XFOnUIThread] public void in_a_task_is_deleted_as_a_whole() => After("- [ ] a[b c](chip:i)‸d", it => it.DeleteCharacterBefore()).Must().Be("- [ ] a‸d");
   [XFOnUIThread] public void in_a_task_is_drawn_once_that_is_ticked() => ShownAfter("- [ ] a [b c](chip:i) d‸", it => it.ToggleTask((TaskParagraph)it.CaretPosition.Block)).Must().Be("a ▣ d");
   [XFOnUIThread] public void whose_text_goes_on_to_the_next_line_of_a_quote_leaves_the_quote_with_all_of_it() => After("> ‸[b\n> c](chip:i) d", it => it.DeleteCharacterBefore()).Must().Be("‸[b\nc](chip:i) d");
   [XFOnUIThread] public void stays_in_its_cell_when_a_table_is_made_by_typing() =>
      After("| [b|c](chip:i) | d |‸", it => it.StartNewBlock()).Must().Satisfy(it => it.Contains(@"| [b\|c](chip:i) | d |", StringComparison.Ordinal));

   [XFOnUIThread] public void is_not_escaped_by_a_backslash_that_is_typed_before_it() => ShownAfter("a‸[b](chip:i)", it => it.Type("\\")).Must().Be("a\\▣");
   [XFOnUIThread] public void is_not_escaped_by_a_backslash_that_comes_to_be_before_it() => ShownAfter("a\\x‸[b](chip:i)", it => it.DeleteCharacterBefore()).Must().Be("a\\▣");

   ///<summary>Markdown has an image written as a link with an exclamation mark before it.</summary>
   public class and_an_exclamation_mark : A_drawn_link_beside_text
   {
      [XFOnUIThread] public void that_is_typed_before_it_makes_no_image_of_it() => After("a‸[b](chip:i)", it => it.Type("!")).Must().Be("a\\!‸[b](chip:i)");
      [XFOnUIThread] public void that_is_typed_before_it_in_a_cell_makes_no_image_of_it() => ShownAfter("| a‸[b](chip:i) |\n|---|", it => it.Type("!")).Must().Be("a!▣");
      [XFOnUIThread] public void that_is_pasted_before_it_makes_no_image_of_it() => ShownAfter("a‸[b](chip:i)", it => it.Paste("c!")).Must().Be("ac!▣");
      [XFOnUIThread] public void that_is_pasted_between_it_and_markup_that_is_shown_makes_no_image_of_it() => ShownAfter("<i>‸[b](chip:i)", it => it.Paste("c!")).Must().Be("<i>c!▣");
      [XFOnUIThread] public void that_comes_to_be_before_it_makes_no_image_of_it() => ShownAfter("a! ‸[b](chip:i)", it => it.DeleteCharacterBefore()).Must().Be("a!▣");
      [XFOnUIThread] public void that_it_is_pasted_after_makes_no_image_of_it() => After("a!‸", it => it.Paste("[b](chip:i)")).Must().Be("a\\![b](chip:i)‸");
      [XFOnUIThread] public void with_a_space_between_them_stays_as_it_is() => After("a! ‸", it => it.Paste("[b](chip:i)")).Must().Be("a! [b](chip:i)‸");
      [XFOnUIThread] public void that_is_typed_after_it_stays_as_it_is() => After("[b](chip:i)‸", it => it.Type("!")).Must().Be("[b](chip:i)!‸");
   }

   public class that_is_selected_with_it : A_drawn_link_beside_text
   {
      [XFOnUIThread] public void is_among_what_is_made_bold() => After("⟦a [b](chip:i) c⟧", it => it.Toggle(TextFormats.Bold)).Must().Be("⟦**a [b](chip:i) c⟧**");
      [XFOnUIThread] public void is_left_between_what_is_made_code() => ShownAfter("⟦a[b](chip:i)c⟧", it => it.Toggle(TextFormats.Code)).Must().Be("a▣c");
   }

   [XFOnUIThread] public void in_bold_text_keeps_the_bold_around_it_when_text_is_typed_beside_that() => After("- **[b](chip:i)** c‸", it => it.Type("x")).Must().Be("- **[b](chip:i)** cx‸");
   [XFOnUIThread] public void that_is_pasted_is_drawn() => ShownAfter("a‸", it => it.Paste("[b](chip:i)")).Must().Be("a▣");
   [XFOnUIThread] public void that_is_quoted_is_drawn_in_the_quote() => ShownAfter("a‸", it => it.Quote("[b](chip:i)")).Must().Contain("▣");
}
