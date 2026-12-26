using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>What was selected before an edit is selected again once that is undone, as anywhere that text is edited.</summary>
public class Undoing_in_the_source_view
{
   const RawInputModifiers Ctrl = RawInputModifiers.Control;

   static EditorInAWindow Editor(string markdown) => InTheSource(new EditorInAWindow(markdown));

   static EditorInAWindow InTheSource(EditorInAWindow editor)
   {
      editor.Editor.ShowsSource = true;
      editor.Editor.FocusTheView();
      return editor;
   }

   static EditorInAWindow Undo(EditorInAWindow editor) => editor.Press(PhysicalKey.Z, Ctrl);
   static EditorInAWindow Redo(EditorInAWindow editor) => editor.Press(PhysicalKey.Y, Ctrl);

   [XFOnUIThread] public void puts_the_caret_where_it_was_before_the_edit() => Undo(Editor("a‸b\nc").Type("x").Press(PhysicalKey.End, Ctrl)).Markdown.Must().Be("a‸b\nc");

   ///<summary>That is the same place in the text as the start of the next row, which the caret isn't drawn at.</summary>
   [XFOnUIThread] public void puts_the_caret_at_the_end_of_a_row_of_a_wrapped_line_when_it_was_there()
   {
      var editor = Editor("‸" + string.Concat(Enumerable.Repeat("some words ", 40))).Press(PhysicalKey.End);
      var before = editor.Editor.CaretRectangle;
      (before.X > 500, before.Y < 20, Undo(editor.Type("x")).Editor.CaretRectangle).Must().Be((true, true, before));
   }

   [XFOnUIThread] public void selects_what_was_typed_over() => Undo(Editor("a ⟦b⟧ c").Type("x")).Markdown.Must().Be("a ⟦b⟧ c");
   [XFOnUIThread] public void selects_what_was_deleted_across_lines() => Undo(Editor("a⟦b\n\nc⟧d").Press(PhysicalKey.Delete)).Markdown.Must().Be("a⟦b\n\nc⟧d");
   [XFOnUIThread] public void selects_what_was_made_bold_from_the_side_that_it_was_selected_from() => Undo(Editor("a ‸b c").Press(PhysicalKey.End).Press(PhysicalKey.ArrowLeft, RawInputModifiers.Shift).Type("x")).Editor.Selection.Must().Be(new TextSelection(Anchor: 5, Caret: 4));
   [XFOnUIThread] public void and_redoing_selects_what_was_typed_over_it() => Redo(Undo(Editor("a ⟦b⟧ c").Type("x"))).Markdown.Must().Be("a ⟦x⟧ c");
   [XFOnUIThread] public void and_redoing_what_was_typed_at_the_caret_puts_the_caret_after_it() => Redo(Undo(Editor("a‸b").Type("x"))).Markdown.Must().Be("ax‸b");
   [XFOnUIThread] public void what_was_typed_in_the_rendered_view_puts_the_caret_where_it_was() => Undo(InTheSource(new EditorInAWindow("a **b‸** c").Type("x"))).Markdown.Must().Be("a **b‸** c");
   [XFOnUIThread] public void with_several_edits_goes_back_through_what_was_selected_before_each() =>
      new[] { Editor("⟦a⟧ b").Type("x").Press(PhysicalKey.End, Ctrl).Press(PhysicalKey.Backspace) }.Select(it => $"{Undo(it).Markdown} {Undo(it).Markdown}").Must().SequenceEqual(["x b‸ ⟦a⟧ b"]);

   [XFOnUIThread] public void in_an_editor_that_is_made_later_undoes_and_redoes_what_was_typed_before()
   {
      var document = new TextDocument("a b");
      InTheSource(new EditorInAWindow(document)).Type("x");
      var later = InTheSource(new EditorInAWindow(document));
      new[] { Undo(later).Editor.Document.Text, Redo(later).Editor.Document.Text }.Must().SequenceEqual(["a b", "a bx"]);
   }

   [XFOnUIThread] public void in_another_editor_of_the_document_undoes_and_leaves_the_caret_of_each_in_its_text()
   {
      var one = InTheSource(new EditorInAWindow("a‸ b"));
      var other = InTheSource(new EditorInAWindow(one.Editor.Document));
      one.Editor.FocusTheView();
      one.Type("x");
      other.Editor.FocusTheView();
      Undo(other);
      (one.Markdown, other.Markdown).Must().Be(("a‸ b", "a b‸"));
   }

   [XFOnUIThread] public void selects_a_rectangle_again()
   {
      var editor = Editor("‸abc\nabc");
      editor.Press(PhysicalKey.ArrowRight, RawInputModifiers.Shift | RawInputModifiers.Alt).Press(PhysicalKey.ArrowDown, RawInputModifiers.Shift | RawInputModifiers.Alt);
      var selected = SelectionIn(editor);
      Undo(editor.Type("x"));
      (SelectionIn(editor), editor.Editor.Document.Text).Must().Be((selected, "abc\nabc"));
   }

   ///<summary>As AvaloniaEdit has it, which may be a rectangle.</summary>
   static string SelectionIn(EditorInAWindow editor)
   {
      var area = editor.TextViewOfTheSource.GetService(typeof(AvaloniaEdit.Editing.TextArea)) as AvaloniaEdit.Editing.TextArea;
      return $"{area!.Selection.GetType().Name} {string.Join(",", area.Selection.Segments.Select(it => $"{it.StartOffset}-{it.EndOffset}"))} caret {area.Caret.Offset}";
   }
}
