using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>The empty paragraphs of a markdown text: the blank lines that aren't needed to separate its blocks.<br/>
/// Where a person writes, they are where to write next. Where the text is read, they are the space that was written between its blocks.</summary>
///<remarks>
/// Two paragraphs need one blank line between them. With a blank line more on each side of it, a blank line can be written on<br/>
/// without becoming part of the paragraph above or below: so every other of the blank lines is an empty paragraph.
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
      [..blocks.Take(1), ..blocks.Zip(blocks.Skip(1)).SelectMany(it => Between(it.First, it.Second).Append(it.Second))];

   IEnumerable<RenderedBlock> Before(RenderedBlock first)
   {
      var blankLines = _markdown.StartsOfLinesFrom(0).TakeWhile(it => it < _markdown.StartOfLineAt(first.Source.Start)).ToList();
      return EveryOther(blankLines, first: 0).Take(blankLines.Count / 2).Select(it => EmptyAt(it, first.Containers));
   }

   IEnumerable<RenderedBlock> Between(RenderedBlock block, RenderedBlock next)
   {
      var blankLines = LinesAfter(block).TakeWhile(it => it < _markdown.StartOfLineAt(next.Source.Start)).ToList();
      return EveryOther(blankLines, first: 1).Take(Math.Max(0, blankLines.Count - 1) / 2).Select(it => EmptyAt(it, block.Containers, next.Containers));
   }

   IEnumerable<RenderedBlock> LastBlockAndWhatIsAfterIt(RenderedBlock last)
   {
      var blankLines = LinesAfter(last).ToList();

      if(blankLines.Count != 1) return EveryOther(blankLines, first: 1).Select(it => EmptyAt(it, last.Containers)).Prepend(last);
      if(last is Paragraph paragraph) return [WithALineBreakAtItsEnd(paragraph)];
      return last.EndsWithItsLastLine ? [last, EmptyAt(blankLines[0], last.Containers)] : [last];
   }

   ///<summary>What is typed on the line after a paragraph continues the paragraph.</summary>
   Paragraph WithALineBreakAtItsEnd(Paragraph paragraph)
   {
      var text = paragraph.Text;
      var lineBreak = new RenderedChar('\n', new SourceRange(text.Source.End, _markdown.Length), TextFormatting.None);

      return new Paragraph(paragraph.Containers, new RenderedText([..text.Chars, lineBreak], text.Markups, text.Source with { End = _markdown.Length }));
   }

   ///<summary>An empty paragraph on the line that starts at <paramref name="startOfLine"/>. It is inside those containers of the blocks around it whose prefixes are on the line.</summary>
   Paragraph EmptyAt(int startOfLine, params IReadOnlyList<BlockContainers> containersOfTheBlocksAroundIt) =>
      Paragraph.EmptyAt(_markdown.EndOfLineAt(startOfLine), containersOfTheBlocksAroundIt.Select(it => it.OfTheLineAt(_markdown, startOfLine)).MaxBy(it => it.Count)!);

   static IEnumerable<int> EveryOther(IEnumerable<int> lines, int first) => lines.Where((_, index) => index >= first && (index - first) % 2 == 0);

   IEnumerable<int> LinesAfter(RenderedBlock block) => _markdown.StartOfLineAfter(block.Source.End) is {} startOfLine ? _markdown.StartsOfLinesFrom(startOfLine) : [];
}
