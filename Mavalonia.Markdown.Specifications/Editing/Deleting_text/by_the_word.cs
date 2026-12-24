using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing.Deleting_text;

public class by_the_word
{
   [XF] public void deletes_the_word_before_the_caret() => Of("one two‸ three", it => it.DeleteWordBefore()).Must().Be("one ‸ three");
   [XF] public void deletes_the_word_and_the_space_before_the_caret() => Of("one two ‸three", it => it.DeleteWordBefore()).Must().Be("one ‸three");
   [XF] public void deletes_the_word_after_the_caret_and_the_space_after_it() => Of("one ‸two three", it => it.DeleteWordAfter()).Must().Be("one ‸three");
   [XF] public void deletes_a_thematic_break_before_the_empty_paragraph_that_the_caret_is_in() => Of("a\n\n---\n\n‸", it => it.DeleteWordBefore()).Must().Be("a\n\n‸");
   [XF] public void deletes_a_bold_word_with_its_markup() => Of("one **two‸** three", it => it.DeleteWordBefore()).Must().Be("one ‸ three");
}
