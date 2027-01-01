using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Bold, italic and strikethrough can't start with punctuation right after a letter, nor end with punctuation right before one: in <c>x*(a)*</c>, the asterisks are text.<br/>
/// Where an edit leaves just that, all text stays as it is, and only the formatting gives way.</summary>
public class Editing_beside_formatted_punctuation
{
   static string TypeOver(string markdown) => Of(markdown, Type("x"));
   static string Delete(string markdown) => Of(markdown, it => it.DeleteCharacterBefore());
   static string PasteInto(string markdown) => Of(markdown, it => it.Paste("x"));

   [XF] public void by_typing_a_letter_over_the_text_before_it_gives_the_letter_the_same_format() => TypeOver("⟦a *b⟧(c)*").Must().Be("*x‸(c)*");
   [XF] public void by_typing_a_word_over_the_text_before_it_gives_the_word_the_same_format() => Of("⟦a **b⟧(c)** d", Type("xy")).Must().Be("**xy‸(c)** d");
   [XF] public void by_typing_a_letter_over_the_text_before_it_gives_the_letter_the_same_strikethrough() => TypeOver("⟦a ~~b⟧(c)~~").Must().Be("~~x‸(c)~~");
   [XF] public void by_typing_a_letter_over_the_text_before_it_in_a_cell_gives_the_letter_the_same_format() => TypeOver("| ⟦a *b⟧(c)* |\n|---|").Must().Be("| *x‸(c)* |\n|---|");
   [XF] public void by_typing_a_letter_over_the_text_after_it_gives_the_letter_the_same_format() => TypeOver("*(a)⟦ b* c⟧d").Must().Be("*(a)x‸*d");
   [XF] public void by_typing_a_space_and_a_letter_over_the_text_before_it_gives_the_letter_the_same_format() => Of("⟦a *b⟧(c)*", Type(" x")).Must().Be(" *x‸(c)*");
   [XF] public void by_pasting_a_letter_over_the_text_before_it_gives_the_letter_the_same_format() => PasteInto("⟦a *b⟧(c)*").Must().Be("*x‸(c)*");
   [XF] public void by_pasting_a_letter_right_before_it_gives_the_letter_the_same_format() => PasteInto("‸*(c)*").Must().Be("*x‸(c)*");

   ///<summary>After these, the punctuation can be formatted without them.</summary>
   public class by_typing_over_the_text_before_it_leaves_as_plain_text : Editing_beside_formatted_punctuation
   {
      [XF] public void a_dot() => Of("⟦a *b⟧(c)*", Type(".")).Must().Be(".‸*(c)*");
      [XF] public void a_space() => Of("⟦a *b⟧(c)*", Type(" ")).Must().Be(" ‸*(c)*");
   }

   [XF] public void by_typing_a_dot_at_the_end_of_bold_text_before_a_letter_shows_the_dot_after_the_bold_text() => Of("**a‸**b", Type(".")).Must().Be("**a**.‸b");

   [XF] public void by_deleting_the_text_between_it_and_a_letter_leaves_only_the_punctuation_without_the_format() => Delete("a⟦ *b⟧(c) d*").Must().Be("a‸(*c) d*");
   [XF] public void by_deleting_the_text_between_it_and_a_letter_after_it_leaves_only_the_punctuation_without_the_format() => Delete("*a (b)⟦ c* d⟧e").Must().Be("*a (b*)‸e");
   [XF] public void by_deleting_the_text_before_it_leaves_all_of_it_formatted() => Delete("⟦a *b⟧(c)*").Must().Be("‸*(c)*");
   [XF] public void is_undone_at_once() => Of("⟦a *b⟧(c)*", Type("x"), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "a *b(c)*");

   [XF] public void by_deleting_the_text_between_code_with_spaces_at_its_ends_leaves_it_code() => Delete("`b⟦c d⟧ `").Must().Be("`b‸ `");
   [XF] public void by_deleting_what_is_before_a_space_in_code_leaves_the_spaces_at_both_ends_of_it() => Delete("`⟦b⟧ ab `").Must().Be("‸`  ab  `");
}
