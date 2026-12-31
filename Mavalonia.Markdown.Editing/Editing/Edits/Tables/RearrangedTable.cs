using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits.Tables;

///<summary>A table as it is to be with the rows and columns of a <see cref="TableArrangement"/>: the ways to write it, and how it's to look.</summary>
class RearrangedTable
{
   const string EmptyCell = "  ";
   const string NewDelimiter = "---";

   readonly RenderedMarkdown _rendered;
   readonly Table _table;
   readonly TableArrangement _arrangement;
   readonly TableSource _source;

   internal RearrangedTable(RenderedMarkdown rendered, Table table, TableArrangement arrangement)
   {
      _rendered = rendered;
      _table = table;
      _arrangement = arrangement;
      _source = new TableSource(rendered.Source, table);
   }

   ///<summary>With what is written of the cells now, which may mean something else beside other cells.</summary>
   internal IReadOnlyList<MarkdownPart> MarkdownRetainingCells => Join([WriteRow(0), DelimiterRow, ..Enumerable.Range(1, _arrangement.Rows.Count - 1).Select(WriteRow)]);

   ///<summary>With the text of the cells written so that it looks as it does now beside any cell.</summary>
   internal IReadOnlyList<MarkdownPart> MarkdownWrittenAnew
   {
      get
      {
         var lines = new MarkdownOfATable([.._arrangement.Rows.Select(GetTexts)], _rendered.Dialect.OfAPart).Lines;
         return Join([[lines[0]], DelimiterRow, ..lines.Skip(2).Select(it => new MarkdownPart[] { it })]);
      }
   }

   ///<summary>How the cells are to look, row by row.</summary>
   internal IReadOnlyList<BlockLooks> Looks =>
   [
      ..from row in Enumerable.Range(0, _arrangement.Rows.Count)
        from column in Enumerable.Range(0, _arrangement.Columns.Count)
        let cell = FindCell(_arrangement.Rows[row], _arrangement.Columns[column])
        where cell is not null || !IsRetainedAsWritten(row)
        select BlockLooks.Of(new TableCell(_table.FirstCell.Containers, RenderedText.EmptyAt(0), _table, row, column, isInTheHeader: row == 0), GetText(cell))
   ];

   IReadOnlyList<MarkdownPart> Join(IEnumerable<IReadOnlyList<MarkdownPart>> lines)
   {
      var newLine = new LineBreaksInside(_rendered, _table.FirstCell.Containers).NewLine;
      return [..lines.SelectMany((line, number) => number == 0 ? line : line.Prepend(newLine))];
   }

   IReadOnlyList<MarkdownPart> WriteRow(int index) =>
      IsRetainedAsWritten(index) ? [_source.GetRow(_arrangement.Rows[index]!.Value)] : WriteLine(_arrangement.Columns.Select(it => WriteCell(_arrangement.Rows[index], it)));

   ///<summary>Whether nothing changes in the row at <paramref name="index"/>. A header has to have all of the cells, which other rows may have too few of.</summary>
   bool IsRetainedAsWritten(int index) =>
      _arrangement.Rows[index] is {} row && _arrangement.HasSameColumnsAs(_table) && (index > 0 || _table.GetCellsOfRow(row).Count() == _table.ColumnCount);

   MarkdownPart WriteCell(int? row, int? column) => row is {} rowNumber && column is {} columnNumber && _source.FindCell(rowNumber, columnNumber) is {} cell ? cell : EmptyCell;

   IReadOnlyList<MarkdownPart> DelimiterRow => WriteLine(_arrangement.Columns.Select(WriteDelimiter));

   MarkdownPart WriteDelimiter(int? column) => column is {} number && _source.FindDelimiter(number) is {} delimiter ? delimiter : NewDelimiter;

   static IReadOnlyList<MarkdownPart> WriteLine(IEnumerable<MarkdownPart> cells) => ["|", ..cells.SelectMany(it => new[] { it, "|" })];

   IReadOnlyList<FormattedText> GetTexts(int? row) => [.._arrangement.Columns.Select(column => GetText(FindCell(row, column)))];

   FormattedText GetText(TableCell? cell) => cell is null ? FormattedText.Empty : FormattedText.Of(_rendered, cell);

   ///<summary>The cell of the table as it is now. Null for one of a new row or column, and where the row has too few.</summary>
   TableCell? FindCell(int? row, int? column) => _table.Cells.FirstOrDefault(it => it.Row == row && it.Column == column);
}
