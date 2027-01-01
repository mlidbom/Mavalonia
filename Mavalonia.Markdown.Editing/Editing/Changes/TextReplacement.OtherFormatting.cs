using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>The ways to replace text where no markdown shows all of it as it's to be formatted. All text is shown then, and as little of it as can be is formatted otherwise.</summary>
///<remarks>
/// Bold, italic and strikethrough can't start with punctuation right after a letter, nor end with punctuation right before one: neither in <c>x*(a)*</c> nor in <c>*(a)*x</c> is anything italic.<br/>
/// Just that can be left when text is typed over the letters beside the punctuation, or those are deleted.
///</remarks>
partial class TextReplacement
{
   ///<summary>Those of <see cref="FormattedChar.FormatsWithDelimiters"/>.</summary>
   static readonly char[] DelimitersOfFormats = ['*', '_', '~'];

   ///<summary>The replacement of only the source of the range, if that shows all text, or else the least change that does, formatted as near to what it's to be as markdown can show it.<br/>
   /// Null when none does, or when nothing beside the new text has a format that is written with delimiters.</summary>
   internal SourceChange? ThatShowsAllTextInOtherFormatting()
   {
      var plain = Plain();
      return ShowsAllText(plain) ? plain : InOtherFormatting().Select(LeastChangeThatLooksRight).FirstOrDefault(it => it is not null);

      static SourceChange? LeastChangeThatLooksRight(TextReplacement replacement) => replacement.ThatLooksRight() ?? replacement.AllEscapesWrittenAnew().FirstOrDefault(replacement.LooksRight);
   }

   ///<summary>The best first: with the new text formatted as what is beside it, so that this stays as it was, and then with less and less of what is beside it formatted.</summary>
   IEnumerable<TextReplacement> InOtherFormatting()
   {
      var formatsBefore = _textBefore.Chars is [.., var last] ? last.Formatting.Formats & FormattedChar.FormatsWithDelimiters : TextFormats.None;
      var formatsAfter = _textAfter.Chars is [var first, ..] ? first.Formatting.Formats & FormattedChar.FormatsWithDelimiters : TextFormats.None;
      if(formatsBefore == TextFormats.None && formatsAfter == TextFormats.None) yield break;

      if(!_text.IsWhiteSpace)
      {
         yield return With(text: _text.Without(FormattedChar.FormatsWithDelimiters).With(formatsAfter));
         yield return With(text: _text.Without(FormattedChar.FormatsWithDelimiters).With(formatsBefore));
      }

      (int Before, int After)[] countsOfCharsWithoutFormats = [(0, 1), (1, 0), (1, 1), (0, _textAfter.Length), (_textBefore.Length, 0), (_textBefore.Length, _textAfter.Length)];
      foreach(var (before, after) in countsOfCharsWithoutFormats.Where(it => it.Before <= _textBefore.Length && it.After <= _textAfter.Length))
         yield return With(textBefore: _textBefore[..^before].Followed(by: _textBefore[^before..].Without(FormattedChar.FormatsWithDelimiters)), textAfter: _textAfter[..after].Without(FormattedChar.FormatsWithDelimiters).Followed(by: _textAfter[after..]));
   }

   TextReplacement With(FormattedText? text = null, FormattedText? textBefore = null, FormattedText? textAfter = null) =>
      new(new RenderedRange(_rendered, _start, _end), text ?? _text, _endOfSpacesAfterTheRange, textBefore ?? _textBefore, textAfter ?? _textAfter);
}
