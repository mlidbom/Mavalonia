using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Finding;

///<summary>What a person looks for with a <see cref="FindBar"/>.</summary>
///<remarks>
/// It's found whether its letters are upper or lower case.<br/>
/// White space in it is found as any white space is, so that a phrase is found also where it goes on to the next line.
///</remarks>
sealed partial class TextToFind
{
   ///<summary>Null when there is nothing to find, as before a person types anything.</summary>
   readonly Regex? _pattern;

   internal TextToFind(string text) =>
      _pattern = text.Length == 0
                    ? null
                    : new Regex(string.Join(AnyWhiteSpace, WhiteSpace().Split(text).Select(Regex.Escape)), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

   internal bool IsEmpty => _pattern is null;

   ///<summary>Where it is in <paramref name="text"/>, the first first. None overlaps another.</summary>
   internal IEnumerable<PlainTextRange> RangesIn(string text) => _pattern?.Matches(text).Select(it => new PlainTextRange(it.Index, it.Length)) ?? [];

   ///<summary><paramref name="text"/> on one line, as it's typed in a box: with a space for each stretch of white space in it, and none around it.</summary>
   internal static string OnOneLine(string text) => WhiteSpace().Replace(text, " ").Trim();

   const string AnyWhiteSpace = @"\s+";

   [GeneratedRegex(AnyWhiteSpace)]
   private static partial Regex WhiteSpace();
}
