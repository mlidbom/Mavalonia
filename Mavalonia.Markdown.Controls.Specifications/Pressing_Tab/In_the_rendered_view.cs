using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Pressing_Tab;

///<summary>
/// Tab edits, or does nothing, and the person stays in the editor. If it moved the focus where there is nothing to indent, Enter after it would press the button after the editor.<br/>
/// The editor has no use for Ctrl+Tab, so the application can use it, such as to show its next tab. Where it doesn't, Avalonia moves the focus.<br/>
/// Agreed with Magnus, 2026-12-23, on the topics "stopping-accidental-sending-of-a-comment" and "Ctrl+Tab shortcut when the control is used in an editor with document tabs?".
///</summary>
public class In_the_rendered_view
{
   const RawInputModifiers Shift = RawInputModifiers.Shift;
   const RawInputModifiers Ctrl = RawInputModifiers.Control;

   static (string Markdown, PartOfAForm Focused) Tab(string markdown, RawInputModifiers modifiers = RawInputModifiers.None) => new EditorInAForm(markdown).Press(PhysicalKey.Tab, modifiers).State;

   [XFOnUIThread] public void does_nothing_in_a_paragraph() => Tab("a‸").Must().Be(("a‸", PartOfAForm.Editor));
   [XFOnUIThread] public void does_nothing_in_an_empty_document() => Tab("‸").Must().Be(("‸", PartOfAForm.Editor));
   [XFOnUIThread] public void does_nothing_in_a_heading() => Tab("# a‸").Must().Be(("# a‸", PartOfAForm.Editor));
   [XFOnUIThread] public void does_nothing_in_the_first_item_of_a_list() => Tab("- a‸\n- b").Must().Be(("- a‸\n- b", PartOfAForm.Editor));
   [XFOnUIThread] public void does_nothing_to_text_that_is_selected_in_a_paragraph() => Tab("a ⟦b⟧ c").Must().Be(("a ⟦b⟧ c", PartOfAForm.Editor));
   [XFOnUIThread] public void does_nothing_to_paragraphs_that_are_selected() => Tab("⟦a\n\nb⟧").Must().Be(("⟦a\n\nb⟧", PartOfAForm.Editor));
   [XFOnUIThread] public void indents_code() => Tab("```\n‸a\n```").Must().Be(("```\n   ‸a\n```", PartOfAForm.Editor));

   [XFOnUIThread] public void and_then_Enter_starts_a_new_block_and_does_not_send()
   {
      var form = new EditorInAForm("a‸").Press(PhysicalKey.Tab).Press(PhysicalKey.Enter);
      (form.Markdown, form.TimesSent).Must().Be(("a\n\n‸", 0));
   }

   [XFOnUIThread] public void with_Shift_does_nothing_in_a_paragraph() => Tab("a‸", Shift).Must().Be(("a‸", PartOfAForm.Editor));
   [XFOnUIThread] public void with_Shift_does_nothing_in_an_empty_document() => Tab("‸", Shift).Must().Be(("‸", PartOfAForm.Editor));
   [XFOnUIThread] public void with_Shift_does_nothing_in_a_heading() => Tab("# a‸", Shift).Must().Be(("# a‸", PartOfAForm.Editor));
   [XFOnUIThread] public void with_Shift_does_nothing_in_a_code_block() => Tab("```\n   ‸a\n```", Shift).Must().Be(("```\n   ‸a\n```", PartOfAForm.Editor));
   [XFOnUIThread] public void with_Shift_does_nothing_in_the_first_cell_of_a_table_that_the_document_starts_with() => Tab("| A‸ | B |\n|---|---|", Shift).Must().Be(("| A‸ | B |\n|---|---|", PartOfAForm.Editor));

   [XFOnUIThread] public void with_Ctrl_moves_the_focus_to_what_is_after_the_editor() => Tab("- a\n- b‸", Ctrl).Must().Be(("- a\n- b‸", PartOfAForm.Send));
   [XFOnUIThread] public void with_Ctrl_and_Shift_moves_the_focus_to_what_is_before_the_editor() => Tab("- a\n  - b‸", Ctrl | Shift).Must().Be(("- a\n  - b‸", PartOfAForm.Title));

   [XFOnUIThread] public void with_Ctrl_does_what_the_application_uses_it_for_and_nothing_else_also_with_Shift()
   {
      var form = new EditorInAForm("- a\n- b‸");
      var used = form.UseInTheApplication(Key.Tab);
      form.Press(PhysicalKey.Tab, Ctrl).Press(PhysicalKey.Tab, Ctrl | Shift).State.Must().Be(("- a\n- b‸", PartOfAForm.Editor));
      used.Must().SequenceEqual([KeyModifiers.Control, KeyModifiers.Control | KeyModifiers.Shift]);
   }
}
