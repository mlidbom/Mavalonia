using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text;

///<summary>With all of the paragraph after it deleted, the line break is the last of the paragraph, where markdown has no hard line break: what it's written with would be shown.</summary>
public class after_a_hard_line_break
{
   static readonly Action<RenderedEditor> DeleteBackwards = it => it.DeleteCharacterBefore();

   static string From(string markdown) => Of(markdown, DeleteBackwards);
   static string TypingInsteadOf(string markdown) => Of(markdown, DeleteBackwards, Type("d"));

   [XF] public void leaves_the_line_break_a_bare_one() => From("a\\\n⟦b⟧").Must().Be("a\n‸");
   [XF] public void leaves_the_bold_text_before_it_bold() => From("**a\\\n⟦b** c⟧").Must().Be("**a**\n‸");
   [XF] public void leaves_the_italic_text_before_it_italic() => From("*a\\\n⟦b* c⟧").Must().Be("*a*\n‸");
   [XF] public void leaves_the_struck_through_text_before_it_struck_through() => Of("~~a\\\n⟦b~~ c⟧", DeleteBackwards).Must().Be("~~a~~\n‸");
   [XF] public void leaves_the_text_before_it_bold_when_the_last_char_is_deleted() => From("**a\\\nb‸**").Must().Be("**a**\n‸");
   [XF] public void leaves_the_text_before_it_bold_when_what_is_selected_goes_on_in_the_next_block() => From("**a\\\n⟦b**\n\n- c⟧").Must().Be("**a**\n‸");
   [XF] public void leaves_the_bold_text_before_it_bold_in_a_quote() => From("> **a\\\n> ⟦b**⟧").Must().Be("> **a**\n> ‸");
   [XF] public void leaves_the_bold_text_before_it_bold_when_the_line_break_is_written_with_two_spaces() => Of("**a  \n⟦b**⟧", DeleteBackwards).Must().Be("**a**\n‸");
   [XF] public void leaves_no_spaces_that_the_line_break_was_written_with() => Of("a  \n⟦b⟧", DeleteBackwards).Must().Be("a\n‸");
   [XF] public void leaves_it_a_hard_one_before_other_text() => From("**a\\\n⟦b⟧ c**").Must().Be("**a\\\n ‸c**");

   [XF] public void leaves_it_a_hard_one_once_something_is_typed_after_it() => TypingInsteadOf("**a\\\n⟦b**⟧").Must().Be("**a**\\\nd‸");
   [XF] public void leaves_it_a_hard_one_once_something_is_typed_after_it_also_when_other_line_breaks_were_deleted() => TypingInsteadOf("a\\\n⟦b\\\nc⟧").Must().Be("a\\\nd‸");
   [XF] public void leaves_it_a_hard_one_once_something_is_typed_after_bold_text_also_when_other_line_breaks_were_deleted() => TypingInsteadOf("**a\\\n⟦b\\\nc⟧**").Must().Be("**a**\\\nd‸");
   [XF] public void leaves_those_before_it_as_they_were() => TypingInsteadOf("**a\nb\\\n⟦c\\\ne⟧**").Must().Be("**a\nb**\\\nd‸");

   [XF] public void by_pasting_a_table_over_it_puts_the_table_after_the_bold_text() => Of("**a\\\n⟦b** c⟧", it => it.Paste("| A |\n|---|\n| 1 |")).Must().Be("**a**\n\n| A |\n|---|\n| 1 |‸");
}
