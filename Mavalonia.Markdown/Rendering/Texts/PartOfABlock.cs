using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>A part of the text of a block: from the char at <paramref name="Start"/> up to that at <paramref name="End"/>.</summary>
public readonly record struct PartOfABlock(RenderedBlock Block, int Start, int End)
{
   internal static PartOfABlock AllOf(RenderedBlock block) => new(block, 0, block.Text.Length);

   ///<summary>Whether any char is in both it and <paramref name="other"/>, a part of the same block.</summary>
   internal bool Overlaps(PartOfABlock other) => Start < other.End && other.Start < End;

   ///<summary>Where it is in the text of the <see cref="Block"/> alone, as if there were nothing else.</summary>
   internal PlainTextRange RangeInBlock => new(Start, End - Start);
}
