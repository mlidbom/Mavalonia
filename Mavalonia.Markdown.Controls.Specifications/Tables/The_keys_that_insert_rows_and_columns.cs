using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public class The_keys_that_insert_rows_and_columns
{
   const RawInputModifiers ShiftAndAlt = RawInputModifiers.Shift | RawInputModifiers.Alt;

   static string After(PhysicalKey key, RawInputModifiers modifiers = ShiftAndAlt, string markdown = "| a | b |\n|---|---|\n| 1‸ | 2 |") => new EditorInAWindow(markdown).Press(key, modifiers).Markdown;

   [XFOnUIThread] public void with_the_up_arrow_key_insert_a_row_above() => After(PhysicalKey.ArrowUp).Must().Be("| a | b |\n|---|---|\n| ‸ |  |\n| 1 | 2 |");
   [XFOnUIThread] public void with_the_down_arrow_key_insert_a_row_below() => After(PhysicalKey.ArrowDown).Must().Be("| a | b |\n|---|---|\n| 1 | 2 |\n| ‸ |  |");
   [XFOnUIThread] public void with_the_left_arrow_key_insert_a_column_to_the_left() => After(PhysicalKey.ArrowLeft).Must().Be("|  | a | b |\n|---|---|---|\n| ‸ | 1 | 2 |");
   [XFOnUIThread] public void with_the_right_arrow_key_insert_a_column_to_the_right() => After(PhysicalKey.ArrowRight).Must().Be("| a |  | b |\n|---|---|---|\n| 1 | ‸ | 2 |");
   [XFOnUIThread] public void change_nothing_outside_a_table() => After(PhysicalKey.ArrowDown, markdown: "a‸\n\nb").Must().Be("a‸\n\nb");

   [XFOnUIThread] public void are_those_that_the_application_sets()
   {
      var editor = new EditorInAWindow("| a‸ |\n|---|") { Editor = { InsertRowBelowGesture = new KeyGesture(Key.F2), InsertColumnLeftGesture = null } };
      editor.Press(PhysicalKey.ArrowLeft, ShiftAndAlt).Press(PhysicalKey.ArrowDown, ShiftAndAlt).Press(PhysicalKey.F2).Markdown.Must().Be("| a |\n|---|\n| ‸ |");
   }
}
