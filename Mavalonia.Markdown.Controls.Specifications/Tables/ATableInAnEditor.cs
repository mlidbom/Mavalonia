using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

///<summary>An editor in a window with a table in it, and where that is shown.</summary>
class ATableInAnEditor
{
   internal const string Markdown = "a\n\n| b | c |\n|---|---|\n| 1‸ | 2 |\n| 3 | 4 |";

   ///<summary>How far outside the table its handles are.</summary>
   const double DistanceOfTheHandles = 7;

   internal ATableInAnEditor(string markdown = Markdown) => InAWindow = new EditorInAWindow(markdown);

   internal EditorInAWindow InAWindow { get; }

   TableLayout Table
   {
      get
      {
         InAWindow.Window.RenderFrame();
         var firstCell = InAWindow.RenderedView.Editor!.Rendered.Blocks.OfType<TableCell>().First();
         var inTheFirstCell = InAWindow.RenderedView.Layout.LineOf(RenderedPosition.AtTheStartOf(firstCell)).Bounds.Center;
         return InAWindow.RenderedView.Layout.FindTable(inTheFirstCell, margin: 0)!;
      }
   }

   Point InTheWindow(double x, double y) => InAWindow.Window.PointOf(InAWindow.RenderedView, new Point(x, y));

   ///<summary>Where a row can be inserted as row number <paramref name="index"/>.</summary>
   internal Point DotOfRow(int index) => InTheWindow(Table.Bounds.Left - DistanceOfTheHandles, Table.EdgesOfRows[index]);

   ///<summary>Where a column can be inserted as column number <paramref name="index"/>.</summary>
   internal Point DotOfColumn(int index) => InTheWindow(Table.EdgesOfColumns[index], Table.Bounds.Top - DistanceOfTheHandles);

   ///<summary>What row number <paramref name="row"/> is moved by.</summary>
   internal Point HandleOfRow(int row) => InTheWindow(Table.Bounds.Left - DistanceOfTheHandles, (Table.EdgesOfRows[row] + Table.EdgesOfRows[row + 1]) / 2);

   ///<summary>What column number <paramref name="column"/> is moved by.</summary>
   internal Point HandleOfColumn(int column) => InTheWindow((Table.EdgesOfColumns[column] + Table.EdgesOfColumns[column + 1]) / 2, Table.Bounds.Top - DistanceOfTheHandles);

   internal Point CenterOfCell(int row, int column) => InTheWindow((Table.EdgesOfColumns[column] + Table.EdgesOfColumns[column + 1]) / 2, (Table.EdgesOfRows[row] + Table.EdgesOfRows[row + 1]) / 2);

   internal ATableInAnEditor PointAt(Point point)
   {
      InAWindow.Window.MoveThePointerTo(point);
      return this;
   }

   internal string MarkdownAfterClicking(Point point)
   {
      PointAt(point);
      InAWindow.Window.Click(point);
      return InAWindow.Markdown;
   }

   internal string MarkdownAfterDragging(Point from, Point to)
   {
      PointAt(from);
      InAWindow.Window.Drag(from, to);
      return InAWindow.Markdown;
   }

   ///<summary>What the tooltip says that is shown: the text of each part of it. Null when none is.</summary>
   internal string? Tip => ToolTip.GetIsOpen(InAWindow.RenderedView) ? string.Join(" | ", ((Control)ToolTip.GetTip(InAWindow.RenderedView)!).GetSelfAndVisualDescendants().OfType<TextBlock>().Select(it => it.Text)) : null;

   ///<summary>Waits until <paramref name="isTrue"/>, or for two seconds, as what is shown after a while is shown by a timer.</summary>
   internal static async Task WaitUntil(Func<bool> isTrue)
   {
      for(var time = 0; time < 200 && !isTrue(); time++) await Task.Delay(10);
   }

   internal void Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None) => InAWindow.Press(key, modifiers);
}
