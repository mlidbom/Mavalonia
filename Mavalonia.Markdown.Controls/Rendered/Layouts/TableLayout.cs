using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Lays out a table: each column as wide as its widest cell, whose lines are no longer than those of other text, or, when the table would be too wide, the widest of them narrower, so that they are as wide as each other.</summary>
class TableLayout
{
   readonly Table _table;
   readonly MarkdownAppearance _appearance;
   readonly TextLayouts _texts;
   readonly List<BlockLayout> _cells = [];
   readonly List<double> _edgesOfRows;

   internal TableLayout(Table table, MarkdownAppearance appearance, TextLayouts texts, Point topLeft, double widthAvailable)
   {
      _table = table;
      _appearance = appearance;
      _texts = texts;
      Bottom = topLeft.Y;

      _edgesOfRows = [Bottom];

      var widths = WidthsOfColumns(widthAvailable);
      EdgesOfColumns = [topLeft.X, ..Enumerable.Range(1, widths.Count).Select(it => topLeft.X + widths.Take(it).Sum())];
      for(var row = 0; row < table.RowCount; row++)
      {
         if(table.CellsOfRow(row).ToList() is { Count: > 0 } cells) LayOut(cells, topLeft.X, widths);
         _edgesOfRows.Add(Bottom);
      }
   }

   internal Table Table => _table;

   internal Rect Bounds => new(new Point(EdgesOfColumns[0], EdgesOfRows[0]), new Point(EdgesOfColumns[^1], EdgesOfRows[^1]));

   ///<summary>Where each row starts, from the top down, and then where the last of them ends.</summary>
   internal IReadOnlyList<double> EdgesOfRows => _edgesOfRows;

   ///<summary>Where each column starts, from the left, and then where the last of them ends.</summary>
   internal IReadOnlyList<double> EdgesOfColumns { get; }

   internal IReadOnlyList<BlockLayout> Cells => _cells;

   internal double Bottom { get; private set; }

   internal double BaselineOfTheFirstRow => _cells[0].BaselineOfTheFirstLine;

   double HorizontalPadding => _appearance.Scaled(9);
   double VerticalPadding => _appearance.Scaled(4);

   IReadOnlyList<double> WidthsOfColumns(double widthAvailable)
   {
      var wanted = Enumerable.Range(0, _table.ColumnCount).Select(WidthWantedBy).ToList();
      var widest = WidestAColumnMayBe(wanted, widthAvailable);

      return [..wanted.Select(it => Math.Min(it, widest))];

      double WidthWantedBy(int column) => _table.Cells.Where(it => it.Column == column).Max(it => _texts.Of(it, new WidthLimits(OfLines: _texts.MaxLineWidth, OfImages: double.PositiveInfinity)).WidthIncludingTrailingWhitespace) + 2 * HorizontalPadding + 1;
   }

   ///<summary>What the narrower columns leave of their share is there for the wider ones.</summary>
   static double WidestAColumnMayBe(IReadOnlyList<double> wanted, double widthAvailable)
   {
      var left = widthAvailable;
      foreach(var (number, width) in wanted.Order().Index())
      {
         var share = left / (wanted.Count - number);
         if(width > share) return Math.Max(0, share);

         left -= width;
      }

      return double.PositiveInfinity;
   }

   void LayOut(IReadOnlyList<TableCell> row, double left, IReadOnlyList<double> widths)
   {
      var texts = row.Select(it => _texts.Of(it, WidthLimits.OfAll(Math.Max(1, widths[it.Column] - 2 * HorizontalPadding)))).ToList();
      var height = texts.Max(it => it.Height) + 2 * VerticalPadding;

      foreach(var (cell, text) in row.Zip(texts)) _cells.Add(LayOut(cell, text, new Rect(left + widths.Take(cell.Column).Sum(), Bottom, widths[cell.Column], height)));

      Bottom += height;
   }

   BlockLayout LayOut(TableCell cell, LaidOutText text, Rect bounds) => new(cell, bounds, text, bounds.TopLeft + new Point(HorizontalPadding, VerticalPadding), _appearance);
}
