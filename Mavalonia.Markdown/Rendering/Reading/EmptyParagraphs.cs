using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>The empty paragraphs of a markdown text, and the empty last lines of its paragraphs: the blank lines that aren't needed to separate its blocks.<br/>
/// Where a person writes, they are where to write next. Where the text is read, they are the space that was written between its blocks.</summary>
///<remarks>
/// Two paragraphs need one blank line between them. With a blank line more on each side of it, a blank line can be written on<br/>
/// without becoming part of the paragraph above or below: so every other of the blank lines is an empty paragraph.<br/>
/// Where that leaves one over after a paragraph, the first of them is the empty last line of the paragraph: what is typed there continues it.
///</remarks>
class EmptyParagraphs
{
   readonly string _markdown;

   internal EmptyParagraphs(string markdown) => _markdown = markdown;

   ///<summary>The blocks with the empty paragraphs before, between and after them: wherever a person can write.</summary>
   internal IReadOnlyList<RenderedBlock> AddedBeforeBetweenAndAfter(IReadOnlyList<RenderedBlock> blocks) =>
      blocks.Count == 0
         ? [..EveryOther(_markdown.StartsOfLinesFrom(0), first: 0).Select(it => EmptyAt(it, BlockContainers.None))]
         : [..Before(blocks[0]), ..AddedBetween(blocks).SkipLast(1), ..LastBlockAndWhatIsAfterIt(blocks[^1])];

   ///<summary>The blocks with the empty paragraphs between them, as they were shown where the text was written.</summary>
   internal IReadOnlyList<RenderedBlock> AddedBetween(IReadOnlyList<RenderedBlock> blocks) =>
      [..blocks.Zip(blocks.Skip(1)).SelectMany(it => BlockAndWhatIsBeforeTheNext(it.First, it.Second)), ..blocks.TakeLast(1)];

   IEnumerable<RenderedBlock> Before(RenderedBlock first)
   {
      var blankLines = _markdown.StartsOfLinesFrom(0).TakeWhile(it => it < _markdown.StartOfLineAt(first.Source.Start)).ToList();
      return EveryOther(blankLines, first: 0).Take(blankLines.Count / 2).Select(it => EmptyAt(it, ContainersBefore(first, it, BlockContainers.None, blankLines)));
   }

   IEnumerable<RenderedBlock> BlockAndWhatIsBeforeTheNext(RenderedBlock block, RenderedBlock next)
   {
      var blankLines = LinesAfter(block).TakeWhile(it => it < _markdown.StartOfLineAt(next.Source.Start)).ToList();

      return block is Paragraph paragraph && blankLines.Count > 0 && int.IsEvenInteger(blankLines.Count)
                ? EmptyParagraphsOn(blankLines[1..]).Prepend(WithAnEmptyLastLine(paragraph, blankLines[0]))
                : EmptyParagraphsOn(blankLines).Prepend(block);

      IEnumerable<RenderedBlock> EmptyParagraphsOn(IReadOnlyList<int> lines) => EveryOther(lines.SkipLast(1), first: 1).Select(it => EmptyAt(it, block.Containers, ContainersBefore(next, it, block.Containers, blankLines)));
   }

   ///<summary>Those of <paramref name="next"/> that the blank line before it that starts at <paramref name="startOfLine"/> can be inside. A list item that none of the lines before that starts is none of them, however far in the line is.</summary>
   ///<param name="next">The block after the line.</param>
   ///<param name="startOfLine">Where the line starts.</param>
   ///<param name="containersBefore">Those of the block before the line.</param>
   ///<param name="blankLines">The lines between the two blocks. Of an item that starts with an empty quote, the marker is on one.</param>
   BlockContainers ContainersBefore(RenderedBlock next, int startOfLine, BlockContainers containersBefore, IEnumerable<int> blankLines) =>
      blankLines.TakeWhile(it => it < startOfLine).Any(HasAMarker) ? next.Containers : next.Containers.WithoutItemsAfter(containersBefore);

   bool HasAMarker(int startOfLine) => _markdown.AsSpan(startOfLine.._markdown.EndOfLineAt(startOfLine)).IndexOfAnyExcept(" \t>") >= 0;

   IEnumerable<RenderedBlock> LastBlockAndWhatIsAfterIt(RenderedBlock last)
   {
      var blankLines = LinesAfter(last).ToList();

      if(last is Paragraph paragraph && int.IsOddInteger(blankLines.Count)) return EmptyParagraphsOn(blankLines[1..]).Prepend(WithAnEmptyLastLine(paragraph, blankLines[0]));
      if(last.EndsWithItsLastLine && blankLines.Count == 1) return [last, EmptyAt(blankLines[0], last.Containers)];
      return EmptyParagraphsOn(blankLines).Prepend(last);

      IEnumerable<RenderedBlock> EmptyParagraphsOn(IReadOnlyList<int> lines) => EveryOther(lines, first: 1).Select(it => EmptyAt(it, last.Containers));
   }

   ///<summary><paramref name="paragraph"/>, with the line after it, which starts at <paramref name="startOfLine"/>, as its last.</summary>
   Paragraph WithAnEmptyLastLine(Paragraph paragraph, int startOfLine)
   {
      var text = paragraph.Text;
      var end = _markdown.EndOfLineAt(startOfLine);
      var lineBreak = new RenderedChar('\n', new SourceRange(text.Source.End, end), TextFormatting.None);

      return paragraph.With(new RenderedText([..text.Chars, lineBreak], text.Markups, text.Source with { End = end }, text.Objects));
   }

   //bug: On a line without spaces between two blocks of an item, it's put outside the item, as in "- a\n\n\n\n  b": RenderedMarkdown.IsTheFirstBlockInside then takes b for the first block of an item, and the commands of lists and tasks take it for one.
   ///<summary>An empty paragraph on the line that starts at <paramref name="startOfLine"/>. It is inside those containers of the blocks around it whose prefixes are on the line.</summary>
   Paragraph EmptyAt(int startOfLine, params IReadOnlyList<BlockContainers> containersOfTheBlocksAroundIt) =>
      Paragraph.EmptyAt(_markdown.EndOfLineAt(startOfLine), containersOfTheBlocksAroundIt.Select(it => it.OfTheLineAt(_markdown, startOfLine)).MaxBy(it => it.Count)!);

   static IEnumerable<int> EveryOther(IEnumerable<int> lines, int first) => lines.Where((_, index) => index >= first && (index - first) % 2 == 0);

   IEnumerable<int> LinesAfter(RenderedBlock block) => _markdown.StartOfLineAfter(block.Source.End) is {} startOfLine ? _markdown.StartsOfLinesFrom(startOfLine) : [];
}
