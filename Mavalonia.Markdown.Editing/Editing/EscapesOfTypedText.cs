using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing;

///<summary>The escapes in a document that typed text was written with, though only what they escape was typed, such as that of a backslash typed right before a hard line break.</summary>
///<remarks>
/// In code nothing is escaped, so their backslashes would be shown there. So they are taken away when a backtick is typed that makes code of them, and the code is what was typed.<br/>
/// All other escapes stay: a person who types <c>`\*`</c> gets code with that backslash, though it isn't shown until the last backtick is typed.
///</remarks>
class EscapesOfTypedText
{
   readonly TextDocument _document;

   ///<summary>Each is inside its escape, after the backslash, so that it's gone once the escape is.</summary>
   readonly List<TextAnchor> _anchors = [];

   internal EscapesOfTypedText(TextDocument document) => _document = document;

   ///<summary>Finds the escapes that <paramref name="typed"/>, which was just typed, was written with.</summary>
   ///<param name="target">Where it was typed.</param>
   ///<param name="typed">What was typed.</param>
   ///<param name="caret">The caret after it.</param>
   internal void Find(InsertionTarget target, string typed, Caret caret)
   {
      var isMarkup = caret.TextBeforeIt != target.TextBeforeIt + typed;
      if(isMarkup || target.Rendered.Source.HasUnescapedBackslashBefore(target.Offset)) return; // After such a backslash, that of the escape was there already.

      _anchors.RemoveAll(it => it.IsDeleted);
      _anchors.AddRange(caret.Block.Text.Chars.Take(caret.Index).TakeLast(typed.Length).Where(it => FormattedChar.In(caret.Rendered, it).IsEscaped).Select(it => _document.CreateAnchor(it.Source.Start + 1)));
   }

   //bug: Throws an ArgumentOutOfRangeException when the caret is at the start of a cell that such an escape came to be before. Type | in the last cell of "| a |\n|---|\n| ‸b |", which is written \|,
   //   and a backslash before it: "\\|b" is then read as a cell that shows a backslash, and another cell with b. Typing punctuation before the b throws, as there is no char before it in its cell.
   ///<summary>
   /// What to type, and where, for <paramref name="text"/> to be typed at <paramref name="target"/>: with the backslash that was typed right before it, when that is escaped and could be an escape of <paramref name="text"/>.<br/>
   /// So <c>\*</c> is an escape wherever it's typed, though the backslash alone had to be escaped, such as at the end of a line.
   ///</summary>
   internal (InsertionTarget Target, string Text) JoinWithTheBackslashBeforeIt(InsertionTarget target, string text)
   {
      var isAfterAnEscapeOfItsOwn = target.Replaced.IsEmpty && _anchors.Any(it => !it.IsDeleted && it.Offset == target.Offset - 1);
      if(!isAfterAnEscapeOfItsOwn || text is not [var first, ..] || !FormattedChar.Typed(first, TextFormatting.None).IsPunctuationThatCanBeEscaped) return (target, text);

      var backslash = target.Replaced with { Start = target.Replaced.Start with { Index = target.Replaced.Start.Index - 1 } };
      return FormattedText.In(backslash).Value == @"\" ? (InsertionTarget.InPlaceOf(backslash), @"\" + text) : (target, text);
   }

   ///<summary><paramref name="change"/>, without the escapes that it makes a part of inline code.</summary>
   ///<param name="before">What is rendered before the change.</param>
   ///<param name="change">The change that is to be made to the document.</param>
   internal SourceChange RemoveFromNewCode(RenderedMarkdown before, SourceChange change)
   {
      return _anchors.Where(it => !it.IsDeleted).Select(it => new SourceRange(it.Offset - 1, it.Offset + 1))
                     .Where(it => it.End <= change.Replaced.Start || it.Start >= change.Replaced.End)
                     .Where(it => IsEscapeOutsideCode(it) && IsCodeAfterwards(it))
                     .Select(BackslashAfterwards)
                     .OrderDescending() // From the last, so that those before it stay where they are.
                     .Aggregate(change, (it, backslash) => it.FollowedByRemoving(new SourceRange(backslash, backslash + 1)));

      bool IsEscapeOutsideCode(SourceRange escape) => before.PositionAt(escape.Start) is { IsAtTheEndOfItsBlock: false } position && position.Block.Text.Chars[position.Index] is var escaped && escaped.Source == escape && !IsPipeInACell(position.Block, escaped);
      bool IsCodeAfterwards(SourceRange escape) => change.After.PositionAt(BackslashAfterwards(escape)) is { IsAtTheEndOfItsBlock: false } position && position.Block.Text.Chars[position.Index].Formatting.Has(TextFormats.Code);
      int BackslashAfterwards(SourceRange escape) => change.Move(escape.End) - escape.Length;
   }

   ///<summary>It ends the cell in code too, unless it's escaped.</summary>
   static bool IsPipeInACell(RenderedBlock block, RenderedChar escaped) => block is TableCell && escaped.Value == '|';
}
