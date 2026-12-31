using System.Text;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing;

///<summary>
/// The text that is seen of what is selected, to be pasted where markdown means nothing: the chars that are shown, without markup.<br/>
/// Within one block, it's the chars that are selected. Across blocks, each block is on lines of its own:<br/>
/// - a blank line between blocks, as between paragraphs, and one more for each empty paragraph;<br/>
/// - the items of a list one to a line: each with its marker as it's shown, such as <c>1.</c> or <c>•</c>, and a space, then the <see cref="Rendering.Texts.BoxOfATask"/> of a task and a space, and its other lines indented as far as the marker does;<br/>
/// - the rows of a table one to a line, with a tab between cells, as spreadsheets take them. A line break in a cell is a space.<br/>
/// Quotes, and the list items that all of it is inside, show nothing.
///</summary>
class TextOfASelection
{
   const string Tab = "\t";
   const string LineBreak = "\n";
   const string BlankLine = "\n\n";

   readonly RenderedMarkdown _rendered;
   readonly RenderedRange _selected;

   ///<summary>Those that all of the blocks are inside, which show nothing.</summary>
   readonly BlockContainers _leftOut;

   internal TextOfASelection(RenderedRange selected)
   {
      _rendered = selected.Rendered;
      _selected = selected;
      _leftOut = selected.ContainersAllOfItIsInside;
   }

   internal string Text => _selected.IsInOneBlock ? CharsOf(_selected) : TextOfSeveralBlocks();

   string TextOfSeveralBlocks()
   {
      var parts = _selected.PartInEachBlock;
      var text = new StringBuilder(TextOf(parts[0], startsALine: _selected.Start.IsAtTheStartOfItsBlock));
      foreach(var (previous, part) in parts.Zip(parts.Skip(1)))
      {
         var separator = SeparatorBetween(previous.Start.Block, part.Start.Block);
         text.Append(separator).Append(TextOf(part, startsALine: separator != Tab));
      }
      return text.ToString();
   }

   ///<summary>What is selected of the block of <paramref name="part"/>, each line after what its list items show before it.<br/>
   /// The first gets that only where it <paramref name="startsALine"/>: not where it's a part of a line, nor a cell after another.</summary>
   string TextOf(RenderedRange part, bool startsALine)
   {
      var block = part.Start.Block;
      return string.Join('\n', LinesOf(part).Select((line, number) => GetsAPrefix(line, number) ? PrefixOf(block, isItsFirstLine: number == 0) + line : line));

      bool GetsAPrefix(string line, int number) => line.Length > 0 && (startsALine || number > 0);
   }

   ///<summary>The lines of what is selected of the one block of <paramref name="part"/>. A cell of a table is one line, with a space for each line break in it.</summary>
   static string[] LinesOf(RenderedRange part) => part.Start.Block is TableCell ? [CharsOf(part).Replace('\n', ' ')] : CharsOf(part).Split('\n');

   ///<summary>The chars that are selected of the one block of <paramref name="part"/>.</summary>
   static string CharsOf(RenderedRange part) => string.Concat(part.Start.Block.Text.Chars.Take(part.Start.Index..part.End.Index).Select(it => it.Text));

   ///<summary>What is between the text of <paramref name="previous"/> and that of <paramref name="block"/>, which is right after it.</summary>
   static string SeparatorBetween(RenderedBlock previous, RenderedBlock block) => (previous, block) switch
   {
      (TableCell cell, TableCell next) when next.Table == cell.Table => next.Row == cell.Row ? Tab : LineBreak,
      (Paragraph { Text.IsEmpty: true }, _) => LineBreak, // An empty paragraph is a blank line itself.
      _ => block.IsTheNextItemOfAListAfter(previous) ? LineBreak : BlankLine
   };

   ///<summary>What is before a line of <paramref name="block"/>: what each list item that it's inside, and that not all of the selection is, shows there, and the box of a task.</summary>
   string PrefixOf(RenderedBlock block, bool isItsFirstLine) =>
      string.Concat(block.Containers.WithoutTheOutermost(_leftOut.Count).OutermostFirst.OfType<ListItem>().Select(item => PrefixOf(item, block, isTheFirstLineOfTheBlock: isItsFirstLine)))
    + (isItsFirstLine && block is TaskParagraph task ? task.Box + " " : "");

   ///<summary>What <paramref name="item"/> shows before a line of <paramref name="block"/>, which is inside it: its marker and a space on the first line of the item, and spaces as wide on the others.</summary>
   string PrefixOf(ListItem item, RenderedBlock block, bool isTheFirstLineOfTheBlock)
   {
      var marker = block.Containers.MarkerOf(item) + " ";
      return isTheFirstLineOfTheBlock && _rendered.IsTheFirstBlockInside(item, block) ? marker : new string(' ', marker.Length);
   }
}
