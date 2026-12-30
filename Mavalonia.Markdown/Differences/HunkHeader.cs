using Mavalonia.Markdown.Differences.Versions;

namespace Mavalonia.Markdown.Differences;

///<summary>The lines above a <see cref="Diffs.DiffHunk"/> in either version, which say which part of which file it is.</summary>
///<param name="Before">Empty, at its place in the former version, when that has no such file, or when the diff doesn't say where it is.</param>
///<param name="After">Empty, at its place in the other version, when that has no such file, or when the diff doesn't say where it is.</param>
sealed record HunkHeader(LineSpan Before, LineSpan After)
{
   internal bool IsOnBothSides => !Before.IsEmpty && !After.IsEmpty;
}
