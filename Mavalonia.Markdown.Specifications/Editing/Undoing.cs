using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

public class Undoing
{
   [XF] public void undoes_all_that_was_typed_without_a_break() => Of("a‸", Type("bcd"), it => it.Undo()).Must().Be("a‸");
   [XF] public void undoes_only_what_was_typed_after_the_caret_was_moved() => Of("a‸", Type("b"), it => it.Move(CaretMovement.ToTheStart), Type("c"), it => it.Undo()).Must().Be("‸ab");
   [XF] public void undoes_a_new_block() => Of("a‸", it => it.StartNewBlock(), it => it.Undo()).Must().Be("a‸");
   [XF] public void can_be_redone() => Of("a‸", Type("b"), it => it.Undo(), it => it.Redo()).Must().Be("ab‸");
   [XF] public void undoes_a_line_break_before_another_line() => Of("a‸\nb", it => it.BreakLine(), it => it.Undo()).Must().Be("a‸\nb");
   [XF] public void redoes_a_line_break_before_another_line_with_the_caret_where_text_can_be_typed() => Of("a‸\nb", it => it.BreakLine(), it => it.Undo(), it => it.Redo(), Type("x")).Must().Be("a\\\nx‸\\\nb");
   [XF] public void undoes_what_was_written_in_the_fence_of_code_with_the_caret_in_that_code() => Of("a\n\n```\n‸x\n```", it => it.Document.Insert(6, "cs"), it => it.Undo(), Type("y")).Must().Be("a\n\n```\ny‸x\n```");
   [XF] public void redoes_what_was_written_in_the_fence_of_code_with_the_caret_in_that_code() => Of("a\n\n```\n‸x\n```", it => it.Document.Insert(6, "cs"), it => it.Undo(), it => it.Redo(), Type("y")).Must().Be("a\n\n```cs\ny‸x\n```");
   [XF] public void undoes_the_deletion_of_what_is_selected_across_blocks_as_one() => Of("a⟦b\n\n```\nx\n```\n\nc⟧d", it => it.DeleteCharacterBefore(), it => it.Undo()).Must().Satisfy(it => it.Replace("‸", "", StringComparison.Ordinal) == "ab\n\n```\nx\n```\n\ncd");
}
