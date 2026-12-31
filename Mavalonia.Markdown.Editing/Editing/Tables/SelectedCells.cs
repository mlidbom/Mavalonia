using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Tables;

///<summary>The rows and columns of a table that are selected: from those of the cell that the selection starts in to those of the cell that it ends in, or those of the cell that the caret is in.</summary>
public sealed record SelectedCells(Table Table, int FirstRow, int RowCount, int FirstColumn, int ColumnCount)
{
   ///<summary>Null when <paramref name="selected"/> isn't all in one table.</summary>
   internal static SelectedCells? FindIn(RenderedRange selected)
   {
      if(selected is not { Start.Block: TableCell start, End.Block: TableCell end } || start.Table != end.Table) return null;

      var firstColumn = Math.Min(start.Column, end.Column); // The selection may end in a column before the one that it starts in, further down.
      return new SelectedCells(start.Table, start.Row, end.Row - start.Row + 1, firstColumn, Math.Max(start.Column, end.Column) - firstColumn + 1);
   }
}
