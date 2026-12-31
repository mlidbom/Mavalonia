using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing;

///<summary>Where a person is editing: in the markdown, and in what it is rendered as.</summary>
///<remarks>
/// Several offsets in the markdown may be shown at the same position, such as inside and outside of the end of bold markup. Which of them the caret is at decides how text typed there looks.
/// </remarks>
class Caret
{
   internal Caret(RenderedMarkdown rendered, int offset)
   {
      Rendered = rendered;
      Offset = offset;
      Position = rendered.PositionAt(offset);
   }

   ///<summary>The caret before the text of <paramref name="block"/>, one of the blocks of <paramref name="rendered"/>.</summary>
   internal static Caret AtTheStartOf(RenderedBlock block, RenderedMarkdown rendered) => new(rendered, RenderedPosition.AtTheStartOf(block).Offset);

   internal RenderedMarkdown Rendered { get; }

   ///<summary>The offset in the markdown at which text typed goes.</summary>
   internal int Offset { get; }

   ///<summary>Where the caret is shown.</summary>
   internal RenderedPosition Position { get; }

   internal RenderedBlock Block => Position.Block;
   internal int Index => Position.Index;
   internal bool IsAtTheStartOfItsBlock => Position.IsAtTheStartOfItsBlock;
   internal bool IsAtTheEndOfItsBlock => Position.IsAtTheEndOfItsBlock;

   ///<summary>Whether the line that it's on is empty, and isn't the last of its block.</summary>
   internal bool IsAtAnEmptyLineInsideItsBlock => !IsAtTheEndOfItsBlock && Block.Text.Chars[Index].IsLineBreak && Position.TextBeforeItOnItsLine.Length == 0;

   ///<summary>Whether the caret is in an empty list item that is written without a space after its marker, as an editor that trims lines leaves it. Text typed there would be a part of the marker.</summary>
   internal bool IsRightAfterAMarker => Block is Paragraph { Text.IsEmpty: true, Containers.Innermost: ListItem } && Offset > 0 && !char.IsWhiteSpace(Rendered.Source[Offset - 1]);

   ///<summary>The spaces between what is shown before the caret and the caret. Markdown shows none at the end of a cell, nor before some line breaks, but does as soon as there is text after them.</summary>
   ///<remarks>
   /// These are spaces that a person types between words. Those that only align the columns of a table, or make a line break, are after the caret:<br/>
   /// it gets among such spaces by typing and deleting alone, as moving it puts it at the end of what is shown.
   /// </remarks>
   internal string SpacesBeforeItThatAreNotShown
   {
      get
      {
         if(!IsWhereSpacesMayBeBetweenWords) return "";

         var endOfTheText = Block.Text.EndOfSourceUpTo(Index) is var endWithItsMarkup && endWithItsMarkup <= Offset ? endWithItsMarkup : Position.Offset; // The caret may be inside the label of a link.
         return endOfTheText < Offset && Rendered.Source.AsSpan(endOfTheText..Offset).IsWhiteSpaceWithoutLineBreak() ? Rendered.Source[endOfTheText..Offset] : "";
      }
   }

   ///<summary>At the start of a line of a paragraph, a space isn't shown whatever follows it.</summary>
   bool IsWhereSpacesMayBeBetweenWords => Block is TableCell || (Block is Paragraph or Heading && Position.TextBeforeItOnItsLine.Length > 0);

   ///<summary>The text of its block before the caret, with the <see cref="SpacesBeforeItThatAreNotShown"/>.</summary>
   internal string TextBeforeIt => Block.Text.Value[..Index] + SpacesBeforeItThatAreNotShown;

   ///<summary>The formatting that the markup around the caret gives.</summary>
   internal TextFormatting Formatting => Block.Text.FormattingAt(Offset);

   ///<summary>Whether text typed at the caret is code in a line of text, such as <c>`code`</c>.</summary>
   internal bool IsInCode => Formatting.Has(TextFormats.Code);

   ///<summary>Whether the caret is at the first of several <see cref="RenderedPosition.CaretStops"/>, as inside code where it ends, or outside it where it starts. Text typed there goes with the char before, so the caret is drawn on its side.</summary>
   internal bool IsOnTheSideOfTheCharBefore => Position.CaretStops is { Count: > 1 } stops && stops[0] == Offset;

   ///<summary>The range at the caret that text is inserted in.</summary>
   internal RenderedRange EmptyRange => RenderedRange.EmptyAt(Rendered, Position);
}
