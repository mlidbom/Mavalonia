using System.Globalization;
using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.Diffs.Reading;

///<summary>The line that a <see cref="DiffHunk"/> starts with, such as <c>@@ -12,3 +12,4 @@</c>. One that is written by hand may be <c>@@</c> alone.</summary>
///<param name="FirstLineBefore">See <see cref="DiffHunkSide.FirstLine"/>.</param>
///<param name="FirstLineAfter">See <see cref="DiffHunkSide.FirstLine"/>.</param>
sealed partial record DiffHunkHeader(int? FirstLineBefore, int? FirstLineAfter)
{
   internal static bool IsHeader(string line) => HeaderRegex().IsMatch(line);

   ///<param name="line">One that <see cref="IsHeader"/>.</param>
   internal static DiffHunkHeader Parse(string line)
   {
      var header = HeaderRegex().Match(line);
      return new DiffHunkHeader(ParseNumber("before"), ParseNumber("after"));

      int? ParseNumber(string group) => int.TryParse(header.Groups[group].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;
   }

   [GeneratedRegex(@"^@@(?=[@\s]|$)(?: -(?<before>\d+)(?:,\d+)? \+(?<after>\d+)(?:,\d+)? @@)?")]
   private static partial Regex HeaderRegex();
}
