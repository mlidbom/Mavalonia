using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Text to write as markdown, inside a block.</summary>
class FormattedText
{
   internal static readonly FormattedText Empty = new([]);

   internal FormattedText(IReadOnlyList<FormattedChar> chars) => Chars = chars;

   internal static FormattedText Typed(string text, TextFormatting formatting) => new([..text.Select(it => FormattedChar.Typed(it, formatting))]);

   ///<summary>Several chars may stand for the same markdown, such as those of an image's description. It is written once.</summary>
   internal static FormattedText Of(RenderedMarkdown rendered, RenderedBlock block)
   {
      if(block is AlertTitle) return Typed(block.Text.Value, TextFormatting.None); // A part of its markdown, such as NO of [!NOTE], isn't what is shown.

      var chars = block.Text.Chars;
      return new FormattedText([..chars.Select((it, index) => index > 0 && chars[index - 1].Source == it.Source ? FormattedChar.In(rendered, it) with { Markdown = "" } : FormattedChar.In(rendered, it))]);
   }

   ///<summary>The text in <paramref name="range"/>, which must be in one block.</summary>
   internal static FormattedText In(RenderedRange range) => Of(range.Rendered, range.Start.Block)[range.Start.Index..range.End.Index];

   internal IReadOnlyList<FormattedChar> Chars { get; }

   ///<summary>The chars as a string.</summary>
   internal string Value => new([..Chars.Select(it => it.Value)]);

   internal int Length => Chars.Count;

   internal FormattedText this[Range range] => new([..Chars.Take(range)]);

   internal FormattedText Followed(FormattedText by) => new([..Chars, ..by.Chars]);

   internal FormattedText Select(Func<FormattedChar, FormattedChar> change) => new([..Chars.Select(change)]);
   FormattedText Select(Func<FormattedChar, int, FormattedChar> change) => new([..Chars.Select(change)]);

   internal FormattedText WithoutFormatting => Typed(Value, TextFormatting.None);
   internal FormattedText WithoutBold => Without(TextFormats.Bold);

   internal FormattedText With(TextFormats format) => Select(it => it.With(format));

   ///<summary>The text without <paramref name="format"/>. In what was code, what could be taken for markup is escaped.</summary>
   internal FormattedText Without(TextFormats format)
   {
      var text = Select(it => it.Without(format));
      return Select((it, index) => it.IsCode && format == TextFormats.Code ? text.WithMarkupEscapedAt(index) : text.Chars[index]);
   }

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
   internal PathOnWindows? PathAt(int index)
   {
      foreach(var path in Paths)
         if(path.Contains(index)) return path;

      return null;
   }

   ///<summary>Code is markup to a path beside it: it's between backticks.</summary>
   IReadOnlyList<PathOnWindows> Paths => field ??= [..PathOnWindows.In(string.Concat(Chars.Select(it => it.IsCode ? '`' : it.Value)))];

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

   ///<summary>The text as it would be had a person just typed it: without the escapes it was written with.</summary>
   internal FormattedText AsIfTyped => Select(it => FormattedChar.Typed(it.Value, it.Formatting));

   ///<summary>The text as <paramref name="block"/> shows it: markdown shows no white space at the start of a line, nor at either end of a cell.</summary>
   internal FormattedText WithoutWhiteSpaceThatIsNotShownIn(RenderedBlock block) => block switch
   {
      TableCell => WithoutPlainSpacesAtItsStart.WithoutPlainSpacesAtItsEnd,
      Paragraph or Heading => WithoutPlainSpacesAtTheStartOfItsLines,
      _ => this
   };

   internal FormattedText WithoutPlainSpacesAtItsStart => new([..Chars.SkipWhile(it => it.IsPlainSpace)]);
   FormattedText WithoutPlainSpacesAtItsEnd => new([..Chars.Reverse().SkipWhile(it => it.IsPlainSpace).Reverse()]);

   ///<summary>The label of a link isn't at the start of the line, even when it's the first that is shown there: its opening is.</summary>
   FormattedText WithoutPlainSpacesAtTheStartOfItsLines
   {
      get
      {
         var shown = new List<FormattedChar>();
         foreach(var formattedChar in Chars)
            if(!formattedChar.IsPlainSpace || formattedChar.Formatting.Link is not null || shown is [.., { IsLineBreak: false }]) shown.Add(formattedChar);

         return new FormattedText(shown);
      }
   }

   ///<summary>The text without the white space at its start and its end.</summary>
   internal FormattedText Trimmed => new([..Chars.SkipWhile(it => it.IsWhiteSpace).Reverse().SkipWhile(it => it.IsWhiteSpace).Reverse()]);

   ///<summary>What is before, between and after the chars that <paramref name="isASeparator"/> says are separators.</summary>
   internal IReadOnlyList<FormattedText> SplitAt(Func<FormattedChar, bool> isASeparator)
   {
      var parts = new List<FormattedText>();
      var start = 0;
      foreach(var (index, formattedChar) in Chars.Index())
         if(isASeparator(formattedChar))
         {
            parts.Add(this[start..index]);
            start = index + 1;
         }

      return [..parts, this[start..]];
   }

   ///<summary>The text without formatting, written as markdown.</summary>
   internal string MarkdownWithoutFormatting => string.Concat(Chars.Select(it => it.Markdown));

   ///<summary>Whether the text looks like <paramref name="other"/>. White space looks the same in bold and italic, so for it only the formats that show on it count: see <see cref="TextFormatting.LooksTheSameOnWhiteSpaceAs"/>.</summary>
   internal bool LooksLike(RenderedText other) => Length == other.Length && Chars.Zip(other.Chars).All(it => LookAlike(it.First, it.Second));

   static bool LookAlike(FormattedChar one, RenderedChar other) => one.Value == other.Value && (one.IsWhiteSpace ? one.Formatting.LooksTheSameOnWhiteSpaceAs(other.Formatting) : one.Formatting.LooksLike(other.Formatting));
}
