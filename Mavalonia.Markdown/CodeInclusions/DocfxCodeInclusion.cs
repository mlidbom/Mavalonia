using System.Globalization;
using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.CodeInclusions;

///<summary>Reads the lines that docfx includes code by, such as <c>[!code-csharp[](file.cs#region)]</c>: <see href="https://dotnet.github.io/docfx/docs/markdown.html#code-snippet"/>.</summary>
///<remarks>
/// Which code of the file is included is said after a <c>#</c> or a <c>?</c>. When several say it, the first of these does, as in docfx:<br/>
/// - <c>#a</c> or <c>?name=a</c>: a region or a tag;<br/>
/// - <c>#L12-L16</c>, <c>#L12</c> or <c>#L12-</c>: lines;<br/>
/// - <c>?start=12&amp;end=16</c>: lines;<br/>
/// - <c>?range=12-16,18</c>: lines.<br/>
/// What says only how the code is to look, such as <c>?highlight=3</c>, changes nothing here.
///</remarks>
static partial class DocfxCodeInclusion
{
   ///<summary>Null when <paramref name="line"/> includes no code.</summary>
   internal static CodeInclusion? Read(string line)
   {
      if(Line().Match(line) is not { Success: true } match || PathIn(match) is not { Length: > 0 } path) return null;

      var language = match.Groups["language"].Value.Trim();
      return new CodeInclusion(line.Trim(), path, language.Length > 0 ? language : Path.GetExtension(path).TrimStart('.'), PartSaidBy(match.Groups["query"].Value, match.Groups["fragment"].Value.Trim()));
   }

   static string PathIn(Match match) => EscapedPunctuation().Replace(match.Groups["path"].Value, "$1").Trim();

   static PartOfAFile PartSaidBy(string query, string fragment)
   {
      var options = OptionsIn(query);
      var linesOfTheFragment = LinesIn(fragment, prefix: "L");
      var name = fragment.Length > 0 && linesOfTheFragment is null ? fragment : options.GetValueOrDefault("name");

      return !string.IsNullOrEmpty(name) ? new PartOfAFile.Named(name)
           : (linesOfTheFragment ?? LinesFromStartToEnd(options)) is {} lines ? new PartOfAFile.Numbered([lines])
           : options.TryGetValue("range", out var ranges) && LinesInAllOf(ranges.Split(',')) is {} several ? new PartOfAFile.Numbered(several)
           : new PartOfAFile.All();
   }

   static Dictionary<string, string> OptionsIn(string query)
   {
      var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
      foreach(var option in query.Split('&'))
         if(option.Split('=') is [var name, var value]) options[name.Trim()] = value.Trim();

      return options;
   }

   ///<summary>Only the first line, when no last one is said.</summary>
   static LinesOfAFile? LinesFromStartToEnd(Dictionary<string, string> options) =>
      NumberIn(options.GetValueOrDefault("start"), prefix: "") is {} first ? new LinesOfAFile(first, NumberIn(options.GetValueOrDefault("end"), prefix: "") ?? first) : null;

   ///<summary>Null when any of <paramref name="ranges"/> isn't one.</summary>
   static List<LinesOfAFile>? LinesInAllOf(string[] ranges) => ranges.Select(it => LinesIn(it.Trim(), prefix: "")).ToList() is var lines && lines.All(it => it is not null) ? [..lines.OfType<LinesOfAFile>()] : null;

   ///<summary>Such as <c>12-16</c>, <c>12</c>, or <c>12-</c> for all from there, each number after <paramref name="prefix"/>. Null when <paramref name="range"/> is anything else.</summary>
   static LinesOfAFile? LinesIn(string range, string prefix) => range.Split('-') switch
   {
      [var line] when NumberIn(line, prefix) is {} number => new LinesOfAFile(number, number),
      [var first, ""] when NumberIn(first, prefix) is {} number => new LinesOfAFile(number, LinesOfAFile.EndOfTheFile),
      [var first, var last] when NumberIn(first, prefix) is {} start && NumberIn(last, prefix) is {} end => new LinesOfAFile(start, end),
      _ => null
   };

   static int? NumberIn(string? text, string prefix) =>
      text?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true && int.TryParse(text.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;

   ///<summary>
   /// <c>[!code</c>, maybe a language, a description in brackets, which isn't shown, and in parentheses the path, with what says which code, and maybe a title in quotes.<br/>
   /// The path may have parentheses in it, in pairs or escaped.
   ///</summary>
   [GeneratedRegex("""
                   ^\s*\[!code(-(?<language>[^\[]*))?
                   \[(\\.|[^\\\]])*\]\s*
                   \(
                      (?<path>(\\.|[^\\\#?"()]|\((\\.|[^\\\#?"()])*\))*)
                      (\?(?<query>[^"\#)]*))?
                      (\#(?<fragment>[^")]*))?
                      ("(\\.|[^\\"])*"\s*)?
                   \)\s*
                   \]\s*$
                   """, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.IgnorePatternWhitespace)]
   private static partial Regex Line();

   ///<summary>Any other backslash is the path's, as in <c>..\file.cs</c> on Windows. Docfx drops those.</summary>
   [GeneratedRegex("""\\([#?"()\\])""")]
   private static partial Regex EscapedPunctuation();
}
