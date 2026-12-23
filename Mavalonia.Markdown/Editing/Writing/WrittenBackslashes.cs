using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes the backslashes of a text so that all of them are shown: as they are in a <see cref="PathOnWindows"/>, and escaped where they would escape what is after them. What is right as it's written stays so.</summary>
///<remarks>
/// A <see cref="FormattedChar"/> is written as it was where it comes from. A backslash, and what is after it, may have to be written otherwise in another text:<br/>
/// of <c>C:\Dev\_a</c>, <c>\_a</c> alone would be shown as <c>_a</c>, since it's no path.
/// </remarks>
class WrittenBackslashes
{
   const char Backslash = PathOnWindows.Separator;
   const string Unescaped = @"\";
   const string Escaped = @"\\";

   readonly FormattedText _text;

   internal WrittenBackslashes(FormattedText text) => _text = text;

   IReadOnlyList<FormattedChar> Chars => _text.Chars;

   internal FormattedText Text => new([..Chars.Select((it, index) => it.IsCode ? it : it.Value == Backslash ? BackslashAt(index) : OtherCharAt(index))]);

   ///<summary>As the text is written when none of it is in a path.</summary>
   internal FormattedText TextWithoutPaths => new([..Chars.Select((it, index) => it is { IsCode: false, Markdown: Unescaped } && !IsShownUnescapedOutsideAPath(index) ? it with { Markdown = Escaped } : it)]);

   FormattedChar BackslashAt(int index) => Chars[index].Markdown == Unescaped && !IsShownUnescaped(index) ? Chars[index] with { Markdown = Escaped } : Chars[index];

   ///<summary>In a path, nothing but a backslash that is escaped itself is before an escape.</summary>
   FormattedChar OtherCharAt(int index)
   {
      var it = Chars[index];
      var isEscapedInAPath = it.IsEscaped && _text.PathAt(index) is not null && !(index > 0 && Chars[index - 1].Value == Backslash && BackslashAt(index - 1).Markdown == Escaped);
      return isEscapedInAPath ? it.WrittenAsItIs : it;
   }

   bool IsShownUnescaped(int index) => _text.PathAt(index) is {} path ? IsShownUnescapedIn(path, index) : IsShownUnescapedOutsideAPath(index);

   bool IsShownUnescapedOutsideAPath(int index) => !IsBeforeMarkup(index) && !IsBeforeWhatItWouldEscape(index);

   bool IsShownUnescapedIn(PathOnWindows path, int index)
   {
      if(IsOneOfTheTwoBeforeAServer(path, index)) return true;
      if(!_text.IsABackslashThatStandsAlone(index)) return false;

      return index + 1 == path.End ? !IsBefore('|', index) : !IsBeforeMarkup(index);
   }

   bool IsOneOfTheTwoBeforeAServer(PathOnWindows path, int index) => Chars[path.Start].Value == Backslash && index < path.Start + 2 && Chars[path.Start + 2].Value != Backslash;

   bool IsBeforeMarkup(int index) => Chars[index].Formatting != (index + 1 < Chars.Count ? Chars[index + 1].Formatting : TextFormatting.None);

   bool IsBeforeWhatItWouldEscape(int index) => index + 1 < Chars.Count && Chars[index + 1] is { IsPunctuationThatCanBeEscaped: true } or { IsLineBreak: true };

   bool IsBefore(char value, int index) => index + 1 < Chars.Count && Chars[index + 1].Value == value;
}
