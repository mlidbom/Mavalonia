using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Such as one of a command or a log, where a backslash at the end of a line would mean something else.</summary>
public class A_line_break_that_is_pasted
{
   [XF] public void stays_without_a_backslash() => Of("‸", it => it.Paste("a\nb")).Must().Be("a\nb‸");
   [XF] public void stays_without_one_when_text_is_typed_after_the_pasted_text() => Of("‸", it => it.Paste("a\nb"), Type("c")).Must().Be("a\nbc‸");
   [XF] public void stays_without_one_when_text_is_typed_on_the_line_after_it() => Of("‸", it => it.Paste("a\n"), Type("b")).Must().Be("a\nb‸");
   [XF] public void stays_without_one_when_a_person_breaks_the_line_after_the_pasted_text() => Of("‸", it => it.Paste("a\nb"), it => it.BreakLine(), Type("c")).Must().Be("a\nb\\\nc‸");
   [XF] public void stays_without_one_after_a_line_break_that_a_person_made_which_gets_one() => Of("a‸", it => it.BreakLine(), it => it.Paste("b\nc")).Must().Be("a\\\nb\nc‸");

   [XF] public void is_said_to_be_written_without_the_backslash_that_the_line_break_before_it_gets() =>
      WrittenBy(it =>
      {
         it.BreakLine();
         return it.Paste("b\nc");
      }, "a‸").Must().Be("a\\\n⟦b\nc⟧");
}
