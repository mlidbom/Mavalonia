using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Drawn_links;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public class The_tooltips_of_a_table
{
   readonly TableInEditor _table = new();

   Task<string?> TipAt(Point point) => _table.GetTipAt(point);

   [XFOnUIThread] public async Task tell_what_a_dot_between_rows_does_and_the_keys_that_do_the_same() => (await TipAt(_table.GetRowDot(1))).Must().Be("Insert row here | Shift+Alt+Down Arrow");
   [XFOnUIThread] public async Task tell_what_the_dot_above_the_header_does_and_the_keys_that_do_the_same() => (await TipAt(_table.GetRowDot(0))).Must().Be("Insert row here | Shift+Alt+Up Arrow");
   [XFOnUIThread] public async Task tell_what_a_dot_between_columns_does_and_the_keys_that_do_the_same() => (await TipAt(_table.GetColumnDot(1))).Must().Be("Insert column here | Shift+Alt+Right Arrow");
   [XFOnUIThread] public async Task tell_what_the_handle_of_a_row_does() => (await TipAt(_table.GetRowHandle(1))).Must().Be("Drag to move row");
   [XFOnUIThread] public async Task tell_what_the_handle_of_a_column_does() => (await TipAt(_table.GetColumnHandle(1))).Must().Be("Drag to move column");

   [XFOnUIThread] public async Task tell_the_keys_in_a_cell() => (await TipAt(_table.GetCellCenter(1, 1))).Must().Be("Next cell | Tab | Cell below | Enter | Insert row or column | Shift+Alt+arrow key | All that can be done here | Right click");
   [XFOnUIThread] public async Task tell_what_the_keys_do_in_the_last_cell() => (await TipAt(_table.GetCellCenter(2, 1))).Must().Satisfy(it => it!.StartsWith("Add a row | Tab | Leave the table | Enter", StringComparison.Ordinal));

   [XFOnUIThread] public async Task tell_that_Enter_leaves_the_table_where_the_row_below_has_too_few_cells()
   {
      var table = new TableInEditor("| b | c |\n|---|---|\n| 1‸ | 2 |\n| 3 |");
      (await table.GetTipAt(table.GetCellCenter(1, 1))).Must().Contain("Leave the table | Enter");
   }

   [XFOnUIThread] public async Task tell_nothing_of_our_menu_where_the_application_has_another()
   {
      _table.Editor.Editor.ContextMenu = new ContextMenu { ItemsSource = new[] { new MenuItem { Header = "Quote" } } };
      (await TipAt(_table.GetCellCenter(1, 1))).Must().Satisfy(it => it != null && !it.Contains("Right click", StringComparison.Ordinal));
   }

   [XFOnUIThread] public async Task tell_only_what_the_application_has()
   {
      var editor = _table.Editor.Editor;
      (editor.ContextFlyout, editor.InsertRowAboveGesture, editor.InsertRowBelowGesture, editor.InsertColumnLeftGesture, editor.InsertColumnRightGesture) = (null, null, new KeyGesture(Key.F2), null, null);
      (await TipAt(_table.GetCellCenter(1, 1))).Must().Be("Next cell | Tab | Cell below | Enter | Insert row or column | F2");
   }

   [XFOnUIThread] public async Task are_hidden_when_a_key_is_pressed_and_stay_so_while_the_pointer_rests()
   {
      await TipAt(_table.GetCellCenter(1, 1));
      _table.Editor.Type("x");
      await Task.Delay(1200);
      _table.Tip.Must().BeNull();
   }

   [XFOnUIThread] public async Task are_hidden_when_the_pointer_moves_on()
   {
      await TipAt(_table.GetCellCenter(1, 1));
      _table.PointAt(_table.GetCellCenter(1, 1) + new Vector(8, 0));
      _table.Tip.Must().BeNull();
   }

   [XFOnUIThread] public async Task are_hidden_when_the_text_is_scrolled()
   {
      var center = _table.GetCellCenter(1, 1);
      await TipAt(center);
      _table.Editor.Window.TurnTheWheel(center, new Vector(0, -1));
      _table.Tip.Must().BeNull();
   }

   ///<summary>Where the application may have a tooltip of its own, about what the link leads to.</summary>
   [XFOnUIThread] public async Task are_not_shown_on_a_link_that_the_application_draws()
   {
      var table = new TableInEditor("a\n\n| b | c |\n|---|---|\n| [d](chip:i) | 2 |\n| 3 | 4 |‸") { Editor = { Editor = { DrawLink = new DrawingApplication().Draw } } };
      var onTheLink = table.Editor.BoundsOf("[d](chip:i)")[0].Center;
      new { OnTheLink = await table.GetTipAt(onTheLink), BesideIt = await table.GetTipAt(table.GetCellCenter(1, 1)) is not null }.Must().Be(new { OnTheLink = (string?)null, BesideIt = true });
   }

   [XFOnUIThread] public async Task are_not_shown_elsewhere_in_the_text()
   {
      _table.PointAt(new Point(12, 16));
      await Task.Delay(1200);
      _table.Tip.Must().BeNull();
   }

   public class beside_others_of_the_application : The_tooltips_of_a_table
   {
      const string Theirs = "Press F1 for help";

      static void WaitUntilItIsShown(Control control) => IDesktop.Current.WaitUntil(() => ToolTip.GetIsOpen(control), "the tooltip of the application is shown");

      [XFOnUIThread] public void leave_that_of_the_editor_to_be_shown_outside_a_table()
      {
         ToolTip.SetTip(_table.Editor.Editor, Theirs);
         _table.PointAt(new Point(12, 16));
         WaitUntilItIsShown(_table.Editor.Editor);
         ToolTip.GetIsOpen(_table.Editor.Editor).Must().BeTrue();
      }

      [XFOnUIThread] public async Task take_the_place_of_that_of_the_editor_in_a_table()
      {
         ToolTip.SetTip(_table.Editor.Editor, Theirs);
         (await TipAt(_table.GetCellCenter(1, 1))).Must().NotBeNull();
         ToolTip.GetIsOpen(_table.Editor.Editor).Must().BeFalse();
      }

      [XFOnUIThread] public void leave_that_of_a_button_beside_the_editor_to_be_hidden_as_the_pointer_comes_to_the_editor()
      {
         var button = new Button { Content = "a", Height = 30, [ToolTip.TipProperty] = Theirs, [DockPanel.DockProperty] = Dock.Top };
         var window = new HeadlessWindow(new DockPanel { Children = { button, new MarkdownEditor() } });
         window.MoveThePointerTo(new Point(5, 5));
         WaitUntilItIsShown(button);
         window.MoveThePointerTo(new Point(100, 300));
         ToolTip.GetIsOpen(button).Must().BeFalse();
      }
   }
}
