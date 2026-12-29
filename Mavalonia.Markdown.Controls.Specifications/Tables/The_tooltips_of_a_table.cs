using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public class The_tooltips_of_a_table
{
   readonly ATableInAnEditor _table = new();

   async Task<string?> TipAt(Point point)
   {
      _table.PointAt(point);
      await ATableInAnEditor.WaitUntil(() => _table.Tip is not null);
      return _table.Tip;
   }

   [XFOnUIThread] public async Task tell_what_a_dot_between_rows_does_and_the_keys_that_do_the_same() => (await TipAt(_table.DotOfRow(1))).Must().Be("Insert row here | Shift+Alt+Down Arrow");
   [XFOnUIThread] public async Task tell_what_the_dot_above_the_header_does_and_the_keys_that_do_the_same() => (await TipAt(_table.DotOfRow(0))).Must().Be("Insert row here | Shift+Alt+Up Arrow");
   [XFOnUIThread] public async Task tell_what_a_dot_between_columns_does_and_the_keys_that_do_the_same() => (await TipAt(_table.DotOfColumn(1))).Must().Be("Insert column here | Shift+Alt+Right Arrow");
   [XFOnUIThread] public async Task tell_what_the_handle_of_a_row_does() => (await TipAt(_table.HandleOfRow(1))).Must().Be("Drag to move row");
   [XFOnUIThread] public async Task tell_what_the_handle_of_a_column_does() => (await TipAt(_table.HandleOfColumn(1))).Must().Be("Drag to move column");

   [XFOnUIThread] public async Task tell_the_keys_in_a_cell() => (await TipAt(_table.CenterOfCell(1, 1))).Must().Be("Next cell | Tab | Cell below | Enter | Insert row or column | Shift+Alt+arrow key | All that can be done here | Right click");
   [XFOnUIThread] public async Task tell_what_the_keys_do_in_the_last_cell() => (await TipAt(_table.CenterOfCell(2, 1))).Must().Satisfy(it => it!.StartsWith("Add a row | Tab | Leave the table | Enter", StringComparison.Ordinal));

   [XFOnUIThread] public async Task tell_only_what_the_application_has()
   {
      var editor = _table.InAWindow.Editor;
      (editor.ContextFlyout, editor.InsertRowAboveGesture, editor.InsertRowBelowGesture, editor.InsertColumnLeftGesture, editor.InsertColumnRightGesture) = (null, null, new KeyGesture(Key.F2), null, null);
      (await TipAt(_table.CenterOfCell(1, 1))).Must().Be("Next cell | Tab | Cell below | Enter | Insert row or column | F2");
   }

   [XFOnUIThread] public async Task are_hidden_when_a_key_is_pressed_and_stay_so_while_the_pointer_rests()
   {
      await TipAt(_table.CenterOfCell(1, 1));
      _table.InAWindow.Type("x");
      await Task.Delay(1200);
      _table.Tip.Must().BeNull();
   }

   [XFOnUIThread] public async Task are_hidden_when_the_pointer_moves_on()
   {
      await TipAt(_table.CenterOfCell(1, 1));
      _table.PointAt(_table.CenterOfCell(1, 1) + new Vector(8, 0));
      _table.Tip.Must().BeNull();
   }

   [XFOnUIThread] public async Task are_not_shown_elsewhere_in_the_text()
   {
      _table.PointAt(new Point(12, 16));
      await Task.Delay(1200);
      _table.Tip.Must().BeNull();
   }
}
