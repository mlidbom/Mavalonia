using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Layouts;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>Where the handles of a table are: just outside its left and its upper edge.</summary>
class TableHandles
{
   ///<summary>How far from the middle of a handle the pointer can be and still be on it, where text has a font size of 14.</summary>
   internal const double Radius = 8;

   ///<summary>From the edge of the table to the middle of a handle, where text has a font size of 14.</summary>
   const double DistanceFromTable = 7;

   ///<summary>How far outside the table its handles reach, where text has a font size of 14.</summary>
   internal const double Margin = DistanceFromTable + Radius;

   readonly MarkdownAppearance _appearance;

   internal TableHandles(TableLayout layout, MarkdownAppearance appearance)
   {
      Layout = layout;
      _appearance = appearance;
      InsertionHandles =
      [
         ..layout.Rows.Edges.Select((edge, index) => new TableHandle(TableHandleKind.InsertRow, index, new Point(RowHandleX, edge))),
         ..layout.Columns.Edges.Select((edge, index) => new TableHandle(TableHandleKind.InsertColumn, index, new Point(edge, ColumnHandleY)))
      ];
   }

   ///<summary>The table.</summary>
   internal TableLayout Layout { get; }

   ///<summary>One for each place where a row or a column can be inserted.</summary>
   internal IReadOnlyList<TableHandle> InsertionHandles { get; }

   ///<summary>Those that move the row and the column that <paramref name="point"/> is in, or is beside.</summary>
   internal IEnumerable<TableHandle> GetMoveHandlesAt(Point point)
   {
      if(Layout.Rows.FindIndex(point.Y) is {} row) yield return new TableHandle(TableHandleKind.MoveRow, row, new Point(RowHandleX, Layout.Rows.GetMiddle(row)));
      if(Layout.Columns.FindIndex(point.X) is {} column) yield return new TableHandle(TableHandleKind.MoveColumn, column, new Point(Layout.Columns.GetMiddle(column), ColumnHandleY));
   }

   ///<summary>The handle nearest to <paramref name="point"/>. Null when that is on none.</summary>
   internal TableHandle? Find(Point point) =>
      InsertionHandles.Concat(GetMoveHandlesAt(point))
                      .Where(it => Point.Distance(it.Center, point) <= _appearance.Scaled(Radius))
                      .OrderBy(it => Point.Distance(it.Center, point))
                      .Select(it => (TableHandle?)it)
                      .FirstOrDefault();

   ///<summary>The number of the edge between rows, or for the handle of a column between columns, where what <paramref name="moved"/> moves comes when it's dropped at <paramref name="point"/>.</summary>
   internal int GetDropEdge(TableHandle moved, Point point) => GetTracks(moved).GetNearestEdge(moved.IsForRow ? point.Y : point.X);

   ///<summary>The number that the row or column that <paramref name="moved"/> moves has once it's dropped at <paramref name="point"/>.</summary>
   internal int GetDropIndex(TableHandle moved, Point point)
   {
      var edge = GetDropEdge(moved, point);
      return edge > moved.Index ? edge - 1 : edge; // The edges after it are one less once it's taken away.
   }

   ///<summary>The line across the table along an edge between rows, or, for the handle of a column, between columns.</summary>
   internal (Point Start, Point End) GetEdgeLine(TableHandle handle, int edge)
   {
      var (position, bounds) = (GetTracks(handle).Edges[edge], Layout.Bounds);
      return handle.IsForRow
                ? (new Point(bounds.Left, position), new Point(bounds.Right, position))
                : (new Point(position, bounds.Top), new Point(position, bounds.Bottom));
   }

   ///<summary>All of the row or the column that <paramref name="handle"/> moves.</summary>
   internal Rect GetMovedBounds(TableHandle handle)
   {
      var (tracks, bounds) = (GetTracks(handle), Layout.Bounds);
      var (start, length) = (tracks.Edges[handle.Index], tracks.GetLength(handle.Index));
      return handle.IsForRow ? new Rect(bounds.Left, start, bounds.Width, length) : new Rect(start, bounds.Top, length, bounds.Height);
   }

   TableTracks GetTracks(TableHandle handle) => handle.IsForRow ? Layout.Rows : Layout.Columns;

   double RowHandleX => GetHandlePosition(tableEdge: Layout.Columns.Start);
   double ColumnHandleY => GetHandlePosition(tableEdge: Layout.Rows.Start);

   ///<summary>Inside the view, also where there is no room for the handle beside the table.</summary>
   double GetHandlePosition(double tableEdge) => Math.Max(_appearance.Scaled(Radius), tableEdge - _appearance.Scaled(DistanceFromTable));
}
