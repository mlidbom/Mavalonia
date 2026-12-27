using JetBrains.Annotations;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering;

///<summary>A place where a caret can be in what is rendered: in the text of <paramref name="Block"/>, before its char number <paramref name="Index"/>.</summary>
public readonly record struct RenderedPosition(RenderedBlock Block, int Index)
{
   public static RenderedPosition AtTheStartOf(RenderedBlock block) => new(block, 0);
   public static RenderedPosition AtTheEndOf(RenderedBlock block) => new(block, block.Text.Length);

   internal bool IsAtTheStartOfItsBlock => Index == 0;
   [PublicAPI]
   public bool IsAtTheEndOfItsBlock => Index == Block.Text.Length;

   ///<summary>The char right before the position. Null at the start of its block.</summary>
   internal RenderedChar? CharBefore => IsAtTheStartOfItsBlock ? null : Block.Text.Chars[Index - 1];

   ///<summary>The char right after the position. Null at the end of its block.</summary>
   internal RenderedChar? CharAfter => IsAtTheEndOfItsBlock ? null : Block.Text.Chars[Index];

   ///<summary>The text before the position, on the line of its block that it is on.</summary>
   internal string TextBeforeItOnItsLine => Block.Text.Value[..Index].Split('\n')[^1];

   ///<summary>The start of the line of its block that the position is on.</summary>
   internal RenderedPosition StartOfItsLine => this with { Index = Index - TextBeforeItOnItsLine.Length };

   ///<summary>The offset in the markdown at which text typed at the position goes: it continues what is before the position.</summary>
   public int Offset => Block.Text.OffsetAt(Index);

   ///<summary>The offsets in the markdown that a caret at the position can be at, the first being <see cref="Offset"/>: see <see cref="RenderedText.CaretStopsAt"/>.</summary>
   internal IReadOnlyList<int> CaretStops => Block.Text.CaretStopsAt(Index);
}
