using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>All the text that is shown, in one, such as to search in: that of each block on lines of its own.</summary>
public sealed class PlainText
{
   readonly IReadOnlyList<RenderedBlock> _blocks;
   readonly int[] _starts;

   internal PlainText(IReadOnlyList<RenderedBlock> blocks)
   {
      _blocks = blocks;
      _starts = [..StartsOf(blocks)];
      Value = string.Join('\n', blocks.Select(it => it.Text.Value));
   }

   static IEnumerable<int> StartsOf(IEnumerable<RenderedBlock> blocks)
   {
      var start = 0;
      foreach(var block in blocks)
      {
         yield return start;
         start += block.Text.Length + 1;
      }
   }

   public string Value { get; }

   ///<summary>The parts of <paramref name="range"/> that are in each block, as far as there is any text there.</summary>
   ///<remarks>It looks at the blocks that <paramref name="range"/> is in alone, so finding the parts of thousands of ranges, such as of links, is quick in a long text too.</remarks>
   public IEnumerable<PartOfABlock> PartsOf(PlainTextRange range)
   {
      for(var number = NumberOfTheBlockAt(range.Start); number < _blocks.Count && _starts[number] < range.End; number++)
         if(PartOf(number, range) is var part && part.Start < part.End) yield return part;
   }

   PartOfABlock PartOf(int number, PlainTextRange range)
   {
      var (block, start) = (_blocks[number], _starts[number]);
      return new PartOfABlock(block, Math.Max(0, range.Start - start), Math.Min(block.Text.Length, range.End - start));
   }

   ///<summary>The number of the block that <paramref name="index"/> is in, or of the last block that starts before it: the first block when none does.</summary>
   int NumberOfTheBlockAt(int index) => Array.BinarySearch(_starts, index) is var found && found >= 0 ? found : Math.Max(0, ~found - 1);

   ///<summary>Where <paramref name="part"/> is in this text, such as a stretch of a block's text: the range whose <see cref="PartsOf"/> is <paramref name="part"/>.</summary>
   ///<exception cref="ArgumentException">The block of <paramref name="part"/> isn't one of the blocks of this text.</exception>
   public PlainTextRange RangeOf(PartOfABlock part) =>
      StartOf(part.Block) is {} start ? new(start + part.Start, part.End - part.Start) : throw new ArgumentException("Its block isn't one of the blocks of this text.", nameof(part));

   ///<summary>The links written in the markdown, from the first to the last, each over the whole of its text, whatever formatting is inside it.</summary>
   public IReadOnlyList<LinkInPlainText> Links => field ??= [.._blocks.Zip(_starts, LinksIn).SelectMany(it => it)];

   static IEnumerable<LinkInPlainText> LinksIn(RenderedBlock block, int start) =>
      block.Text.LinksWrittenInIt.Select(it => new LinkInPlainText(new PlainTextRange(start + it.Start, it.End - it.Start), it.Link));

   ///<summary>Where the text of <paramref name="block"/> starts. Null when it isn't one of the blocks of this text.</summary>
   int? StartOf(RenderedBlock block)
   {
      for(var number = 0; number < _blocks.Count; number++)
         if(_blocks[number] == block) return _starts[number];
      return null;
   }
}
