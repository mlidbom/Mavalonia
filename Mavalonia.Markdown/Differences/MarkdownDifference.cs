using Mavalonia.Markdown.Differences.Changes;
using Mavalonia.Markdown.Differences.Versions;

namespace Mavalonia.Markdown.Differences;

///<summary>How a markdown text differs from what it was before, by the lines that a person sees when it is rendered.</summary>
sealed class MarkdownDifference
{
   ///<param name="before">What the text was before.</param>
   ///<param name="after">What the text is now.</param>
   ///<param name="changes">See <see cref="Changes"/>.</param>
   ///<param name="headers">See <see cref="Headers"/>.</param>
   internal MarkdownDifference(RenderedVersion before, RenderedVersion after, IReadOnlyList<ChangedLines> changes, IReadOnlyList<HunkHeader> headers)
   {
      (Changes, Headers) = (changes, headers);
      var replacements = changes.Where(it => it.IsReplacement).Select(it => new LineReplacement(before, after, it)).ToList();
      Before = new ComparedVersion(before, [..changes.Select(it => it.Before)], [..headers.Select(it => it.Before).Where(it => !it.IsEmpty)], [..replacements.SelectMany(it => it.RemovedWords)]);
      After = new ComparedVersion(after, [..changes.Select(it => it.After)], [..headers.Select(it => it.After).Where(it => !it.IsEmpty)], [..replacements.SelectMany(it => it.AddedWords)]);
   }

   ///<summary>Compares two markdown texts.</summary>
   internal static MarkdownDifference From(string before, string after)
   {
      var (versionBefore, versionAfter) = (new RenderedVersion(before), new RenderedVersion(after));
      return new MarkdownDifference(versionBefore, versionAfter, [..new ChangedLinesFinder(versionBefore, versionAfter).FindChanges()], headers: []);
   }

   internal ComparedVersion Before { get; }

   internal ComparedVersion After { get; }

   ///<summary>From the first to the last. Any lines between two of them are the same in both versions.</summary>
   internal IReadOnlyList<ChangedLines> Changes { get; }

   ///<summary>From the first to the last. None when it isn't of a <see cref="Diffs.Diff"/>.</summary>
   internal IReadOnlyList<HunkHeader> Headers { get; }
}
