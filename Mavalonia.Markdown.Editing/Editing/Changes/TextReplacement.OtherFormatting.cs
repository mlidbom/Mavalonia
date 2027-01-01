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
   ///<summary>The formats that are written with the same characters before the text and after it, which are markup only beside certain others.</summary>
   const TextFormats FormatsWithDelimiters = TextFormats.Bold | TextFormats.Italic | TextFormats.Strikethrough;

   static readonly char[] DelimitersOfFormats = ['*', '_', '~'];

   ///<summary>The replacement of only the source of the range, if that shows all text, or else the least change that does, formatted as near to what it's to be as markdown can show it.<br/>
   /// Null when none does, or when nothing beside the new text has a format that is written with delimiters.</summary>
   internal SourceChange? ThatShowsAllTextInOtherFormatting() => Plain() is var plain && ShowsAllText(plain) ? plain : InOtherFormatting().Select(it => it.ThatLooksRight() ?? it.AllEscapesWrittenAnew().FirstOrDefault(it.LooksRight)).FirstOrDefault(it => it is not null);

   ///<summary>The best first: with the new text formatted as what is beside it, so that this stays as it was, and then with less and less of what is beside it formatted.</summary>
   IEnumerable<TextReplacement> InOtherFormatting()
   {
      var formatsBefore = _textBefore.Length == 0 ? TextFormats.None : _textBefore.Chars[^1].Formatting.Formats & FormatsWithDelimiters;
      var formatsAfter = _textAfter.Length == 0 ? TextFormats.None : _textAfter.Chars[0].Formatting.Formats & FormatsWithDelimiters;
      if(formatsBefore == TextFormats.None && formatsAfter == TextFormats.None) yield break;

      if(!_text.IsWhiteSpace)
      {
         yield return With(text: WithoutFormatsWithDelimiters(_text).With(formatsAfter));
         yield return With(text: WithoutFormatsWithDelimiters(_text).With(formatsBefore));
      }

      foreach(var (before, after) in new[] { (0, 1), (1, 0), (1, 1), (0, _textAfter.Length), (_textBefore.Length, 0), (_textBefore.Length, _textAfter.Length) }.Where(it => it.Item1 <= _textBefore.Length && it.Item2 <= _textAfter.Length))
         yield return With(textBefore: _textBefore[..^before].Followed(by: WithoutFormatsWithDelimiters(_textBefore[^before..])), textAfter: WithoutFormatsWithDelimiters(_textAfter[..after]).Followed(by: _textAfter[after..]));
   }

   TextReplacement With(FormattedText? text = null, FormattedText? textBefore = null, FormattedText? textAfter = null) =>
      new(new RenderedRange(_rendered, _start, _end), text ?? _text, _endOfSpacesAfterTheRange, textBefore ?? _textBefore, textAfter ?? _textAfter);

   static FormattedText WithoutFormatsWithDelimiters(FormattedText text) => text.Select(it => it.Without(FormatsWithDelimiters));
}
