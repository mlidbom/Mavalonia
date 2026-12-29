using Avalonia;
using Avalonia.Input;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Rendered.Tables;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public class The_handles_of_a_table
{
   readonly ATableInAnEditor _table = new();

   string Look => _table.InAWindow.Window.RenderFrame().Fingerprint;
   string? Pointed => _table.InAWindow.RenderedView.GetVisualDescendants().OfType<TableHandlesView>().Single().Pointed is {} handle ? $"{handle.Kind} {handle.Index}" : null;

   [XFOnUIThread] public void are_shown_while_the_pointer_is_over_the_table()
   {
      var without = Look;
      _table.PointAt(_table.CenterOfCell(1, 1));
      _table.InAWindow.Window.RenderFrame().SaveForInspectionAs("The handles of a table");
      Look.Must().NotBe(without);
   }

   [XFOnUIThread] public void are_gone_once_the_pointer_is_elsewhere()
   {
      var without = Look;
      _table.PointAt(_table.CenterOfCell(1, 1)).PointAt(new Point(500, 400));
      Look.Must().Be(without);
   }

   [XFOnUIThread] public void are_beside_the_table_where_the_pointer_is_on_them()
   {
      _table.PointAt(_table.DotOfRow(1));
      Pointed.Must().Be("InsertRow 1");
      _table.PointAt(_table.DotOfColumn(2));
      Pointed.Must().Be("InsertColumn 2");
      _table.PointAt(_table.HandleOfRow(0));
      Pointed.Must().Be("MoveRow 0");
      _table.PointAt(_table.HandleOfColumn(1));
      Pointed.Must().Be("MoveColumn 1");
   }

   [XFOnUIThread] public void insert_a_row_where_they_are_clicked() => _table.MarkdownAfterClicking(_table.DotOfRow(2)).Must().Be("a\n\n| b | c |\n|---|---|\n| 1 | 2 |\n| ‸ |  |\n| 3 | 4 |");
   [XFOnUIThread] public void insert_a_row_after_the_last() => _table.MarkdownAfterClicking(_table.DotOfRow(3)).Must().Be("a\n\n| b | c |\n|---|---|\n| 1 | 2 |\n| 3 | 4 |\n| ‸ |  |");
   [XFOnUIThread] public void insert_a_column_where_they_are_clicked() => _table.MarkdownAfterClicking(_table.DotOfColumn(1)).Must().Be("a\n\n| b | ‸ | c |\n|---|---|---|\n| 1 |  | 2 |\n| 3 |  | 4 |");

   [XFOnUIThread] public void insert_nothing_when_the_button_is_released_elsewhere()
   {
      var before = _table.InAWindow.Markdown;
      _table.MarkdownAfterDragging(_table.DotOfRow(2), new Point(400, 400)).Must().Be(before);
   }

   [XFOnUIThread] public void move_a_row_that_is_dragged_down() => _table.MarkdownAfterDragging(_table.HandleOfRow(1), _table.DotOfRow(3)).Must().Be("a\n\n| b | c |\n|---|---|\n| 3 | 4 |\n| 1‸ | 2 |");
   [XFOnUIThread] public void move_a_row_that_is_dragged_up() => _table.MarkdownAfterDragging(_table.HandleOfRow(2), _table.DotOfRow(0)).Must().Be("a\n\n| 3 | 4 |\n|---|---|\n| b | c |\n| 1‸ | 2 |");
   [XFOnUIThread] public void move_a_column_that_is_dragged() => _table.MarkdownAfterDragging(_table.HandleOfColumn(0), _table.DotOfColumn(2)).Must().Be("a\n\n| c | b |\n|---|---|\n| 2 | 1‸ |\n| 4 | 3 |");
   [XFOnUIThread] public void move_a_row_that_is_dragged_past_the_table() => _table.MarkdownAfterDragging(_table.HandleOfRow(1), new Point(500, 500)).Must().Be("a\n\n| b | c |\n|---|---|\n| 3 | 4 |\n| 1‸ | 2 |");

   [XFOnUIThread] public void move_nothing_when_they_are_dropped_beside_where_they_were()
   {
      var before = _table.InAWindow.Markdown;
      _table.MarkdownAfterDragging(_table.HandleOfRow(1), _table.DotOfRow(2)).Must().Be(before);
      _table.InAWindow.Editor.Document.UndoStack.CanUndo.Must().BeFalse();
   }

   [XFOnUIThread] public void move_nothing_when_Escape_is_pressed_while_they_are_dragged()
   {
      var before = _table.InAWindow.Markdown;
      var (from, to) = (_table.HandleOfRow(1), _table.DotOfRow(3));
      _table.PointAt(from);
      _table.InAWindow.Window.DragAndHold(from, to);
      _table.Press(PhysicalKey.Escape);
      _table.InAWindow.Window.ReleaseTheButton(to);
      _table.InAWindow.Markdown.Must().Be(before);
   }

   [XFOnUIThread] public void move_nothing_when_the_text_is_changed_by_others_meanwhile()
   {
      var (from, to) = (_table.HandleOfRow(1), _table.DotOfRow(3));
      _table.PointAt(from);
      _table.InAWindow.Window.DragAndHold(from, to);
      _table.InAWindow.Editor.Document.Insert(0, "x");
      _table.InAWindow.Window.RenderFrame();
      _table.InAWindow.Window.ReleaseTheButton(to);
      _table.InAWindow.Markdown.Must().Be("xa\n\n| b | c |\n|---|---|\n| 1‸ | 2 |\n| 3 | 4 |");
   }

   [XFOnUIThread] public void leave_the_clicks_beside_them_to_the_text() => _table.MarkdownAfterClicking(_table.CenterOfCell(2, 1)).Must().Contain("4‸");
   [XFOnUIThread] public void can_be_clicked_where_the_editor_has_no_padding()
   {
      _table.InAWindow.Editor.Padding = default;
      _table.InAWindow.Window.RenderFrame();
      var dot = _table.DotOfRow(2);
      _table.MarkdownAfterClicking(new Point(8, dot.Y)).Must().Contain("| 1 | 2 |\n| ‸ |  |\n| 3 | 4 |");
   }
}
