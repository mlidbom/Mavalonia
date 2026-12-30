using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Differences.Versions;

///<summary>Reads the <see cref="RenderedLine"/>s of rendered markdown.</summary>
sealed class RenderedLineReader
{
   readonly RenderedMarkdown _markdown;

   public RenderedLineReader(RenderedMarkdown markdown) => _markdown = markdown;

   public IEnumerable<RenderedLine> ReadLines()
   {
      RenderedBlock? previous = null;
      foreach(var block in _markdown.Blocks)
      {
         if(block is not TableCell cell) foreach(var line in ReadLines(block, previous)) yield return line;
         else if(!IsInSameRow(cell, previous)) yield return ReadRow(cell, previous);
         previous = block;
      }
   }

   IEnumerable<RenderedLine> ReadLines(RenderedBlock block, RenderedBlock? previous)
   {
      var appearance = new BlockAppearance(block, previous);
      return SplitLines(block).Select(it => CreateLine(_markdown.PlainText.RangeOf(it), appearance.DescribeLine(it)));
   }

   RenderedLine ReadRow(TableCell first, RenderedBlock? previous)
   {
      var cells = first.Table.Cells.Where(it => it.Row == first.Row).Select(GetWhole).ToList();
      var start = _markdown.PlainText.RangeOf(GetWhole(first)).Start;
      return CreateLine(new PlainTextRange(start, _markdown.PlainText.RangeOf(cells[^1]).End - start), new BlockAppearance(first, previous).DescribeRow(cells));
   }

   RenderedLine CreateLine(PlainTextRange range, string appearance) => new(range, _markdown.PlainText.Value.Substring(range.Start, range.Length), appearance);

   static bool IsInSameRow(TableCell cell, RenderedBlock? previous) => previous is TableCell other && other.Table == cell.Table && other.Row == cell.Row;

   static PartOfABlock GetWhole(RenderedBlock block) => new(block, 0, block.Text.Length);

   static IEnumerable<PartOfABlock> SplitLines(RenderedBlock block)
   {
      if(block is CodeBlock { IsInTheLanguageOfDiagrams: true }) return [GetWhole(block)];

      var start = 0;
      return block.Text.Value.Split('\n').Select(it =>
      {
         var line = new PartOfABlock(block, start, start + it.Length);
         start = line.End + 1;
         return line;
      });
   }
}
