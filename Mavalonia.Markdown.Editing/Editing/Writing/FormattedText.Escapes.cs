using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>How the text is written so that it's shown as it is, and isn't taken for markup.</summary>
partial class FormattedText
{
   ///<summary>The text, with what could be taken for markup inside a block escaped as CommonMark says, also in a <see cref="PathOnWindows"/>, which is then read as CommonMark says.</summary>
   internal FormattedText WithMarkupEscaped => Select((it, index) => IsABackslashThatWouldStartAPathIfEscaped(index) ? it.WrittenAsItIs : it.WrittenEscaped);

   ///<summary>The text, with what could be taken for markup inside a block escaped, but for what is in a <see cref="PathOnWindows"/>: that is written as it is, as far as it's shown so.</summary>
   internal FormattedText WithMarkupEscapedOutsidePaths
   {
      get
      {
         var escaped = WithMarkupEscaped;
         return Select((it, index) => IsInAPath(index) ? it.WrittenAsItIs : escaped.Chars[index]).WithItsBackslashesShown;
      }
   }

   ///<summary>The text, with all of its punctuation escaped, so that no <see cref="PathOnWindows"/> is read as one.</summary>
   internal FormattedText WithPunctuationEscaped => Select((it, index) => IsABackslashThatWouldStartAPathIfEscaped(index) ? it.WrittenAsItIs : it.WrittenEscapedIfPunctuation);

   ///<summary>As <see cref="WithPunctuationEscaped"/>, but with markup that is shown as its source, such as <c>&lt;b&gt;</c>, as it is: escaped, it would be other text that looks like it.</summary>
   internal FormattedText WithPunctuationOutsideSourceEscaped
   {
      get
      {
         var escaped = WithPunctuationEscaped;
         return Select((it, index) => it.Formatting.IsShownAsSource ? it : escaped.Chars[index]);
      }
   }

   ///<summary>Such as that of <c>\alpha_1</c>: in <c>\\alpha\_1</c>, <c>alpha</c> would be a server.</summary>
   bool IsABackslashThatWouldStartAPathIfEscaped(int index) =>
      Paths.IsABackslashAloneAt(index) && (index == 0 || !char.IsLetterOrDigit(Chars[index - 1].Value)) && index + 1 < Chars.Count && char.IsLetterOrDigit(Chars[index + 1].Value) && Chars[index].Formatting == Chars[index + 1].Formatting;

   ///<summary>
   /// The ways to write the text, or a part of it, where what is around it isn't what it was where it was read. The first is as it's written, and the next the one that changes least.<br/>
   /// What is in a <see cref="PathOnWindows"/> may be in none there, and the other way around, so that its backslashes and what is after them are read otherwise. Which way is right is to be verified by rendering it.
   ///</summary>
   internal IEnumerable<FormattedText> WaysToWriteElsewhere
   {
      get
      {
         yield return this;
         yield return WithItsBackslashesShown;
         yield return WithItsBackslashesEscaped;
         yield return WithoutEscapes;
         yield return WithMarkupEscapedOutsidePaths;
         yield return WithMarkupEscaped;
         yield return WithPunctuationEscaped;
         yield return WithPunctuationOutsideSourceEscaped;
      }
   }

   ///<summary>The text, with its backslashes written so that all of them are shown.</summary>
   FormattedText WithItsBackslashesShown => new WrittenBackslashes(this).Text;

   ///<summary>The text, with its backslashes written so that all of them are shown where there is no <see cref="PathOnWindows"/>.</summary>
   ///<remarks>With the <c>Dev</c> of <c>C:\Dev\_a</c> bold, it's written <c>C:\\**Dev**\\_a</c>, which is none.</remarks>
   FormattedText WithItsBackslashesEscaped => new WrittenBackslashes(this).TextWithoutPaths;

   ///<summary>The text from a cell, to be used outside the table, where a pipe needs no escape.</summary>
   internal FormattedText WithPipesAsTheyAre => Select(it => it.Value == '|' ? it.WrittenAsItIs : it);

   ///<summary>The text, to be used in a cell of a table, which a pipe in the markup of an object would end.</summary>
   internal FormattedText WithThePipesOfItsObjectsEscaped => Select(it => it.IsAnObject ? it.WithItsPipesEscaped : it);

   ///<summary>The text, with its line breaks written as they are outside all containers: without what the lines after them start with inside those.</summary>
   internal FormattedText WithBareLineBreaks => Select(it => it.IsLineBreak ? it.WrittenAsItIs : it);

   //bug: Throws an ArgumentOutOfRangeException for a line break that is written as an entity, as there is none in its markdown: Backspace before the text of the second item of "- x\n- &#10;)" does.
   ///<summary>The text, with each line after its first starting with what it must to be inside <paramref name="containers"/>, instead of the containers that it was in.</summary>
   internal FormattedText WithItsLinesInside(RenderedMarkdown rendered, BlockContainers containers)
   {
      var newLine = new LineBreaksInside(rendered, containers).NewLine;
      return Select(it => it.IsLineBreak ? it with { Markdown = it.Markdown[..it.Markdown.AsSpan().IndexOfAny('\r', '\n')] + newLine } : it);
   }

   ///<summary>The text, with each empty line in it written as a backslash, which is a line break by itself: a blank line would end the paragraph. Its last line can be blank.</summary>
   internal FormattedText WithItsEmptyLinesWritten => Select((it, index) => it.IsLineBreak && IsTheStartOfALine(index) && index < Length - 1 ? it.WrittenAsAHardLineBreak : it);

   bool IsTheStartOfALine(int index) => index == 0 || Chars[index - 1].IsLineBreak;

   ///<summary>The text, to be used where nothing follows it: a backslash or spaces that make a hard one of a line break at its end would be shown there.</summary>
   internal FormattedText WithSoftLineBreaksAtItsEnd => Select((it, index) => index >= LengthWithoutLineBreaksAtItsEnd ? it.WrittenAsASoftLineBreak : it);

   ///<summary>The text, with each <see cref="PathOnWindows"/> in <paramref name="range"/> written as it is, without the escapes that it had when it was none.</summary>
   internal FormattedText WithPathsAsTheyAreIn(SourceRange range) => Select((it, index) => range.Contains(index) && IsInAPath(index) ? it.WrittenAsItIs : it);

   internal bool IsInAPath(int index) => Paths.At(index) is not null;

   ///<summary>Code is markup to a path beside it: it's between backticks.</summary>
   internal PathsOnWindows Paths => field ??= new PathsOnWindows(string.Concat(Chars.Select(it => it.IsCode ? '`' : it.Value)));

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
            return toEscape && !IsInAPath(index) ? it.WrittenEscapedIfPunctuation : it;
         });
      }
   }

   ///<summary>The text, with nothing in it escaped.</summary>
   FormattedText WithoutEscapes => Select(it => it.IsEscaped ? it.WrittenAsItIs : it);
}
