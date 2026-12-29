namespace Mavalonia.Markdown.Controls.Menus;

///<summary>How large a table is.</summary>
///<param name="ColumnCount">How many columns it has.</param>
///<param name="RowCount">How many rows it has, with the header.</param>
readonly record struct TableSize(int ColumnCount, int RowCount)
{
   ///<summary>The size, but no larger than <paramref name="largest"/>, and with one row and one column at least.</summary>
   internal TableSize ClampTo(TableSize largest) => new(Math.Clamp(ColumnCount, 1, largest.ColumnCount), Math.Clamp(RowCount, 1, largest.RowCount));

   internal string Description => $"{FormatCount(ColumnCount, "column")}, {FormatCount(RowCount, "row")} with the header";

   static string FormatCount(int count, string singular) => count == 1 ? $"1 {singular}" : $"{count} {singular}s";
}
