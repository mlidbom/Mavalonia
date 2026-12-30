using Mavalonia.Markdown.Differences.Versions;

namespace Mavalonia.Markdown.Differences.Changes;

///<summary>Adjacent lines of either version, or of both, that the other version doesn't have.</summary>
///<param name="Before">The lines that were removed. Empty, at their place in the former version, when lines were only added.</param>
///<param name="After">The lines that were added. Empty, at the place where the others were, when lines were only removed.</param>
sealed record ChangedLines(LineSpan Before, LineSpan After)
{
   public bool IsReplacement => !Before.IsEmpty && !After.IsEmpty;

   public bool IsEmpty => Before.IsEmpty && After.IsEmpty;
}
