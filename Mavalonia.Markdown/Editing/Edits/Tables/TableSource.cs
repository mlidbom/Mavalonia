using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Tables;

///<summary>Where the rows of a table are in the markdown, and the cells of each.</summary>
class TableSource
{
   readonly string _markdown;
   readonly Table _table;

   ///<summary>That of the header, then that of the delimiter row under it, then those of the other rows.</summary>
   readonly IReadOnlyList<SourceRange> _lines;

   internal TableSource(string markdown, Table table)
   {
      _markdown = markdown;
      _table = table;
      _lines = [..markdown.StartsOfLinesFrom(markdown.StartOfLineAt(table.Source.Start)).Take(table.RowCount + 1).Select(GetLine)];
   }

   ///<summary>Without the prefixes of the containers that the table is in, and the spaces after those.</summary>
   SourceRange GetLine(int startOfLine)
   {
      var start = Math.Max(_table.Source.Start, _markdown.SkipSpaces(_table.FirstCell.Containers.EndOfTheirPrefixes(_markdown, startOfLine)));
      return new SourceRange(start, _markdown.EndOfLineAt(start));
   }

   SourceRange DelimiterRow => _lines[1];

   ///<summary>All that is written of row number <paramref name="row"/>.</summary>
   internal SourceRange GetRow(int row) => _lines[row == 0 ? 0 : row + 1];

   ///<summary>What is between the pipes around a cell, or as far as the end of the line where there is no pipe. Null when the row has too few cells to have that one.</summary>
   internal SourceRange? FindCell(int row, int column)
   {
      var line = GetRow(row);
      var start = GetStartOfFirstCell(line);
      foreach(var cell in _table.GetCellsOfRow(row))
      {
         var range = new SourceRange(start, FindPipe(Math.Max(start, cell.Text.Source.End), line.End) ?? line.End);
         if(cell.Column == column) return range;

         start = Math.Min(range.End + 1, line.End);
      }

      return null;
   }

   ///<summary>What is under the header of a column, such as <c>:---</c>, which says how the column is aligned. Null when nothing is.</summary>
   internal SourceRange? FindDelimiter(int column)
   {
      var start = GetStartOfFirstCell(DelimiterRow);
      for(var number = 0; start < DelimiterRow.End; number++)
      {
         var delimiter = new SourceRange(start, FindPipe(start, DelimiterRow.End) ?? DelimiterRow.End);
         if(number == column) return delimiter.In(_markdown).Contains('-', StringComparison.Ordinal) ? delimiter : null;

         start = delimiter.End + 1;
      }

      return null;
   }

   int GetStartOfFirstCell(SourceRange line) => line.Length > 0 && _markdown[line.Start] == '|' ? line.Start + 1 : line.Start;

   ///<summary>The first pipe that isn't escaped.</summary>
   int? FindPipe(int start, int end)
   {
      for(var offset = start; offset < end; offset++)
         if(_markdown[offset] == '|' && !_markdown.HasUnescapedBackslashBefore(offset)) return offset;

      return null;
   }
}
