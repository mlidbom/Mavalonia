using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>All the text that is shown, in one, such as to search in: that of each block on lines of its own.</summary>
public sealed class PlainText
{
   readonly IReadOnlyList<RenderedBlock> _blocks;

   ///<summary>Where each of the blocks starts, counted in the chars of the blocks.</summary>
   readonly int[] _starts;

   ///<summary>Null when the application draws none in the blocks, so that the text is the chars of the blocks.</summary>
   readonly TextOfDrawnLinks? _drawnLinks;

   internal PlainText(IReadOnlyList<RenderedBlock> blocks)
   {
      _blocks = blocks;
      _starts = [..StartsOf(blocks)];
      _drawnLinks = TextOfDrawnLinks.Find(blocks, _starts);
      Value = string.Join('\n', blocks.Select(it => it.Text.TextToFindItBy));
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

   ///<summary>The text. A link that the application draws is the text that the markdown has for it.</summary>
   public string Value { get; }

   ///<inheritdoc cref="TextOfDrawnLinks.InTheBlocks"/>
   PlainTextRange InTheBlocks(PlainTextRange range) => _drawnLinks?.InTheBlocks(range) ?? range;

   ///<inheritdoc cref="TextOfDrawnLinks.InThePlainText"/>
   PlainTextRange InThePlainText(PlainTextRange range) => _drawnLinks?.InThePlainText(range) ?? range;

   ///<summary>The parts of <paramref name="range"/> that are in each block, as far as there is any text there.</summary>
   ///<remarks>It looks at the blocks that <paramref name="range"/> is in alone, so finding the parts of thousands of ranges, such as of links, is quick in a long text too.</remarks>
   public IEnumerable<PartOfABlock> PartsOf(PlainTextRange range)
   {
      var inTheBlocks = InTheBlocks(range);
      for(var number = NumberOfTheBlockAt(inTheBlocks.Start); number < _blocks.Count && _starts[number] < inTheBlocks.End; number++)
         if(PartOf(number, inTheBlocks) is var part && part.Start < part.End) yield return part;
   }

   PartOfABlock PartOf(int number, PlainTextRange inTheBlocks)
   {
      var (block, start) = (_blocks[number], _starts[number]);
      return new PartOfABlock(block, Math.Max(0, inTheBlocks.Start - start), Math.Min(block.Text.Length, inTheBlocks.End - start));
   }

   ///<summary>The position in the blocks that is at <paramref name="index"/> of <see cref="Value"/>: also in a block without text.</summary>
   internal RenderedPosition PositionAt(int index)
   {
      var inTheBlocks = InTheBlocks(new PlainTextRange(index, 0)).Start;
      var number = NumberOfTheBlockAt(inTheBlocks);
      return new RenderedPosition(_blocks[number], Math.Clamp(inTheBlocks - _starts[number], 0, _blocks[number].Text.Length));
   }

   ///<summary>The number of the block that <paramref name="index"/>, counted in the chars of the blocks, is in, or of the last block that starts before it: the first block when none does.</summary>
   int NumberOfTheBlockAt(int index) => Array.BinarySearch(_starts, index) is var found && found >= 0 ? found : Math.Max(0, ~found - 1);

   ///<summary>
   /// The markdown that <paramref name="range"/> is shown from: from the start of the markdown of its first char to the end of that of its last,<br/>
   /// such as to find text as it is seen, in <see cref="Value"/>, and then highlight or select it in the markdown.
   ///</summary>
   ///<remarks>A range with no char of any block in it, such as an empty one, is empty, at the place in the markdown where text typed at its start would go.</remarks>
   public SourceRange SourceOf(PlainTextRange range)
   {
      var parts = PartsOf(range).ToList();
      if(parts.Count == 0) return SourceRange.EmptyAt(OffsetAt(InTheBlocks(range).Start));

      var (first, last) = (parts[0], parts[^1]);
      return new SourceRange(SourceOfCharAt(first.Block, first.Start).Start, SourceOfCharAt(last.Block, last.End - 1).End);

      static SourceRange SourceOfCharAt(RenderedBlock block, int index) => (block is DiffBlock diff ? diff.Code : block).Text.Chars[index].Source; // On the sides of a diff, a person sees which part of its code something is over.
   }

   ///<summary>The offset in the markdown at which text typed before the char at <paramref name="index"/>, counted in the chars of the blocks, goes: see <see cref="RenderedText.OffsetAt"/>.</summary>
   int OffsetAt(int index)
   {
      var number = NumberOfTheBlockAt(index);
      var text = _blocks[number].Text;
      return text.OffsetAt(Math.Clamp(index - _starts[number], 0, text.Length));
   }

   ///<summary>Where <paramref name="part"/> is in this text, such as a stretch of a block's text: the range whose <see cref="PartsOf"/> is <paramref name="part"/>.</summary>
   ///<exception cref="ArgumentException">The block of <paramref name="part"/> isn't one of the blocks of this text.</exception>
   public PlainTextRange RangeOf(PartOfABlock part) =>
      StartOf(part.Block) is {} start ? InThePlainText(new(start + part.Start, part.End - part.Start)) : throw new ArgumentException("Its block isn't one of the blocks of this text.", nameof(part));

   ///<summary>The links written in the markdown, from the first to the last, each over the whole of its text, whatever formatting is inside it.</summary>
   public IReadOnlyList<LinkInPlainText> Links => field ??= [.._blocks.Zip(_starts, LinksIn).SelectMany(it => it)];

   IEnumerable<LinkInPlainText> LinksIn(RenderedBlock block, int start) =>
      block.Text.LinksWrittenInIt.Select(it => new LinkInPlainText(InThePlainText(new PlainTextRange(start + it.Start, it.End - it.Start)), it.Link));

   ///<summary>Where the text of <paramref name="block"/> starts, counted in the chars of the blocks. Null when it isn't one of the blocks of this text.</summary>
   int? StartOf(RenderedBlock block)
   {
      for(var number = 0; number < _blocks.Count; number++)
         if(_blocks[number] == block) return _starts[number];
      return null;
   }
}
