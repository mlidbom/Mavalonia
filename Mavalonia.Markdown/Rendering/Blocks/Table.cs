using JetBrains.Annotations;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>A table. Its cells are the blocks: a table as such has no text.</summary>
public class Table
{
   readonly List<TableCell> _cells = [];

   internal Table(SourceRange source, int rowCount)
   {
      Source = source;
      RowCount = rowCount;
   }

   ///<summary>The whole of the table in the markdown.</summary>
   internal SourceRange Source { get; }

   ///<summary>The cells, row by row.</summary>
   [PublicAPI]
   public IReadOnlyList<TableCell> Cells => _cells;

   [PublicAPI]
   public TableCell FirstCell => _cells[0];
   internal TableCell LastCell => _cells[^1];

   ///<summary>How many rows it has, with the header.</summary>
   [PublicAPI]
   public int RowCount { get; }

   [PublicAPI]
   public int ColumnCount => _cells.Max(it => it.Column) + 1;

   internal void Add(TableCell cell) => _cells.Add(cell);

   ///<summary>Those that are written in row number <paramref name="row"/>, which may be fewer than the table has columns.</summary>
   internal IEnumerable<TableCell> GetCellsOfRow(int row) => _cells.Where(it => it.Row == row);

   ///<summary>The cell in <paramref name="row"/> and <paramref name="column"/>, or, where there is none, the last before it.</summary>
   internal TableCell GetNearestCell(int row, int column) => _cells.LastOrDefault(it => it.Row < row || (it.Row == row && it.Column <= column)) ?? FirstCell;

   ///<summary>The cell of the row after that of <paramref name="cell"/>, in the same column. Null when there is none.</summary>
   internal TableCell? CellBelow(TableCell cell) => _cells.FirstOrDefault(it => it.Row == cell.Row + 1 && it.Column == cell.Column);
}
