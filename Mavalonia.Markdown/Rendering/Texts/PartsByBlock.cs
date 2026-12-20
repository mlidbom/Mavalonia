using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>
/// Items that are each over parts of blocks, such as the links or the highlights that an application shows, with the part of each in each block that it's in,
/// found by the block.<br/>
/// The parts are found once, when it's made, so that what draws a block, or finds what is at a point in it, looks at the parts in that block alone.
///</summary>
sealed class PartsByBlock<TItem>
{
   static readonly IReadOnlyList<(TItem Item, PartOfABlock Part)> NoParts = [];

   readonly Dictionary<RenderedBlock, List<(TItem Item, PartOfABlock Part)>> _byBlock = [];

   ///<param name="items">In the order that their parts are to be in, in each block, each with the parts of the blocks that it's over,
   /// such as those that <see cref="PlainText.PartsOf"/> finds of a range of a <see cref="PlainText"/>.</param>
   internal PartsByBlock(IEnumerable<(TItem Item, IEnumerable<PartOfABlock> Parts)> items)
   {
      foreach(var (item, parts) in items)
         foreach(var part in parts) PartsIn(part.Block).Add((item, part));
   }

   PartsByBlock() {}

   ///<summary>No items, so no parts in any block.</summary>
   internal static PartsByBlock<TItem> None { get; } = new();

   ///<summary>The parts in <paramref name="block"/>, each with its item, in the order of the items.</summary>
   internal IReadOnlyList<(TItem Item, PartOfABlock Part)> In(RenderedBlock block) => _byBlock.TryGetValue(block, out var parts) ? parts : NoParts;

   List<(TItem Item, PartOfABlock Part)> PartsIn(RenderedBlock block)
   {
      if(!_byBlock.TryGetValue(block, out var parts)) _byBlock[block] = parts = [];
      return parts;
   }
}
