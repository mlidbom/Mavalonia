using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Controls.Rendered.Tables;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

///<summary>An editor in a window with a table in it, and where that is shown.</summary>
class TableInEditor
{
   internal const string Markdown = "a\n\n| b | c |\n|---|---|\n| 1‸ | 2 |\n| 3 | 4 |";

   ///<summary>How far outside the table its handles are.</summary>
   const double HandleDistance = 7;

   internal TableInEditor(string markdown = Markdown) => Editor = new EditorInAWindow(markdown);

   internal EditorInAWindow Editor { get; }

   ///<summary>The first in the document.</summary>
   TableLayout Table
   {
      get
      {
         Editor.Window.RenderFrame();
         var firstCell = Editor.RenderedView.Editor!.Rendered.Blocks.OfType<TableCell>().First();
         var inFirstCell = Editor.RenderedView.Layout.LineOf(RenderedPosition.AtTheStartOf(firstCell)).Bounds.Center;
         return Editor.RenderedView.Layout.FindTable(inFirstCell, margin: 0)!;
      }
   }

   Point ToWindow(double x, double y) => Editor.Window.PointOf(Editor.RenderedView, new Point(x, y));

   ///<summary>Where a row can be inserted as row number <paramref name="index"/>.</summary>
   internal Point GetRowDot(int index) => ToWindow(Table.Bounds.Left - HandleDistance, Table.Rows.Edges[index]);

   ///<summary>Where a column can be inserted as column number <paramref name="index"/>.</summary>
   internal Point GetColumnDot(int index) => ToWindow(Table.Columns.Edges[index], Table.Bounds.Top - HandleDistance);

   ///<summary>What row number <paramref name="row"/> is moved by.</summary>
   internal Point GetRowHandle(int row) => ToWindow(Table.Bounds.Left - HandleDistance, Table.Rows.GetMiddle(row));

   ///<summary>What column number <paramref name="column"/> is moved by.</summary>
   internal Point GetColumnHandle(int column) => ToWindow(Table.Columns.GetMiddle(column), Table.Bounds.Top - HandleDistance);

   internal Point GetCellCenter(int row, int column) => ToWindow(Table.Columns.GetMiddle(column), Table.Rows.GetMiddle(row));

   internal TableInEditor PointAt(Point point)
   {
      Editor.Window.MoveThePointerTo(point);
      return this;
   }

   ///<summary>Drags what is at <paramref name="from"/>, and doesn't release the button.</summary>
   internal void DragAndHold(Point from, Point to)
   {
      PointAt(from);
      Editor.Window.DragAndHold(from, to);
   }

   internal string MarkdownAfterClicking(Point point)
   {
      PointAt(point);
      Editor.Window.Click(point);
      return Editor.Markdown;
   }

   internal string MarkdownAfterDragging(Point from, Point to)
   {
      PointAt(from);
      Editor.Window.Drag(from, to);
      return Editor.Markdown;
   }

   TableHandlesView HandlesView => Editor.RenderedView.GetVisualDescendants().OfType<TableHandlesView>().Single();

   ///<summary>What the handle does that the pointer is on, or that is dragged, such as <c>InsertRow 1</c>. Null when there is none.</summary>
   internal string? PointedHandle => HandlesView.PointedHandle is {} handle ? $"{handle.Kind} {handle.Index}" : null;

   ///<summary>What the tooltip says that is shown: the text of each part of it. Null when none is.</summary>
   internal string? Tip => ToolTip.GetIsOpen(HandlesView) ? string.Join(" | ", ((Control)ToolTip.GetTip(HandlesView)!).GetSelfAndVisualDescendants().OfType<TextBlock>().Select(it => it.Text)) : null;

   ///<summary>The <see cref="Tip"/> once the pointer has rested at <paramref name="point"/>, or null when there is still none after two seconds.</summary>
   internal async Task<string?> GetTipAt(Point point)
   {
      PointAt(point);
      await WaitUntil(() => Tip is not null);
      return Tip;
   }

   ///<summary>Waits until <paramref name="isTrue"/>, or for two seconds, as what is shown after a while is shown by a timer.</summary>
   internal static async Task WaitUntil(Func<bool> isTrue)
   {
      for(var time = 0; time < 200 && !isTrue(); time++) await Task.Delay(10);
   }
}
