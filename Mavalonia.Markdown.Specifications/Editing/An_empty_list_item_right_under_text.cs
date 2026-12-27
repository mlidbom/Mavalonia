using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>Markdown takes its marker for a part of the text, or for the underline of a heading, unless there is a blank line between them. With text of its own, the item needs none.</summary>
public class An_empty_list_item_right_under_text
{
   static readonly Action<RenderedEditor> StartNewBlock = it => it.StartNewBlock();
   static readonly Action<RenderedEditor> DeleteBackwards = it => it.DeleteCharacterBefore();
   static readonly Action<RenderedEditor> Undo = it => it.Undo();
   static readonly Action<RenderedEditor> Redo = it => it.Redo();

   [XF] public void is_a_list_item_in_a_viewer_that_follows_CommonMark() =>
      Markdig.Markdown.ToHtml(Of("- a‸\n  - b", StartNewBlock).Replace("‸", "", StringComparison.Ordinal)).Must().Be("<ul>\n<li><p>a</p>\n<ul>\n<li></li>\n<li>b</li>\n</ul>\n</li>\n</ul>\n");

   public class with_the_blank_line_that_the_editor_wrote_before_it
   {
      static string AfterStarting(params Action<RenderedEditor>[] edits) => Of("- a‸\n  - b", [StartNewBlock, ..edits]);

      [XF] public void loses_the_blank_line_when_text_is_typed_in_it() => AfterStarting(Type("c")).Must().Be("- a\n  - c‸\n  - b");
      [XF] public void loses_the_blank_line_when_a_dash_is_typed_in_it() => AfterStarting(Type("-5")).Must().Be("- a\n  - -5‸\n  - b");
      [XF] public void loses_the_blank_line_when_text_is_pasted_in_it() => AfterStarting(it => it.Paste("c\nd")).Must().Be("- a\n  - c\n    d‸\n  - b");
      [XF] public void loses_the_blank_line_when_bold_text_is_typed_in_it() => AfterStarting(it => it.Toggle(TextFormats.Bold), Type("c")).Must().Be("- a\n  - **c‸**\n  - b");
      [XF] public void loses_the_blank_line_when_it_becomes_an_item_of_the_outer_list() => AfterStarting(it => it.Outdent()).Must().Be("- a\n- ‸\n  - b");
      [XF] public void is_gone_with_the_blank_line_when_deleting_backwards_in_it() => AfterStarting(DeleteBackwards).Must().Be("- a‸\n  - b");
      [XF] public void loses_the_blank_line_when_text_is_typed_in_it_after_another_was_started_below_it() => AfterStarting(it => it.Select(TextSelection.CaretAt(3)), StartNewBlock, Type("c")).Must().Be("- a\n  - c‸\n  - \n  - b");
      [XF] public void loses_the_blank_line_in_a_quote() => Of("> - a‸\n>   - b", StartNewBlock, Type("c")).Must().Be("> - a\n>   - c‸\n>   - b");
      [XF] public void loses_the_blank_line_with_windows_line_breaks() => Of("- a‸\r\n  - b", StartNewBlock, Type("c")).Must().Be("- a\r\n  - c‸\r\n  - b");

      [XF] public void gets_the_blank_line_back_when_typing_is_undone() => AfterStarting(Type("c"), Undo).Must().Be("- a\n\n  - ‸\n  - b");
      [XF] public void loses_the_blank_line_again_when_typing_is_redone() => AfterStarting(Type("c"), Undo, Redo).Must().Be("- a\n  - c‸\n  - b");
      [XF] public void loses_the_blank_line_when_something_else_is_typed_after_undoing() => AfterStarting(Type("c"), Undo, Type("d")).Must().Be("- a\n  - d‸\n  - b");
      [XF] public void is_gone_with_the_blank_line_when_starting_it_is_undone() => AfterStarting(Type("c"), Undo, Undo).Must().Be("- a‸\n  - b");
   }

   [XF] public void has_a_blank_line_until_text_is_typed_in_it_when_its_last_letter_is_deleted() => Of("- a\n  - b‸", DeleteBackwards).Must().Be("- a\n\n  - ‸");
   [XF] public void has_the_same_markdown_as_before_when_its_last_letter_is_deleted_and_typed_again() => Of("- a\n  - b‸", DeleteBackwards, Type("b")).Must().Be("- a\n  - b‸");
   [XF] public void has_a_blank_line_until_text_is_typed_in_it_when_it_is_indented() => Of("- a\n- ‸", it => it.Indent(), Type("b")).Must().Be("- a\n  - b‸");
   [XF] public void has_a_blank_line_until_text_is_typed_in_it_when_the_item_before_it_leaves_its_list() => Of("- a\n  - b‸\n  - ", it => it.Outdent(), it => it.Move(CaretMovement.ToTheBlockAfter), Type("c")).Must().Be("- a\n- b\n  - c‸");
   [XF] public void has_a_blank_line_until_text_is_typed_in_it_when_it_is_started_before_the_first() => Of("- a\n  - ‸b", StartNewBlock, it => it.Move(CaretMovement.ToTheBlockBefore), Type("c")).Must().Be("- a\n  - c‸\n  - b");
   [XF] public void keeps_a_blank_line_that_was_there_already_when_text_is_typed_in_it() => Of("- a‸\n\n  - b", StartNewBlock, Type("c")).Must().Be("- a\n\n  - c‸\n  - b");
   [XF] public void keeps_a_blank_line_that_was_there_already_when_its_last_letter_is_deleted_and_typed_again() => Of("- a\n\n  - b‸", DeleteBackwards, Type("b")).Must().Be("- a\n\n  - b‸");
}
