using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Pressing_Tab;

///<summary>Tab edits, and with Ctrl it's the application's, as <see cref="In_the_rendered_view"/>.</summary>
public class In_the_source_view
{
   const RawInputModifiers Shift = RawInputModifiers.Shift;
   const RawInputModifiers Ctrl = RawInputModifiers.Control;

   static (string Markdown, PartOfAForm Focused) Tab(string markdown, RawInputModifiers modifiers = RawInputModifiers.None) => new EditorInAForm(markdown, showsSource: true).Press(PhysicalKey.Tab, modifiers).State;

   [XFOnUIThread] public void types_a_tab() => Tab("a‸").Must().Be(("a\t‸", PartOfAForm.Editor));
   [XFOnUIThread] public void indents_the_lines_that_are_selected() => Tab("⟦a\nb⟧").Must().Be(("⟦\ta\n\tb⟧", PartOfAForm.Editor));
   [XFOnUIThread] public void with_Shift_takes_the_indentation_of_the_line_away() => Tab("\ta‸", Shift).Must().Be(("a‸", PartOfAForm.Editor));
   [XFOnUIThread] public void with_Shift_does_nothing_in_a_line_without_indentation() => Tab("a‸", Shift).Must().Be(("a‸", PartOfAForm.Editor));

   [XFOnUIThread] public void with_Ctrl_moves_the_focus_to_what_is_after_the_editor() => Tab("a‸", Ctrl).Must().Be(("a‸", PartOfAForm.Send));
   [XFOnUIThread] public void with_Ctrl_and_Shift_moves_the_focus_to_what_is_before_the_editor() => Tab("\ta‸", Ctrl | Shift).Must().Be(("\ta‸", PartOfAForm.Title));

   [XFOnUIThread] public void with_Ctrl_does_what_the_application_uses_it_for_and_nothing_else_also_with_Shift()
   {
      var form = new EditorInAForm("a‸", showsSource: true);
      var used = form.UseInTheApplication(Key.Tab);
      form.Press(PhysicalKey.Tab, Ctrl).Press(PhysicalKey.Tab, Ctrl | Shift).State.Must().Be(("a‸", PartOfAForm.Editor));
      used.Must().SequenceEqual([KeyModifiers.Control, KeyModifiers.Control | KeyModifiers.Shift]);
   }
}
