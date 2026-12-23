using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes code as markdown that shows it as a <see cref="CodeBlock"/>.</summary>
static partial class MarkdownOfCode
{
   ///<summary>The lines of <paramref name="code"/>, between two fences.</summary>
   internal static IReadOnlyList<string> Lines(string code, string language = "")
   {
      var fence = FenceLongerThanAnyIn(code);
      return [fence + language, ..code.ReplaceLineEndings("\n").Split('\n'), fence];
   }

   static string FenceLongerThanAnyIn(string code)
   {
      var longestRunOfBackticks = RunOfBackticks().Matches(code).Select(it => it.Length).DefaultIfEmpty(0).Max();
      return new string(CodeBlock.Fence[0], Math.Max(CodeBlock.Fence.Length, longestRunOfBackticks + 1));
   }

   [GeneratedRegex("`+")]
   private static partial Regex RunOfBackticks();
}