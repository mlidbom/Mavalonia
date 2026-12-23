using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.Tables;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Types text.</summary>
///<remarks>
/// What is typed may be markdown: <c>**</c> after <c>**bold</c> makes it bold. But typing anything that isn't markup changes nothing but that it's shown.
/// </remarks>
class Typing
{
   const string CharactersOfMarkup = @"\`*_~[]()<>#+-.!|&:=";

   ///<summary>Those of <see cref="CharactersOfMarkup"/> that change nothing inside a line when they are typed after what is there.</summary>
   const string CharactersOfMarkupOfBlocksOnly = "(#+-.!&:=";

   readonly InsertionTarget _target;
   readonly TextFormatting _formatting;

   ///<param name="target">Where the text goes.</param>
   ///<param name="formatting">The formatting that it gets.</param>
   internal Typing(InsertionTarget target, TextFormatting formatting)
   {
      _target = target;
      _formatting = formatting;
   }

   internal SourceChange Of(string text) => _target.Block switch
   {
      CodeBlock code => OfCode(code, text),
      ThematicBreak or SourceBlock => _target.Insert(text),
      TableCell => OfTheTextOfACell(text),
      _ => OfACodeFence(text) ?? OfOrdinaryText(text)
   };

   SourceChange OfCode(CodeBlock block, string code) => new CodeReplacement(_target.Rendered, block, new SourceRange(_target.Replaced.Start.Offset, _target.Replaced.End.Offset), code).Change();

   SourceChange OfTheTextOfACell(string text)
   {
      var written = FormattedText.Typed(text, _formatting).Select(it => it.Value == '|' ? it.WrittenEscaped : it);
      var replacement = _target.ReplacementBy(written);
      var inserted = _target.Insert(written.MarkdownWithoutFormatting);

      return (IsMarkup(text, inserted, replacement) ? replacement.ThatLooksRightWithTheEscapesThatThereAre(tryFirst: inserted) : replacement.ThatLooksRight(tryFirst: inserted)) ?? inserted;
   }

   ///<summary>The third backtick of a code fence. The fence that ends the code comes with it: without that, all the rest of the document would be code.</summary>
   SourceChange? OfACodeFence(string text)
   {
      //bug: The third backtick typed right before text, as before the b of "``b", makes a fence of the line, with the text as its language and all that is after it as its code.
      //   A fence isn't shown, so the text disappears, and the caret is shown at the end of the block before. What is typed next goes on the fence, unseen.
      if(text != "`" || _target.TextBeforeItOnItsLine != "``" || !_target.IsAtTheEndOfItsBlock) return null;

      var newLine = new LineBreaksInside(_target.Rendered, _target.Block.Containers).NewLine;
      var endOfTheCode = newLine + CodeBlock.Fence;
      var fences = _target.Insert(text + newLine + endOfTheCode);
      return fences.WithTheCaretAt(fences.Caret - endOfTheCode.Length);
   }

   //bug: Words typed at the end of a line, before a single space that ends it, make a hard line break of the soft one: " x" typed after the a of "a \nb"
   //   gives "a x  \nb". The space that is typed makes two before the line break, which are part of that then, so the one that was there isn't
   //   seen to be text again once there's a letter between them. InsertionTarget.ReplacementBy would have to expect it to be shown.
   SourceChange OfOrdinaryText(string text)
   {
      var typed = FormattedText.Typed(text, _formatting);
      var replacement = _target.ReplacementBy(typed);
      var inserted = EscapedBlockMarker.Before(_target)?.FollowedBy(text) ?? _target.Insert(text);

      return IsMarkup(text, inserted, replacement)
                ? inserted
                : replacement.ThatLooksRightWithTheEscapesThatThereAre(tryFirst: inserted) ?? _target.ReplacementBy(typed.WithPunctuationEscaped).ThatLooksRight() ?? inserted;
   }

   ///<summary>Whether <paramref name="inserted"/> shows <paramref name="text"/> otherwise than as text since it's markup.</summary>
   bool IsMarkup(string text, SourceChange inserted, TextReplacement replacement) =>
      MayBeMarkup(text) && _formatting == _target.Formatting && !replacement.LooksRight(inserted) && !MakesATable(inserted) && !IsOnlyInTheWayOfAPath(text, inserted, replacement);

   ///<summary>Whether <paramref name="text"/> is no markup, though what is around it is shown otherwise: it makes a <see cref="PathOnWindows"/> of what was none, or the other way around, as the dot of <c>$env:A.\_a</c> does.</summary>
   bool IsOnlyInTheWayOfAPath(string text, SourceChange inserted, TextReplacement replacement)
   {
      var mayBeAnEscapeOrStartCodeOrABlock = text is @"\" or "`" or " " || (_target.Block is not TableCell && BlockMarker.IsAllOf(_target.TextBeforeItOnItsLine + text));
      if(mayBeAnEscapeOrStartCodeOrABlock || !replacement.IsOfAPath(inserted)) return false;

      return text.All(it => CharactersOfMarkupOfBlocksOnly.Contains(it, StringComparison.Ordinal)) || replacement.IsWrongOnlyInBackslashes(inserted);
   }

   ///<summary>The first part of the line under a header is enough for that, so the rest of the line would end up in a cell. See <see cref="MakingATable"/>.</summary>
   bool MakesATable(SourceChange change) => CountOfCellsIn(change.After) > CountOfCellsIn(_target.RenderedWithoutTheReplacedText);

   static int CountOfCellsIn(RenderedMarkdown rendered) => rendered.Blocks.Count(it => it is TableCell);

   bool MayBeMarkup(string text) => text.Any(it => CharactersOfMarkup.Contains(it, StringComparison.Ordinal)) || (text == " " && BlockMarker.IsAllOf(_target.TextBeforeItOnItsLine));
}
