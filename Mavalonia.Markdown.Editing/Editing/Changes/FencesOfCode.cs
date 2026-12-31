using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>The fences before and after the code of a block.</summary>
sealed partial class FencesOfCode
{
   ///<summary>Empty when there is none, as before front matter.</summary>
   internal SourceRange Opening { get; }

   ///<summary>Null when none ends the code.</summary>
   internal SourceRange? Closing { get; }

   readonly char? _character;

   internal FencesOfCode(RenderedMarkdown rendered, CodeBlock block)
   {
      var markdown = block.Source.In(rendered.Source);
      Opening = RangeOf(FenceAtTheStart().Match(markdown).Groups["fence"]);
      Closing = block.IsEndedByAFence ? RangeOf(FenceAtTheEnd().Match(markdown).Groups["fence"]) : null;
      _character = Opening.Length > 0 ? markdown[0] : null;

      SourceRange RangeOf(Group fence) => new(block.Source.Start + fence.Index, block.Source.Start + fence.Index + fence.Length);
   }

   ///<summary>Whether a line of <paramref name="code"/> may end the block, if it's between them: whether it has as many of their characters in a row.</summary>
   internal bool MayBeEndedBy(string code) => Opening.Length > 0 && LongestRunIn(code) >= Opening.Length;

   ///<summary>A fence like these, but longer than any in <paramref name="code"/>.</summary>
   internal string GetLongerThanAnyIn(string code) => new(_character!.Value, Math.Max(Opening.Length, LongestRunIn(code) + 1));

   int LongestRunIn(string code) => Regex.Matches(code, $"{_character}+").Select(it => it.Length).DefaultIfEmpty(0).Max();

   [GeneratedRegex("^(?<fence>`{3,}|~{3,})", RegexOptions.ExplicitCapture)]
   private static partial Regex FenceAtTheStart();

   [GeneratedRegex(@"(?<fence>`{3,}|~{3,})\s*$", RegexOptions.ExplicitCapture)]
   private static partial Regex FenceAtTheEnd();
}
