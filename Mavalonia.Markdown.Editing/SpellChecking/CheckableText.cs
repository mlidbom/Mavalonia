using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.SpellChecking;

///<summary>The text of a block, of which the words that are of a language, rather than of code or such, have their spelling checked. Two are equal when the same words are at the same places in them.</summary>
///<remarks>
/// What isn't checked is what a person who writes about code would otherwise have marked all the time, though nothing is wrong with it:<br/>
/// code, addresses, paths, qualified names, options of a command line, and words with a capital inside, such as <c>GitHub</c> and <c>HTML</c>, or with a digit.<br/>
/// Nor are single letters, nor text that isn't in Latin letters.
///</remarks>
readonly partial record struct CheckableText
{
   ///<summary>Stands for each char of code, or of what else isn't checked, so that a word that it's written together with isn't either: none with a digit is.</summary>
   const char Digit = '0';

   ///<summary>Stands for each char of markup that is shown, such as of an HTML tag, and for each image and drawn link, so that the words on both sides of it are.</summary>
   const char Space = ' ';

   const char LastOfLatinExtendedB = (char)0x24F;
   const char FirstOfLatinExtendedAdditional = (char)0x1E00;
   const char LastOfLatinExtendedAdditional = (char)0x1EFF;

   ///<summary>As long as the text of the block, with a <see cref="Digit"/> or a <see cref="Space"/> in place of each char that isn't text to check.</summary>
   readonly string _text;

   ///<param name="block">A block that <see cref="IsIn"/> says has any.</param>
   ///<param name="excluded">The parts of it that aren't checked, whatever is written there.</param>
   internal CheckableText(RenderedBlock block, IEnumerable<PartOfABlock> excluded)
   {
      var text = block.Text.Chars.Select(GetCharToCheck).ToArray();
      foreach(var part in excluded) text.AsSpan(part.Start..part.End).Fill(Digit);
      _text = new string(text);
   }

   ///<summary>Whether <paramref name="block"/> is written in a language, rather than in code, or as markup such as HTML, or by us, as the title of an alert is.</summary>
   internal static bool IsIn(RenderedBlock block) => block is Paragraph or Heading or TableCell;

   static char GetCharToCheck(RenderedChar shown) =>
      shown.Formatting.Has(TextFormats.Code) ? Digit : shown.Formatting is { IsShownAsSource: true } or { InlineObject: not null } ? Space : shown.Value;

   ///<summary>The words to check, from the first to the last.</summary>
   internal IReadOnlyList<WordInText> FindWords() =>
   [
      ..Tokens.Matches(_text)
              .Where(it => !CodeLike.IsMatch(it.ValueSpan))
              .SelectMany(token => Runs.Matches(token.Value).Select(run => new WordInText(token.Index + run.Index, run.Value)))
              .Where(it => IsWord(it.Text))
   ];

   static bool IsWord(string run) => run.Length > 1 && run.All(it => IsLatin(it) || IsApostrophe(it)) && !run.Skip(1).Any(char.IsUpper);

   static bool IsLatin(char it) => char.IsLetter(it) && it is <= LastOfLatinExtendedB or >= FirstOfLatinExtendedAdditional and <= LastOfLatinExtendedAdditional;

   static bool IsApostrophe(char it) => it is '\'' or '’';

   ///<summary>What is written together, without white space.</summary>
   [GeneratedRegex(@"\S+")]
   private static partial Regex Tokens { get; }

   ///<summary>
   /// What is in a path, an address, code, a mention such as <c>@name</c>, or a qualified name such as <c>Type.Member</c> or <c>file.cs:12</c>,<br/>
   /// or starts an option such as <c>--help</c>, which punctuation such as a parenthesis may be before.
   ///</summary>
   [GeneratedRegex(@"[/\\@_=$<>{}]|\w[.:]\w|^[^\w-]*-+\w")]
   private static partial Regex CodeLike { get; }

   ///<summary>Letters and digits, with the apostrophes between them, such as <c>don't</c>.</summary>
   [GeneratedRegex(@"[\p{L}\p{M}\p{N}]+(?:['’][\p{L}\p{M}\p{N}]+)*")]
   private static partial Regex Runs { get; }
}
