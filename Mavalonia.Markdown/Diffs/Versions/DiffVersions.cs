using Mavalonia.Markdown.Differences;
using Mavalonia.Markdown.Differences.Changes;
using Mavalonia.Markdown.Differences.Versions;

namespace Mavalonia.Markdown.Diffs.Versions;

///<summary>The code of a <see cref="Diff"/> as it was before the change and as it is after that, and how the two differ.</summary>
sealed class DiffVersions
{
   ///<param name="diff">Each of its hunks that it says the place of has a header above it in the versions.</param>
   internal DiffVersions(Diff diff)
   {
      var (before, after) = (new DiffVersionWriter(DifferenceKind.Removed), new DiffVersionWriter(DifferenceKind.Added));
      var headers = new List<HunkHeader>();
      var changes = new List<ChangedLines>();
      foreach(var hunk in diff.Hunks)
      {
         var header = new HunkHeader(before.Write(hunk, hunk.Before), after.Write(hunk, hunk.After));
         headers.Add(header);
         changes.AddRange(FindChanges(hunk, header));
      }

      (Before, After) = (before.CreateVersion(), after.CreateVersion());
      Difference = new MarkdownDifference(Before, After, [..new ChangedLinesFinder(Before, After).SeparateSimilarLines(changes)], headers);
   }

   internal DiffVersion Before { get; }

   internal DiffVersion After { get; }

   internal MarkdownDifference Difference { get; }

   ///<summary>Finds the stretches of the lines of <paramref name="hunk"/> that were changed. A <paramref name="header"/> that only one version has is of the first of them, as the file is then only in that version.</summary>
   static IEnumerable<ChangedLines> FindChanges(DiffHunk hunk, HunkHeader header)
   {
      var change = header.IsOnBothSides ? CreateEmptyAt(header.Before.End, header.After.End) : new ChangedLines(header.Before, header.After);
      foreach(var line in hunk.Lines)
         if(line.Kind == DifferenceKind.Removed) change = change with { Before = change.Before.Extend() };
         else if(line.Kind == DifferenceKind.Added) change = change with { After = change.After.Extend() };
         else
         {
            if(!change.IsEmpty) yield return change;
            change = CreateEmptyAt(change.Before.End + 1, change.After.End + 1);
         }

      if(!change.IsEmpty) yield return change;

      static ChangedLines CreateEmptyAt(int before, int after) => new(LineSpan.CreateEmpty(before), LineSpan.CreateEmpty(after));
   }
}
