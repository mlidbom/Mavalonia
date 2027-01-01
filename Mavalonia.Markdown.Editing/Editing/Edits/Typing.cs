using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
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

   internal SourceChange Of(string text)
   {
      var change = TypeInTheBlock(text);
      return GoingPastAThematicBreak.ByTyping(text, change)?.Change() ?? change;
   }

   ///<summary>Whether typing <paramref name="text"/> completes a fence that makes a <see cref="CodeBlock"/>.</summary>
   internal bool MakesACodeBlock(string text) => MakingACodeBlock.ByTyping(text, _target) is not null;

   SourceChange TypeInTheBlock(string text) => _target.Block switch
   {
      CodeBlock code => LeavingCode.ByTyping(text, _target)?.Change() ?? _target.InsertCode(code, text),
      ThematicBreak or SourceBlock => _target.Insert(text),
      TableCell => OfTheTextOfACell(text),
      _ => MakingACodeBlock.ByTyping(text, _target)?.Change() ?? OfOrdinaryText(text)
   };

   SourceChange OfTheTextOfACell(string text)
   {
      var written = FormattedText.Typed(text, _formatting).Select(it => it.Value == '|' ? it.WrittenEscaped : it);
      var replacement = _target.ReplacementBy(written);
      var inserted = _target.Insert(written.MarkdownWithoutFormatting);

      return (IsMarkup(text, inserted, replacement) ? replacement.ThatLooksRightWithTheEscapesThatThereAre(tryFirst: inserted) : replacement.ThatLooksRight(tryFirst: inserted) ?? replacement.ThatShowsAllTextInOtherFormatting()) ?? inserted;
   }

   //bug: Words typed at the end of a line, before a single space that ends it, make a hard line break of the soft one: " x" typed after the a of "a \nb"
   //   gives "a x  \nb". The space that is typed makes two before the line break, which are part of that then, so the one that was there isn't
   //   seen to be text again once there's a letter between them. InsertionTarget.ReplacementBy would have to expect it to be shown.
   //bug: A backslash typed right before punctuation escapes it, and isn't shown. What is typed next goes before that backslash,
   //   so typing "c\d" before the dot of "a.b" gives "acd\.b", which shows acd.b. It's to be shown where it's typed, as before a line break: see MakesAHardLineBreak.
   SourceChange OfOrdinaryText(string text)
   {
      var typed = FormattedText.Typed(text, _formatting);
      var replacement = _target.ReplacementBy(typed);
      var inserted = EscapedBlockMarker.Before(_target)?.FollowedBy(text) ?? _target.Insert(text);

      return IsMarkup(text, inserted, replacement)
                ? inserted
                : replacement.ThatLooksRightWithTheEscapesThatThereAre(tryFirst: inserted) ?? _target.ReplacementBy(typed.WithPunctuationEscaped).ThatLooksRight() ?? replacement.ThatShowsAllTextInOtherFormatting() ?? inserted;
   }

   ///<summary>Whether <paramref name="inserted"/> shows <paramref name="text"/> otherwise than as text since it's markup.</summary>
   bool IsMarkup(string text, SourceChange inserted, TextReplacement replacement) =>
      MayBeMarkup(text)
   && _formatting == _target.Formatting
   && !replacement.LooksRight(inserted)
   && !MakesATable(inserted)
   && !MakesAHardLineBreak(inserted)
   && !BreaksTheObjectAfterIt(text)
   && !IsOnlyInTheWayOfAPath(text, inserted, replacement)
   && !IsOnlyInTheWayOfAFormat(text, inserted, replacement)
   && !IsTypedOverTextAfterABackslash;

   ///<summary>Whether <paramref name="text"/> is no markup, though what is around it is shown otherwise: it makes a <see cref="PathOnWindows"/> of what was none, or the other way around, as the dot of <c>$env:A.\_a</c> does.</summary>
   bool IsOnlyInTheWayOfAPath(string text, SourceChange inserted, TextReplacement replacement)
   {
      var mayBeAnEscapeOrStartCodeOrABlock = text is @"\" or "`" or " " || MayStartABlock(text);
      if(mayBeAnEscapeOrStartCodeOrABlock || !replacement.IsOfAPath(inserted)) return false;

      return IsMarkupOfBlocksOnly(text) || replacement.IsWrongOnlyInBackslashes(inserted);
   }

   ///<summary>Whether <paramref name="text"/> is no markup, though it makes text of the delimiters beside it, as a dot does that is typed after the b of <c>*a b*c</c>: italic text can't end with punctuation right before a letter.</summary>
   bool IsOnlyInTheWayOfAFormat(string text, SourceChange inserted, TextReplacement replacement) =>
      IsMarkupOfBlocksOnly(text) && !MayStartABlock(text) && replacement.ShowsDelimitersOfFormats(inserted);

   static bool IsMarkupOfBlocksOnly(string text) => text.All(it => CharactersOfMarkupOfBlocksOnly.Contains(it, StringComparison.Ordinal));
   bool MayStartABlock(string text) => _target.Block is not TableCell && BlockMarker.IsAllOf(_target.TextBeforeItOnItsLine + text);

   ///<summary>Whether a backslash is right before the text that is typed over, as before the <c>main</c> of <c>src\main.cs</c>. It was shown, so it isn't to escape what is typed.</summary>
   bool IsTypedOverTextAfterABackslash => !_target.Replaced.IsEmpty && _target.TextBeforeIt.EndsWith('\\', StringComparison.Ordinal);

   ///<summary>A backslash that is typed right before a bare line break is to be shown, as anywhere else. It's the Shift+Enter keys that write a hard line break.</summary>
   static bool MakesAHardLineBreak(SourceChange inserted) => ParagraphLineBreak.Find(inserted.After, inserted.Caret) is { HasBackslash: true } lineBreak && lineBreak.EndOfLine == inserted.Caret;

   ///<summary>What is typed right before an object, such as a backslash, is to be shown, rather than to make something else of the object, whose markup isn't seen.</summary>
   bool BreaksTheObjectAfterIt(string text) => text is [.., var last] && _target.ObjectAfterIt?.IsBrokenBy(last) == true;

   ///<summary>The first part of the line under a header is enough for that, so the rest of the line would end up in a cell. See <see cref="MakingATable"/>.</summary>
   bool MakesATable(SourceChange change) => CountOfCellsIn(change.After) > CountOfCellsIn(_target.RenderedWithoutTheReplacedText);

   static int CountOfCellsIn(RenderedMarkdown rendered) => rendered.Blocks.Count(it => it is TableCell);

   bool MayBeMarkup(string text) => text.Any(it => CharactersOfMarkup.Contains(it, StringComparison.Ordinal)) || (text == " " && (BlockMarker.IsAllOf(_target.TextBeforeItOnItsLine) || BoxOfATask.IsWrittenAs(_target.TextBeforeItOnItsLine)));
}
