using Mavalonia.Markdown.Differences.Versions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Differences;

///<summary>One of the two versions that a <see cref="MarkdownDifference"/> compares, with what the other one doesn't have.</summary>
///<param name="Version">The version itself.</param>
///<param name="Changes">Its lines in each of the <see cref="MarkdownDifference.Changes"/>. Empty where only the other version has lines.</param>
///<param name="Headers">Its headers of the hunks, from the first to the last, when the difference is of a <see cref="Diffs.Diff"/>.</param>
///<param name="ChangedWords">The words that only this version has, in lines that similar ones replaced, or that replaced similar ones.</param>
sealed record ComparedVersion(RenderedVersion Version, IReadOnlyList<LineSpan> Changes, IReadOnlyList<LineSpan> Headers, IReadOnlyList<PlainTextRange> ChangedWords);
