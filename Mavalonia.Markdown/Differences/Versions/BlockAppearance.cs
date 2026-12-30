using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Differences.Versions;

///<summary>Describes how the lines of a block look, for <see cref="RenderedLine.Appearance"/>.</summary>
sealed class BlockAppearance
{
   readonly RenderedBlock _block;
   readonly RenderedBlock? _previous;

   ///<param name="block">Has the lines. For a row of a table, its first cell.</param>
   ///<param name="previous">The block before it, which determines whether the <paramref name="block"/> has the marker of a list item before it.</param>
   public BlockAppearance(RenderedBlock block, RenderedBlock? previous) => (_block, _previous) = (block, previous);

   IReadOnlyList<StretchOfText> Stretches => field ??= [.._block.Text.StretchesOfTheSameFormatting];

   public string DescribeLine(PartOfABlock line) => DescribeBlock(isFirstLine: line.Start == 0) + DescribeText(line, Stretches);

   ///<param name="cells">All that is in each cell of the row.</param>
   public string DescribeRow(IEnumerable<PartOfABlock> cells) =>
      DescribeBlock(isFirstLine: true) + string.Join('\n', cells.Select(it => DescribeText(it, it.Block.Text.StretchesOfTheSameFormatting)));

   string DescribeBlock(bool isFirstLine) => $"{string.Concat(_block.Containers.OutermostFirst.Select(it => DescribeContainer(it, isFirstLine)))}{DescribeKind()}\n";

   string DescribeContainer(BlockContainer container, bool isFirstLine)
   {
      var kind = container switch
      {
         Alert alert               => $"{alert.Kind}",
         ListItem { Number: null } => "bulleted",
         ListItem                  => "numbered", // Not by which number, which changes with each item that is added before it.
         _                         => container.GetType().Name
      };
      return isFirstLine && _previous?.IsInside(container) != true ? $"first of {kind}, " : $"{kind}, ";
   }

   string DescribeKind() => _block switch
   {
      Heading heading => $"heading {heading.Level}",
      CodeBlock code  => $"code {code.Language}",
      TableCell cell  => cell.IsInTheHeader ? "header" : "row",
      _               => _block.GetType().Name
   };

   ///<param name="line">A part of a block.</param>
   ///<param name="stretches">Those of the block.</param>
   static string DescribeText(PartOfABlock line, IEnumerable<StretchOfText> stretches)
   {
      return string.Concat(stretches.Where(it => it.Start < line.End && it.Start + it.Length > line.Start).Select(DescribeStretch));

      string DescribeStretch(StretchOfText stretch)
      {
         var (start, end) = (Math.Max(line.Start, stretch.Start), Math.Min(line.End, stretch.Start + stretch.Length));
         var formatting = stretch.Formatting;
         return $"[{formatting.Formats} {formatting.Link?.Target} {formatting.Image?.Source} {formatting.IsShownAsSource}]{line.Block.Text.Value[start..end]}";
      }
   }
}
