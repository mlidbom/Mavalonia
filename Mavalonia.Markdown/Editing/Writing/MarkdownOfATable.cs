using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes a table as markdown. Its first row becomes the header.</summary>
///<remarks>
/// What looks right in a cell by itself may not in its row: a backtick in one cell and another in the next make code of what is between them. So it's the whole table that is verified.
/// </remarks>
class MarkdownOfATable
{
   readonly IReadOnlyList<IReadOnlyList<FormattedText>> _rows;
   readonly int _columnCount;
   readonly MarkdownDialect _dialect;

   ///<param name="rows">The cells of each row.</param>
   ///<param name="dialect">What the table is read as: with the images that are in its cells.</param>
   internal MarkdownOfATable(IReadOnlyList<IReadOnlyList<FormattedText>> rows, MarkdownDialect dialect)
   {
      _dialect = dialect;
      _columnCount = rows.Max(it => it.Count);
      _rows = [..rows.Select(row => (IReadOnlyList<FormattedText>)[..row, ..Enumerable.Repeat(FormattedText.Empty, _columnCount - row.Count)])];
   }

   internal static string WithEmptyCells(int columnCount, int rowCount)
   {
      IReadOnlyList<FormattedText> row = [..Enumerable.Repeat(FormattedText.Empty, columnCount)];
      return string.Join('\n', new MarkdownOfATable([..Enumerable.Repeat(row, rowCount)], MarkdownDialect.ForEditing).Lines);
   }

   internal IReadOnlyList<string> Lines => WaysToWriteACell.Select(LinesWithCells).FirstOrDefault(LooksRight) ?? LinesWithCells(WithoutFormatting);

   IEnumerable<Func<FormattedText, string>> WaysToWriteACell => [it => MarkdownOfText.InACell(it, _dialect), it => InlineMarkdownWriter.PreferredWayToWrite(it.WithPunctuationOutsideSourceEscaped)];

   static string WithoutFormatting(FormattedText cell) => cell.WithoutFormatting.WithPunctuationEscaped.MarkdownWithoutFormatting;

   IReadOnlyList<string> LinesWithCells(Func<FormattedText, string> markdownOf)
   {
      return [LineOf(_rows[0]), "|" + string.Concat(Enumerable.Repeat("---|", _columnCount)), .._rows.Skip(1).Select(LineOf)];

      string LineOf(IReadOnlyList<FormattedText> cells) => "|" + string.Concat(cells.Select(it => $" {markdownOf(it)} |"));
   }

   bool LooksRight(IReadOnlyList<string> lines)
   {
      IReadOnlyList<FormattedText> cells = [.._rows.SelectMany(it => it)];
      var blocks = RenderedMarkdown.Of(string.Join('\n', lines), _dialect).Blocks;
      return blocks.Count == cells.Count && blocks.Zip(cells).All(it => it.First is TableCell && it.Second.LooksLike(it.First.Text));
   }
}
