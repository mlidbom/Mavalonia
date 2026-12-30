using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.Diffs.Reading;

///<summary>The file that some hunks are of, as the diff says it above them.</summary>
sealed partial record DiffFile(DiffFileSide Before, DiffFileSide After)
{
   const string GitLineStart = "diff --git ";
   const string NameBeforeStart = "--- ";
   const string NameAfterStart = "+++ ";

   ///<summary>What a diff says instead of a file that there is none of.</summary>
   const string NoFile = "/dev/null";

   ///<summary>That of hunks that nothing is said above.</summary>
   internal static readonly DiffFile Unnamed = new(DiffFileSide.Unnamed, DiffFileSide.Unnamed);

   internal bool IsNamed => Before.Name is not null || After.Name is not null;

   ///<summary>Whether <paramref name="line"/> is the one that git starts what it says of a file with.</summary>
   internal static bool IsGitLine(DiffSourceLine line) => line.Text.StartsWith(GitLineStart, StringComparison.Ordinal);

   ///<param name="line">One that <see cref="IsGitLine"/>, such as <c>diff --git a/file.cs b/file.cs</c>.</param>
   internal static DiffFile ParseGitLine(DiffSourceLine line)
   {
      return GitLineRegex().Match(line.Text) is { Success: true } names ? FromNames(FindName(names.Groups["before"]), FindName(names.Groups["after"])) : Unnamed;

      DiffFileName FindName(Group group) => DiffFileName.Read(group.Value, line.Start + group.Index);
   }

   ///<summary>Whether two lines that follow each other look as <c>--- a/file.cs</c> and <c>+++ b/file.cs</c> do.</summary>
   internal static bool AreNameLines(DiffSourceLine before, DiffSourceLine after) => before.Text.StartsWith(NameBeforeStart, StringComparison.Ordinal) && after.Text.StartsWith(NameAfterStart, StringComparison.Ordinal);

   ///<summary>Reads two lines that <see cref="AreNameLines"/>.</summary>
   internal static DiffFile ParseNameLines(DiffSourceLine before, DiffSourceLine after)
   {
      return FromNames(ReadNameAfter(NameBeforeStart, before), ReadNameAfter(NameAfterStart, after));

      static DiffFileName ReadNameAfter(string start, DiffSourceLine line) => DiffFileName.Read(line.Text[start.Length..], line.Start + start.Length);
   }

   ///<summary>The file with what <paramref name="line"/>, one of those below the <see cref="IsGitLine"/>, says of it: that it was added or deleted. Other lines, such as of its mode, say nothing that a person is shown.</summary>
   internal DiffFile WithGitDetail(DiffSourceLine line) =>
      line.Text.StartsWith("new file", StringComparison.Ordinal) ? this with { Before = DiffFileSide.Missing }
      : line.Text.StartsWith("deleted file", StringComparison.Ordinal) ? this with { After = DiffFileSide.Missing }
      : this;

   ///<summary>Creates a hunk of the file. Only the first says the names.</summary>
   internal DiffHunk CreateHunk(DiffHunkHeader? header, IReadOnlyList<DiffLine> lines, bool isFirst) =>
      new(Before.CreateHunkSide(header?.FirstLineBefore, isFirst), After.CreateHunkSide(header?.FirstLineAfter, isFirst), lines);

   ///<param name="before">The name before the change, with the prefix that git writes, if it's there.</param>
   ///<param name="after">The name after the change, likewise.</param>
   static DiffFile FromNames(DiffFileName before, DiffFileName after)
   {
      var haveGitPrefixes = IsMissingOrStartsWith("a/", before) && IsMissingOrStartsWith("b/", after);
      return new DiffFile(CreateSide(before), CreateSide(after));

      static bool IsMissingOrStartsWith(string prefix, DiffFileName name) => name.Text is NoFile || name.Text.StartsWith(prefix, StringComparison.Ordinal);

      DiffFileSide CreateSide(DiffFileName name) => name.Text is NoFile ? DiffFileSide.Missing : CreateNamedSide(haveGitPrefixes ? name.Skip(2) : name);

      static DiffFileSide CreateNamedSide(DiffFileName name) => name.IsEmpty ? DiffFileSide.Unnamed : new DiffFileSide(name, Exists: true);
   }

   ///<summary>Of two names that differ, as when a file is renamed, the first ends before the last <c> b/</c>. Either can be in quotes: see <see cref="QuotedNameReader"/>.</summary>
   [GeneratedRegex($"^{GitLineStart}(?<before>a/.+|\"a/.+\") (?<after>b/.+|\"b/.+\")$")]
   private static partial Regex GitLineRegex();
}
