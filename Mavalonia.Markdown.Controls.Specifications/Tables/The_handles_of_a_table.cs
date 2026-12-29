using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public class The_handles_of_a_table
{
   readonly TableInEditor _table = new();

   string Look => _table.Editor.Window.RenderFrame().Fingerprint;

   [XFOnUIThread] public void are_shown_while_the_pointer_is_over_the_table()
   {
      var without = Look;
      _table.PointAt(_table.GetCellCenter(1, 1));
      _table.Editor.Window.RenderFrame().SaveForInspectionAs("The handles of a table");
      Look.Must().NotBe(without);
   }

   [XFOnUIThread] public void are_gone_once_the_pointer_is_elsewhere()
   {
      var without = Look;
      _table.PointAt(_table.GetCellCenter(1, 1)).PointAt(new Point(500, 400));
      Look.Must().Be(without);
   }

   [XFOnUIThread] public void are_beside_the_table_where_the_pointer_is_on_them()
   {
      HandleAt(_table.GetRowDot(1)).Must().Be("InsertRow 1");
      HandleAt(_table.GetColumnDot(2)).Must().Be("InsertColumn 2");
      HandleAt(_table.GetRowHandle(0)).Must().Be("MoveRow 0");
      HandleAt(_table.GetColumnHandle(1)).Must().Be("MoveColumn 1");
   }

   string? HandleAt(Point point) => _table.PointAt(point).PointedHandle;

   [XFOnUIThread] public void insert_a_row_where_they_are_clicked() => _table.MarkdownAfterClicking(_table.GetRowDot(2)).Must().Be("a\n\n| b | c |\n|---|---|\n| 1 | 2 |\n| ‸ |  |\n| 3 | 4 |");
   [XFOnUIThread] public void insert_a_row_after_the_last() => _table.MarkdownAfterClicking(_table.GetRowDot(3)).Must().Be("a\n\n| b | c |\n|---|---|\n| 1 | 2 |\n| 3 | 4 |\n| ‸ |  |");
   [XFOnUIThread] public void insert_a_column_where_they_are_clicked() => _table.MarkdownAfterClicking(_table.GetColumnDot(1)).Must().Be("a\n\n| b | ‸ | c |\n|---|---|---|\n| 1 |  | 2 |\n| 3 |  | 4 |");

   [XFOnUIThread] public void insert_nothing_when_the_button_is_released_elsewhere()
   {
      var before = _table.Editor.Markdown;
      _table.MarkdownAfterDragging(_table.GetRowDot(2), new Point(400, 400)).Must().Be(before);
   }

   [XFOnUIThread] public void move_a_row_that_is_dragged_down() => _table.MarkdownAfterDragging(_table.GetRowHandle(1), _table.GetRowDot(3)).Must().Be("a\n\n| b | c |\n|---|---|\n| 3 | 4 |\n| 1‸ | 2 |");
   [XFOnUIThread] public void move_a_row_that_is_dragged_up() => _table.MarkdownAfterDragging(_table.GetRowHandle(2), _table.GetRowDot(0)).Must().Be("a\n\n| 3 | 4 |\n|---|---|\n| b | c |\n| 1‸ | 2 |");
   [XFOnUIThread] public void move_a_column_that_is_dragged() => _table.MarkdownAfterDragging(_table.GetColumnHandle(0), _table.GetColumnDot(2)).Must().Be("a\n\n| c | b |\n|---|---|\n| 2 | 1‸ |\n| 4 | 3 |");
   [XFOnUIThread] public void move_a_row_that_is_dragged_past_the_table() => _table.MarkdownAfterDragging(_table.GetRowHandle(1), new Point(500, 500)).Must().Be("a\n\n| b | c |\n|---|---|\n| 3 | 4 |\n| 1‸ | 2 |");

   [XFOnUIThread] public void move_nothing_when_they_are_dropped_beside_where_they_were()
   {
      var before = _table.Editor.Markdown;
      _table.MarkdownAfterDragging(_table.GetRowHandle(1), _table.GetRowDot(2)).Must().Be(before);
      _table.Editor.Editor.Document.UndoStack.CanUndo.Must().BeFalse();
   }

   [XFOnUIThread] public void move_nothing_when_Escape_is_pressed_while_they_are_dragged()
   {
      var before = _table.Editor.Markdown;
      DragTheRowDownAndHold();
      _table.Editor.Press(PhysicalKey.Escape);
      ReleaseTheRow();
      _table.Editor.Markdown.Must().Be(before);
   }

   [XFOnUIThread] public void move_nothing_when_the_text_is_changed_by_others_meanwhile()
   {
      DragTheRowDownAndHold();
      _table.Editor.Editor.Document.Insert(0, "x");
      _table.Editor.Window.RenderFrame();
      ReleaseTheRow();
      _table.Editor.Markdown.Must().Be(MarkdownChangedByOthers);
   }

   [XFOnUIThread] public void move_nothing_when_the_text_is_changed_by_others_just_as_they_are_dropped()
   {
      DragTheRowDownAndHold();
      ChangeTheTextJustBeforeTheButtonIsReleased();
      ReleaseTheRow();
      _table.Editor.Markdown.Must().Be(MarkdownChangedByOthers);
   }

   [XFOnUIThread] public void insert_nothing_when_the_text_is_changed_by_others_just_as_they_are_clicked()
   {
      ChangeTheTextJustBeforeTheButtonIsReleased();
      _table.MarkdownAfterClicking(_table.GetRowDot(2)).Must().Be(MarkdownChangedByOthers);
   }

   const string MarkdownChangedByOthers = $"x{TableInEditor.Markdown}";

   void DragTheRowDownAndHold() => _table.DragAndHold(_table.GetRowHandle(1), _table.GetRowDot(3));
   void ReleaseTheRow() => _table.Editor.Window.ReleaseTheButton(_table.GetRowDot(3));

   ///<summary>So that the view hasn't laid out the text that it's changed to.</summary>
   void ChangeTheTextJustBeforeTheButtonIsReleased() => _table.Editor.Editor.AddHandler(InputElement.PointerReleasedEvent, (_, _) => _table.Editor.Editor.Document.Insert(0, "x"), RoutingStrategies.Tunnel);

   [XFOnUIThread] public void are_those_where_the_pointer_is_once_a_row_is_dropped()
   {
      _table.MarkdownAfterDragging(_table.GetRowHandle(1), _table.GetRowHandle(2) + new Vector(0, 3));
      _table.Editor.Window.RenderFrame();
      _table.PointedHandle.Must().Be("MoveRow 2");
   }

   [XFOnUIThread] public void are_gone_after_the_editor_has_been_taken_out_of_its_window_while_they_were_dragged()
   {
      var without = Look;
      DragTheRowDownAndHold();
      _table.Editor.Window.Content = new Panel();
      _table.Editor.Window.ReleaseTheButton(new Point(500, 400));
      _table.Editor.Window.Content = _table.Editor.Editor;
      _table.Editor.Editor.FocusTheView();
      Look.Must().Be(without);
   }

   [XFOnUIThread] public void are_beside_the_table_where_the_direction_is_from_right_to_left_too()
   {
      _table.Editor.Editor.FlowDirection = FlowDirection.RightToLeft;
      HandleAt(_table.GetRowDot(2)).Must().Be("InsertRow 2");
      HandleAt(_table.GetColumnHandle(0)).Must().Be("MoveColumn 0");
   }

   [XFOnUIThread] public void leave_the_clicks_beside_them_to_the_text() => _table.MarkdownAfterClicking(_table.GetCellCenter(2, 1)).Must().Contain("4‸");

   [XFOnUIThread] public void can_be_clicked_where_the_editor_has_no_padding()
   {
      _table.Editor.Editor.Padding = default;
      _table.Editor.Window.RenderFrame();
      var dot = _table.GetRowDot(2);
      _table.MarkdownAfterClicking(new Point(8, dot.Y)).Must().Contain("| 1 | 2 |\n| ‸ |  |\n| 3 | 4 |");
   }
}
