using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Containers;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>
/// An application has a <see cref="TextSegment"/> over a stretch of the document where something is attached to it, such as a mention of a person, or an image that was pasted.<br/>
/// Making a list of a line writes only a marker before that, so the segment stays on its text.
///</summary>
public class A_text_segment_over_text_that_an_edit_moves
{
   static readonly Action<RenderedEditor> ToggleBullets = it => it.ToggleList(ListKind.Bulleted);
   static readonly Action<RenderedEditor> ToggleNumbers = it => it.ToggleList(ListKind.Numbered);
   static readonly Action<RenderedEditor> ToggleTasks = it => it.ToggleTaskList();
   static readonly Action<RenderedEditor> Indent = it => it.Indent();
   static readonly Action<RenderedEditor> Outdent = it => it.Outdent();
   static readonly Action<RenderedEditor> Undo = it => it.Undo();
   static readonly Action<RenderedEditor> Redo = it => it.Redo();

   ///<summary>The markdown after doing <paramref name="edits"/> to <paramref name="markdown"/>, with what the segment that was over <paramref name="text"/> is over then written as selected.</summary>
   static string Over(string text, string markdown, params Action<RenderedEditor>[] edits)
   {
      using var editor = EditorOf(markdown);
      var document = editor.Document;
      var segment = new TextSegment { StartOffset = document.Text.IndexOf(text, StringComparison.Ordinal), Length = text.Length };
      var segments = new TextSegmentCollection<TextSegment> { segment };
      document.Changed += (_, change) => segments.UpdateOffsets(change);

      foreach(var edit in edits) edit(editor);
      return new MarkdownWithSelection(document.Text, new TextSelection(segment.StartOffset, segment.EndOffset)).ToString();
   }

   [XF] public void stays_on_it_as_its_paragraph_is_made_an_item_of_a_bulleted_list() => Over("@b", "a @b c‸", ToggleBullets).Must().Be("- a ⟦@b⟧ c");
   [XF] public void stays_on_it_as_its_paragraph_is_made_an_item_of_a_numbered_list() => Over("@b", "a @b c‸", ToggleNumbers).Must().Be("1. a ⟦@b⟧ c");
   [XF] public void stays_on_it_as_its_paragraph_is_made_a_task() => Over("@b", "a @b c‸", ToggleTasks).Must().Be("- [ ] a ⟦@b⟧ c");
   [XF] public void stays_on_it_at_the_start_of_the_paragraph() => Over("@a", "@a b‸", ToggleTasks).Must().Be("- [ ] ⟦@a⟧ b");
   [XF] public void stays_on_it_at_the_end_of_the_paragraph() => Over("![b](c)", "a ![b](c)‸", ToggleBullets).Must().Be("- a ⟦![b](c)⟧");
   [XF] public void stays_on_it_between_other_blocks() => Over("@b", "a\n\n@b‸\n\nc", ToggleBullets).Must().Be("a\n\n- ⟦@b⟧\n\nc");
   [XF] public void stays_on_it_in_a_heading() => Over("@a", "# @a‸", ToggleBullets).Must().Be("- # ⟦@a⟧");

   [XF] public void stays_on_it_on_a_line_after_a_hard_line_break() => Over("@b", "a\\\n@b\nc‸", ToggleBullets).Must().Be("- a\\\n  ⟦@b⟧\n  c");
   [XF] public void stays_on_it_on_a_line_after_a_soft_line_break() => Over("@c", "a\\\nb\n@c‸", ToggleBullets).Must().Be("- a\\\n  b\n  ⟦@c⟧");
   [XF] public void stays_on_it_on_each_line_with_the_line_breaks_of_Windows() => Over("@b", "a\r\n@b\r\nc‸", ToggleTasks).Must().Be("- [ ] a\r\n  ⟦@b⟧\r\n  c");
   [XF] public void stays_on_it_across_two_lines_and_what_is_written_between_them() => Over("b\nc", "a b\nc d‸", ToggleBullets).Must().Be("- a ⟦b\n  c⟧ d");
   [XF] public void stays_on_it_in_code_that_starts_and_ends_with_a_line_break() => Over("@a", "`\n@a\n`‸", ToggleBullets).Must().Be("- `\n  ⟦@a⟧\n  `");
   [XF] public void stays_on_it_in_the_target_of_a_link_on_the_next_line() => Over("@b", "[a](\n@b)‸", ToggleBullets).Must().Be("- [a](\n  ⟦@b⟧)");
   [XF] public void stays_on_it_as_a_line_after_it_is_escaped() => Over("@b", "a @b‸\n     - c", ToggleBullets).Must().Be("- a ⟦@b⟧\n  \\- c");
   [XF] public void stays_on_it_in_formatted_text_with_a_line_that_is_escaped() => Over("@b", "a **@b**‸\n     - c", ToggleBullets).Must().Be("- a **⟦@b⟧**\n  \\- c");
   [XF] public void stays_on_it_after_what_is_escaped() => Over("@b", "a‸\n     - @b", ToggleBullets).Must().Be("- a\n  \\- ⟦@b⟧");

   [XF] public void stays_on_it_in_the_first_of_several_paragraphs() => Over("@a", "⟦@a\n\nb\n\nc⟧", ToggleNumbers).Must().Be("1. ⟦@a⟧\n2. b\n3. c");
   [XF] public void stays_on_it_in_the_last_of_several_paragraphs() => Over("@c", "⟦a\n\nb\n\n@c⟧", ToggleNumbers).Must().Be("1. a\n2. b\n3. ⟦@c⟧");

   [XF] public void stays_on_it_as_its_item_is_taken_out_of_its_list() => Over("@b", "- a\n- @b\n  c‸\n- d", ToggleBullets).Must().Be("- a\n\n⟦@b⟧\nc\n\n- d");
   [XF] public void stays_on_it_as_its_task_is_made_a_paragraph() => Over("@a", "- [x] @a‸", ToggleTasks).Must().Be("⟦@a⟧");
   [XF] public void stays_on_it_in_a_list_inside_an_item_that_is_taken_out_of_its_list() => Over("@b", "- a‸\n  - @b", ToggleBullets).Must().Be("a\n\n- ⟦@b⟧");
   [XF] public void stays_on_it_as_the_bullets_of_its_list_become_numbers() => Over("@c", "- a‸\n- b\n  @c", ToggleNumbers).Must().Be("1. a\n2. b\n   ⟦@c⟧");
   [XF] public void stays_on_it_as_its_item_gets_a_box() => Over("@a", "- @a‸", ToggleTasks).Must().Be("- [ ] ⟦@a⟧");

   [XF] public void stays_on_it_as_its_item_is_indented() => Over("@b", "- a\n- @b‸\n  c", Indent).Must().Be("- a\n  - ⟦@b⟧\n    c");
   [XF] public void stays_on_it_in_another_line_of_an_item_that_is_indented() => Over("@c", "- a\n- b‸\n  @c", Indent).Must().Be("- a\n  - b\n    ⟦@c⟧");
   [XF] public void stays_on_it_in_a_list_inside_an_item_that_is_indented() => Over("@c", "> - a\n> - b‸\n>   - @c", Indent).Must().Be("> - a\n>   - b\n>     - ⟦@c⟧");
   [XF] public void stays_on_it_as_its_item_is_outdented() => Over("@b", "- a\n  - @b‸\n    c", Outdent).Must().Be("- a\n- ⟦@b⟧\n  c");
   [XF] public void stays_on_it_in_a_list_inside_an_item_that_is_outdented() => Over("@c", "- a\n  - b‸\n    - @c", Outdent).Must().Be("- a\n- b\n  - ⟦@c⟧");

   [XF] public void stays_on_it_as_that_is_undone() => Over("@b", "⟦a\n@b\n\nc⟧", ToggleTasks, Undo).Must().Be("a\n⟦@b⟧\n\nc");
   [XF] public void stays_on_it_as_that_is_undone_and_redone() => Over("@b", "⟦a\n@b\n\nc⟧", ToggleTasks, Undo, Redo).Must().Be("- [ ] a\n  ⟦@b⟧\n- [ ] c");
   [XF] public void stays_on_it_as_the_same_is_done_again() => Over("@b", "⟦a\n@b\n\nc⟧", ToggleTasks, ToggleTasks).Must().Be("a\n⟦@b⟧\n\nc");

   [XF] public void stays_on_it_as_the_backspace_key_takes_its_paragraph_out_of_a_quote() => Over("@a", "> ‸@a", it => it.DeleteCharacterBefore()).Must().Be("⟦@a⟧");
   [XF] public void stays_on_it_as_the_backspace_key_joins_its_paragraph_with_the_one_before() => Over("@b", "a\n\n‸@b\nc", it => it.DeleteCharacterBefore()).Must().Be("a⟦@b⟧\nc");
   [XF] public void stays_on_it_in_a_list_inside_an_item_that_the_backspace_key_joins_with_the_one_before() => Over("@c", "- a\n- ‸b\n    - @c", it => it.DeleteCharacterBefore()).Must().Be("- ab\n    - ⟦@c⟧");
   [XF] public void stays_on_it_as_its_paragraph_is_split_before_it() => Over("@b", "a‸ @b\nc", it => it.StartNewBlock()).Must().Be("a\n\n⟦@b⟧\nc");
   [XF] public void stays_on_it_as_its_paragraph_is_split_after_it() => Over("@b", "a @b‸ c", it => it.StartNewBlock()).Must().Be("a ⟦@b⟧\n\nc");
   [XF] public void stays_on_it_as_blocks_are_pasted_in_the_middle_of_its_paragraph() => Over("@b", "a‸ @b", it => it.Paste("- x\n- y")).Must().Be("a\n\n- x\n- y\n\n⟦@b⟧");
}
