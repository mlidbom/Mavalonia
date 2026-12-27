using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Texts;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Markdown shows no space at the end of a cell, as the columns of a table may be aligned with spaces. Those that a person types there are shown once there is text after them.</summary>
public class Typing_in_a_cell
{
   static string InTheCell(string cell, params Action<RenderedEditor>[] edits)
   {
      const string rowsAbove = "| A | B |\n|---|---|\n";
      return Of($"{rowsAbove}|{cell}| 2 |", edits).Replace(rowsAbove, "", StringComparison.Ordinal);
   }

   static readonly Action<RenderedEditor> Backspace = it => it.DeleteCharacterBefore();
   static readonly Action<RenderedEditor> ControlBackspace = it => it.DeleteWordBefore();

   [XF] public void several_words_keeps_the_spaces_between_them() => InTheCell(" ‸ ", Type("a b c")).Must().Be("| a b c‸ | 2 |");
   [XF] public void several_words_after_others_keeps_the_spaces_between_them() => InTheCell(" 1‸ ", Type(" a b")).Must().Be("| 1 a b‸ | 2 |");
   [XF] public void several_words_over_the_last_word_keeps_the_spaces_between_them() => InTheCell(" the ⟦Here⟧ ", Type("a b")).Must().Be("| the a b‸ | 2 |");
   [XF] public void several_words_with_two_spaces_between_them_keeps_both() => InTheCell(" ‸ ", Type("a  b")).Must().Be("| a  b‸ | 2 |");
   [XF] public void several_words_where_no_space_is_beside_the_pipes_keeps_the_spaces_between_them() => InTheCell("1‸", Type(" a b")).Must().Be("|1 a b‸| 2 |");
   [XF] public void several_words_before_spaces_that_align_the_columns_leaves_those_after_them() => InTheCell(" 1‸    ", Type(" a b")).Must().Be("| 1 a b‸    | 2 |");
   [XF] public void several_words_with_a_pipe_between_them_escapes_it() => InTheCell(" ‸ ", Type("a | b")).Must().Be("| a \\| b‸ | 2 |");
   [XF] public void several_words_in_the_last_cell_of_a_quote_with_windows_line_breaks_keeps_the_spaces_between_them() => Of("> | A |\r\n> |---|\r\n> | 1‸ |\r\n", Type(" a b")).Must().Be("> | A |\r\n> |---|\r\n> | 1 a b‸ |\r\n");
   [XF] public void after_deleting_its_last_word_that_was_selected_keeps_the_space_before_that() => InTheCell(" the ⟦Here⟧ ", Backspace, Type("a b")).Must().Be("| the a b‸ | 2 |");
   [XF] public void after_deleting_all_of_its_text_that_was_selected_makes_it_all_of_the_cell() => InTheCell(" ⟦the Here⟧ ", Backspace, Type("a b")).Must().Be("| a b‸ | 2 |");
   [XF] public void a_space_at_its_start_before_a_word_shows_the_word() => InTheCell(" ‸ ", Type(" a")).Must().Be("|  a‸ | 2 |");

   [XF] public void several_words_at_the_end_of_bold_text_continues_the_bold_text() => InTheCell(" **1‸** ", Type(" a b")).Must().Be("| **1 a b‸** | 2 |");
   [XF] public void a_space_at_the_end_of_bold_text_keeps_the_text_bold() => InTheCell(" **1‸** ", Type(" ")).Must().Be("| **1** ‸ | 2 |");
   [XF] public void several_words_after_bold_text_does_not_continue_it() => InTheCell(" **1**‸ ", Type(" a b")).Must().Be("| **1** a b‸ | 2 |");
   [XF] public void several_words_at_the_end_of_code_continues_the_code() => InTheCell(" `1‸` ", Type(" a b")).Must().Be("| `1 a b‸` | 2 |");
   [XF] public void several_words_at_the_end_of_a_link_continues_its_label() => InTheCell(" [1‸](u) ", Type(" a b")).Must().Be("| [1 a b‸](u) | 2 |");
   [XF] public void several_words_after_toggling_bold_makes_them_bold() => InTheCell(" 1‸ ", it => it.Toggle(TextFormats.Bold), Type(" a b")).Must().Be("| 1 **a b‸** | 2 |");
   [XF] public void a_word_after_toggling_bold_after_a_space_makes_it_bold() => InTheCell(" 1‸ ", Type(" "), it => it.Toggle(TextFormats.Bold), Type("a b")).Must().Be("| 1 **a b‸** | 2 |");

   [XF] public void a_space_and_pasting_after_it_keeps_the_space() => InTheCell(" 1‸ ", Type(" "), it => it.Paste("a b")).Must().Be("| 1 a b‸ | 2 |");
   [XF] public void a_space_and_pasting_after_it_tells_only_what_the_paste_wrote() => WrittenBy(it =>
   {
      it.Type(" ");
      return it.Paste("a");
   }, "| 1‸ |\n|---|").Must().Be("| 1 ⟦a⟧ |\n|---|");

   [XF] public void a_space_and_breaking_the_line_which_a_cell_has_only_one_of_keeps_the_space() => InTheCell(" 1‸ ", Type(" "), it => it.BreakLine(), Type("a")).Must().Be("| 1 a‸ | 2 |");
   [XF] public void a_space_and_deleting_forwards_where_nothing_follows_keeps_the_space() => Of("| 1‸ |\n|---|", Type(" "), it => it.DeleteCharacterAfter(), Type("a")).Must().Be("| 1 a‸ |\n|---|");
   [XF] public void a_space_and_undoing_it_takes_the_space_away() => InTheCell(" 1‸ ", Type(" "), it => it.Undo()).Must().Be("| 1‸ | 2 |");
   [XF] public void a_space_and_moving_the_caret_away_and_back_leaves_the_space_unseen_after_the_caret() =>
      InTheCell(" 1‸ ", Type(" "), it => it.Move(CaretMovement.ToTheBlockAfter), it => it.Move(CaretMovement.ToTheBlockBefore), Type("a")).Must().Be("| 1a‸  | 2 |");

   ///<summary>Unlike the spaces around the text of the cell, those inside the brackets of a link are shown.</summary>
   public class with_a_link_that_has_a_space_at_an_edge_of_its_label : Typing_in_a_cell
   {
      [XF] public void after_the_link_and_other_text_leaves_the_link_as_it_is() => InTheCell(" a [ ](u)‸ ", Type("b c")).Must().Be("| a [ ](u)b c‸ | 2 |");
      [XF] public void after_the_link_that_is_all_of_the_cell_leaves_the_link_as_it_is() => InTheCell(" [ ](u)‸ ", Type("b c")).Must().Be("| [ ](u)b c‸ | 2 |");
      [XF] public void after_a_label_that_ends_with_a_space_keeps_the_space() => InTheCell(" a [b ](u)‸ ", Type("c")).Must().Be("| a [b ](u)c‸ | 2 |");
      [XF] public void after_bold_text_with_the_link_in_it_leaves_the_link_as_it_is() => InTheCell(" a **b [ ](u)**‸ ", Type("c")).Must().Be("| a **b** [ ](u)c‸ | 2 |");
      [XF] public void a_space_and_a_word_after_the_link_keeps_the_space() => InTheCell(" a [ ](u)‸ ", Type(" b")).Must().Be("| a [ ](u) b‸ | 2 |");
      [XF] public void a_pipe_after_the_link_escapes_it() => InTheCell(" a [ ](u)‸ ", Type("|")).Must().Be("| a [ ](u)\\|‸ | 2 |");
      [XF] public void before_the_link_that_starts_the_cell_leaves_the_link_as_it_is() => InTheCell(" ‸[ ](u) a ", Type("b c")).Must().Be("| b c‸[ ](u) a | 2 |");
      [XF] public void before_a_label_that_starts_with_a_space_keeps_the_space() => InTheCell(" ‸[ b](u) a ", Type("c")).Must().Be("| c‸[ b](u) a | 2 |");
      [XF] public void after_the_space_in_the_label_continues_the_label() => InTheCell(" a [ ‸](u) ", Type("b c")).Must().Be("| a [ b c‸](u) | 2 |");
      [XF] public void where_the_link_leads_leaves_the_link_as_it_is() => InTheCell(" a [ ](‸) ", Type("b")).Must().Be("| a [ ]()b‸ | 2 |");
      [XF] public void in_a_header_that_ends_with_the_link_leaves_the_link_as_it_is() => Of("| a [ ](u)‸ |\n|---|", Type("b")).Must().Be("| a [ ](u)b‸ |\n|---|");
      [XF] public void and_deleting_backwards_after_the_link_deletes_the_link() => InTheCell(" a [ ](u)‸ ", Backspace).Must().Be("| a ‸ | 2 |");
   }

   public class and_deleting_backwards : Typing_in_a_cell
   {
      [XF] public void after_a_space_deletes_the_space() => InTheCell(" 1‸ ", Type(" "), Backspace).Must().Be("| 1‸ | 2 |");
      [XF] public void after_two_spaces_deletes_one_of_them() => InTheCell(" 1‸ ", Type("  "), Backspace, Type("a")).Must().Be("| 1 a‸ | 2 |");
      [XF] public void after_a_space_and_again_deletes_the_letter_before_it() => InTheCell(" 12‸ ", Type(" "), Backspace, Backspace).Must().Be("| 1‸ | 2 |");
      [XF] public void after_a_space_in_an_empty_cell_deletes_the_space() => InTheCell(" ‸ ", Type(" "), Backspace).Must().Be("| ‸ | 2 |");
      [XF] public void after_a_space_after_bold_text_deletes_the_space() => InTheCell(" **1‸** ", Type(" "), Backspace).Must().Be("| **1‸** | 2 |");
      [XF] public void a_letter_after_a_space_keeps_the_space_for_what_is_typed_next() => InTheCell(" 1 a‸ ", Backspace, Type("b")).Must().Be("| 1 b‸ | 2 |");
      [XF] public void before_spaces_that_align_the_columns_deletes_the_letter_before_the_caret() => InTheCell(" 12‸    ", Backspace).Must().Be("| 1‸    | 2 |");
      [XF] public void by_the_word_after_a_space_deletes_the_word_with_the_space() => InTheCell(" 1‸ ", Type(" a "), ControlBackspace, Type("b")).Must().Be("| 1 b‸ | 2 |");
   }
}
