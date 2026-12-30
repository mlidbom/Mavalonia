using Mavalonia.Markdown.Diffs.Reading;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Diffs;

///<summary>How one or more files, or a piece of code, were changed, as code in the language <c>diff</c> describes it: a unified diff, such as git writes.</summary>
sealed class Diff
{
   Diff(IReadOnlyList<DiffHunk> hunks) => Hunks = hunks;

   ///<summary>From the first to the last. At least one.</summary>
   internal IReadOnlyList<DiffHunk> Hunks { get; }

   ///<summary>The lines that were removed or added, from the first to the last.</summary>
   IReadOnlyList<DiffLine> ChangedLines => field ??= [..Hunks.SelectMany(it => it.Lines).Where(it => it.IsChanged)];

   ///<returns>The one of the <see cref="ChangedLines"/> that has the char at <paramref name="index"/> of the code, or has the sign or the line break there. Null when none has.</returns>
   internal DiffLine? FindChangedLine(int index)
   {
      var number = ChangedLines.BinarySearchForTheFirst(it => it.End >= index);
      return number < ChangedLines.Count && ChangedLines[number].Contains(index) ? ChangedLines[number] : null;
   }

   ///<returns>Null when <paramref name="code"/> says nothing about what was removed or added.</returns>
   internal static Diff? Read(string code)
   {
      var hunks = DiffReader.ReadHunks(code);
      return hunks.SelectMany(it => it.Lines).Any(it => it.IsChanged) ? new Diff(hunks) : null;
   }
}
