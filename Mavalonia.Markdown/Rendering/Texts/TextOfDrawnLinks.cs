using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>The text of the links that the application draws where a person writes, which the <see cref="PlainText"/> has in place of the one char that each is in its block: so that a search finds what the markdown says.</summary>
sealed class TextOfDrawnLinks
{
   readonly ReplacedRanges _inThePlainText;
   readonly ReplacedRanges _inTheBlocks;

   TextOfDrawnLinks(IReadOnlyList<(int Index, string Text)> links)
   {
      _inThePlainText = new ReplacedRanges(links.Select(it => (new PlainTextRange(it.Index, 1), it.Text.Length)));
      _inTheBlocks = new ReplacedRanges(links.Select(it => (_inThePlainText.Displayed(new PlainTextRange(it.Index, 1)), 1)));
   }

   ///<param name="blocks">The blocks.</param>
   ///<param name="starts">Where each of them starts, counted in the chars of the blocks.</param>
   ///<returns>Null when no link is drawn in <paramref name="blocks"/>, as in a text that is only read.</returns>
   internal static TextOfDrawnLinks? Find(IReadOnlyList<RenderedBlock> blocks, IReadOnlyList<int> starts)
   {
      var links = blocks.Zip(starts, LinksIn).SelectMany(it => it).ToList();
      return links.Count == 0 ? null : new TextOfDrawnLinks(links);
   }

   static IEnumerable<(int Index, string Text)> LinksIn(RenderedBlock block, int start) =>
      block.Text.MayShowObjects ? block.Text.Chars.Index().Where(it => it.Item.ShownObject is DrawableLink).Select(it => (start + it.Index, it.Item.TextToFindItBy)) : [];

   ///<summary>Where <paramref name="range"/> of the chars of the blocks is in the plain text.</summary>
   internal PlainTextRange InThePlainText(PlainTextRange range) => _inThePlainText.Displayed(range);

   ///<summary>Where <paramref name="range"/> of the plain text is in the chars of the blocks. Any part of the text of a link is all of its one char.</summary>
   internal PlainTextRange InTheBlocks(PlainTextRange range) => _inTheBlocks.Displayed(range);
}
