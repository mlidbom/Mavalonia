using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Layouts;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>Where the handles of a table are: just outside its left and its upper edge.</summary>
class TableHandles
{
   ///<summary>How far from the middle of a handle the pointer can be and still be on it, where text has a font size of 14.</summary>
   internal const double Radius = 8;

   ///<summary>From the edge of the table to the middle of a handle, where text has a font size of 14.</summary>
   const double DistanceFromTheTable = 7;

   ///<summary>How far outside the table its handles reach, where text has a font size of 14.</summary>
   internal const double Margin = DistanceFromTheTable + Radius;

   readonly TableLayout _table;
   readonly MarkdownAppearance _appearance;

   internal TableHandles(TableLayout table, MarkdownAppearance appearance)
   {
      _table = table;
      _appearance = appearance;
      Insertions =
      [
         ..table.EdgesOfRows.Select((edge, index) => new TableHandle(TableHandleKind.InsertRow, index, new Point(XOfThoseOfRows, edge))),
         ..table.EdgesOfColumns.Select((edge, index) => new TableHandle(TableHandleKind.InsertColumn, index, new Point(edge, YOfThoseOfColumns)))
      ];
   }

   ///<summary>One for each place where a row or a column can be inserted.</summary>
   internal IReadOnlyList<TableHandle> Insertions { get; }

   ///<summary>Those that move the row and the column that <paramref name="point"/> is in, or is beside.</summary>
   internal IEnumerable<TableHandle> GetMovesAt(Point point)
   {
      if(FindIndex(_table.EdgesOfRows, point.Y) is {} row) yield return new TableHandle(TableHandleKind.MoveRow, row, new Point(XOfThoseOfRows, MiddleOf(_table.EdgesOfRows, row)));
      if(FindIndex(_table.EdgesOfColumns, point.X) is {} column) yield return new TableHandle(TableHandleKind.MoveColumn, column, new Point(MiddleOf(_table.EdgesOfColumns, column), YOfThoseOfColumns));
   }

   ///<summary>The handle nearest to <paramref name="point"/>. Null when that is on none.</summary>
   internal TableHandle? Find(Point point) =>
      Insertions.Concat(GetMovesAt(point))
                .Where(it => Point.Distance(it.Center, point) <= _appearance.Scaled(Radius))
                .OrderBy(it => Point.Distance(it.Center, point))
                .Select(it => (TableHandle?)it)
                .FirstOrDefault();

   ///<summary>The number of the edge between rows, or for a handle of a column between columns, that is nearest to <paramref name="point"/>: where what <paramref name="moved"/> moves is dropped there.</summary>
   internal int GetNearestEdge(TableHandle moved, Point point)
   {
      var (edges, position) = moved.IsOfARow ? (_table.EdgesOfRows, point.Y) : (_table.EdgesOfColumns, point.X);
      return Enumerable.Range(0, edges.Count).MinBy(it => Math.Abs(edges[it] - position));
   }

   ///<summary>The line across the table along an edge between rows, or, for a handle of a column, between columns.</summary>
   internal (Point Start, Point End) GetLineAlong(int edge, TableHandle handle)
   {
      var bounds = _table.Bounds;
      if(handle.IsOfARow) return (new Point(bounds.Left, _table.EdgesOfRows[edge]), new Point(bounds.Right, _table.EdgesOfRows[edge]));
      return (new Point(_table.EdgesOfColumns[edge], bounds.Top), new Point(_table.EdgesOfColumns[edge], bounds.Bottom));
   }

   ///<summary>All of the row or the column that <paramref name="handle"/> moves.</summary>
   internal Rect GetBoundsOfWhatMoves(TableHandle handle)
   {
      var bounds = _table.Bounds;
      var edges = handle.IsOfARow ? _table.EdgesOfRows : _table.EdgesOfColumns;
      var (start, length) = (edges[handle.Index], edges[handle.Index + 1] - edges[handle.Index]);
      return handle.IsOfARow ? new Rect(bounds.Left, start, bounds.Width, length) : new Rect(start, bounds.Top, length, bounds.Height);
   }

   ///<summary>Inside the view, also where there is no room for them beside the table.</summary>
   double XOfThoseOfRows => Math.Max(_appearance.Scaled(Radius), _table.Bounds.Left - _appearance.Scaled(DistanceFromTheTable));
   double YOfThoseOfColumns => Math.Max(_appearance.Scaled(Radius), _table.Bounds.Top - _appearance.Scaled(DistanceFromTheTable));

   ///<summary>The number of the row or column that <paramref name="position"/> is in. Null when it's outside of all of them.</summary>
   static int? FindIndex(IReadOnlyList<double> edges, double position)
   {
      for(var index = 0; index < edges.Count - 1; index++)
         if(edges[index] <= position && position < edges[index + 1]) return index;

      return null;
   }

   static double MiddleOf(IReadOnlyList<double> edges, int index) => (edges[index] + edges[index + 1]) / 2;
}
