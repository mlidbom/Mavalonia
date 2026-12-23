using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>How the text is written so that it's shown as it is, and isn't taken for markup.</summary>
partial class FormattedText
{
   ///<summary>The text, with what could be taken for markup inside a block escaped. In a <see cref="PathOnWindows"/>, nothing can be.</summary>
   internal FormattedText WithMarkupEscaped => Select((_, index) => WithMarkupEscapedAt(index));

   FormattedChar WithMarkupEscapedAt(int index) => PathAt(index) is not null || IsABackslashThatWouldStartAPathIfEscaped(index) ? Chars[index].WrittenAsItIs : Chars[index].WrittenEscaped;

   ///<summary>The text, with all of its punctuation escaped, so that no <see cref="PathOnWindows"/> is read as one.</summary>
   internal FormattedText WithPunctuationEscaped => Select((it, index) => IsABackslashThatWouldStartAPathIfEscaped(index) ? it.WrittenAsItIs : it.WrittenEscapedIfPunctuation);

   ///<summary>Such as that of <c>\alpha_1</c>: in <c>\\alpha\_1</c>, <c>alpha</c> would be a server.</summary>
   bool IsABackslashThatWouldStartAPathIfEscaped(int index) =>
      IsABackslashThatStandsAlone(index) && (index == 0 || !char.IsLetterOrDigit(Chars[index - 1].Value)) && index + 1 < Chars.Count && char.IsLetterOrDigit(Chars[index + 1].Value);

   ///<summary>
   /// The ways to write the text, or a part of it, where what is around it isn't what it was where it was read. The one that changes least is first.<br/>
   /// What is in a <see cref="PathOnWindows"/> may be in none there, and the other way around, so that its backslashes and what is after them are read otherwise. Which way is right is to be verified by rendering it.
   ///</summary>
   internal IReadOnlyList<FormattedText> WaysToWriteElsewhere => [WithItsBackslashesShown, WithItsBackslashesEscaped, WithoutEscapes, WithMarkupEscaped.WithItsBackslashesShown, WithPunctuationEscaped];

   ///<summary>The text, with its backslashes written so that all of them are shown.</summary>
   FormattedText WithItsBackslashesShown => new WrittenBackslashes(this).Text;

   ///<summary>The text, with its backslashes written so that all of them are shown where there is no <see cref="PathOnWindows"/>.</summary>
   ///<remarks>With the <c>Dev</c> of <c>C:\Dev\_a</c> bold, it's written <c>C:\\**Dev**\\_a</c>, which is none.</remarks>
   FormattedText WithItsBackslashesEscaped => new WrittenBackslashes(this).TextWithoutPaths;

   ///<summary>The text from a cell, to be used outside the table, where a pipe needs no escape.</summary>
   internal FormattedText WithPipesAsTheyAre => Select(it => it.Value == '|' ? it.WrittenAsItIs : it);

   internal bool IsABackslashThatStandsAlone(int index)
   {
      return IsABackslash(index) && !IsABackslash(index - 1) && !IsABackslash(index + 1);

      bool IsABackslash(int at) => at >= 0 && at < Chars.Count && Chars[at].Value == PathOnWindows.Separator;
   }

   ///<summary>The path that the char at <paramref name="index"/> is in. Null when it's in none.</summary>
   internal PathOnWindows? PathAt(int index) => Paths.At(index);

   ///<summary>Code is markup to a path beside it: it's between backticks.</summary>
   PathsOnWindows Paths => field ??= new PathsOnWindows(string.Concat(Chars.Select(it => it.IsCode ? '`' : it.Value)));

   ///<summary>The text, with what could make a line the start of another block escaped, such as the <c>-</c> of a list item or the <c>.</c> after its number. What a <see cref="PathOnWindows"/> starts with can't.</summary>
   internal FormattedText WithTheStartOfItsLinesEscaped
   {
      get
      {
         var couldBecomeABlock = true;
         return Select((it, index) =>
         {
            var toEscape = couldBecomeABlock && !char.IsAsciiDigit(it.Value) && !it.IsWhiteSpace;
            couldBecomeABlock = it.Value == '\n' || (couldBecomeABlock && !toEscape);
            return toEscape && PathAt(index) is null ? it.WrittenEscapedIfPunctuation : it;
         });
      }
   }

   ///<summary>The text, with nothing in it escaped.</summary>
   FormattedText WithoutEscapes => Select(it => it.IsEscaped ? it.WrittenAsItIs : it);
}
