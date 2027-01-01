using Mavalonia.Markdown.Editing.Comparison.Cases;
using Mavalonia.Markdown.Editing.Comparison.Differences;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>What <see cref="EditComparison"/> found in the documents of <paramref name="Set"/>.</summary>
sealed record DocumentSetComparison(DocumentSet Set, int DocumentCount, int EditCount, IReadOnlyList<Difference> Differences, TimeSpan Duration);
