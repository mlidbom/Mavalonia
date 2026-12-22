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

   //bug: A space typed at the end of a cell is lost when a letter is typed after it: typing "a b" in an empty cell, a char at a time, gives | ab |.
   //   The space isn't shown at the end of the cell, so the text that is expected to be shown is that without it. The Backspace key
   //   deletes the letter before such a space, rather than the space.
   SourceChange OfTheTextOfACell(string text)
   {
      var written = FormattedText.Typed(text, _formatting).Select(it => it.Value == '|' ? it.WrittenEscaped : it);
      var inserted = _target.Insert(written.MarkdownWithoutFormatting);

      return ReplacementWith(written).ThatLooksRight(tryFirst: inserted) ?? inserted;
   }

   ///<summary>The third backtick of a code fence. The fence that ends the code comes with it: without that, all the rest of the document would be code.</summary>
   SourceChange? OfACodeFence(string text)
   {
      if(text != "`" || _target.TextBeforeItOnItsLine != "``" || !_target.IsAtTheEndOfItsBlock) return null;

      var newLine = new LineBreaksInside(_target.Rendered, _target.Block.Containers).NewLine;
      var endOfTheCode = newLine + CodeBlock.Fence;
      var fences = _target.Insert(text + newLine + endOfTheCode);
      return fences.WithTheCaretAt(fences.Caret - endOfTheCode.Length);
   }

   SourceChange OfOrdinaryText(string text)
   {
      var typed = FormattedText.Typed(text, _formatting);
      var replacement = ReplacementWith(typed);
      var inserted = InsertAfterAnEscapedBlockMarker(text) ?? _target.Insert(text);

      var isMarkup = MayBeMarkup(text) && _formatting == _target.Formatting && !replacement.LooksRight(inserted) && !MakesATable(inserted);
      return isMarkup ? inserted : replacement.ThatLooksRight(tryFirst: inserted) ?? ReplacementWith(typed.WithPunctuationEscaped).ThatLooksRight() ?? inserted;
   }

   ///<summary>
   /// Takes the backslash away from a <see cref="BlockMarker"/> before the text, as a person sees none: they see what they typed.<br/>
   /// So a space makes a list item or a heading of the line, and <c>*b*</c> is italic, also when <see cref="InsertionTarget.Insert"/> escaped the <c>*</c> as it was typed. Null when there is no such marker.
   ///</summary>
   SourceChange? InsertAfterAnEscapedBlockMarker(string text)
   {
      var marker = _target.TextBeforeItOnItsLine;
      if(!BlockMarker.IsAllOf(marker)) return null;

      var (start, end) = (_target.Replaced.Start.StartOfItsLine, _target.Replaced.End);
      var writtenMarker = FormattedText.In(_target.Replaced with { Start = start, End = _target.Replaced.Start });
      var isEscaped = writtenMarker.MarkdownWithoutFormatting != marker;
      if(!isEscaped || writtenMarker.Chars.Any(it => it.Formatting != TextFormatting.None)) return null;

      return text == " " ? MakeABlock() : InPlaceOfTheMarkerUpTo(end);

      SourceChange InPlaceOfTheMarkerUpTo(RenderedPosition position) => InsertionTarget.InPlaceOf(_target.Replaced with { Start = start, End = position }).Insert(marker + text);

      SourceChange? MakeABlock()
      {
         var isBeforeASpace = !end.IsAtTheEndOfItsBlock && end.Block.Text.Chars[end.Index] is { IsWhiteSpace: true, IsLineBreak: false };
         var change = InPlaceOfTheMarkerUpTo(isBeforeASpace ? end with { Index = end.Index + 1 } : end);
         return change.PutsTheCaretAtTheStartOfABlock ? change : null;
      }
   }

   ///<summary>The first part of the line under a header is enough for that, so the rest of the line would end up in a cell. See <see cref="MakingATable"/>.</summary>
   bool MakesATable(SourceChange change) => CountOfCellsIn(change.After) > CountOfCellsIn(_target.RenderedWithoutTheReplacedText);

   static int CountOfCellsIn(RenderedMarkdown rendered) => rendered.Blocks.Count(it => it is TableCell);

   TextReplacement ReplacementWith(FormattedText text) => new(_target.Replaced, text);

   bool MayBeMarkup(string text) => text.Any(it => CharactersOfMarkup.Contains(it, StringComparison.Ordinal)) || (text == " " && BlockMarker.IsAllOf(_target.TextBeforeItOnItsLine));
}
