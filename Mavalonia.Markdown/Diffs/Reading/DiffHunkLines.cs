using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Diffs.Reading;

///<summary>The lines of a <see cref="DiffHunk"/>, read from what is written below its header.</summary>
static class DiffHunkLines
{
   internal static IReadOnlyList<DiffLine> Read(IReadOnlyList<DiffSourceLine> source)
   {
      var lines = RemoveEmptyLinesAtEnd(source).Where(it => !it.IsComment).ToList();
      var haveSpaces = lines.Where(it => it is { SignedKind: null, IsEmpty: false }).All(it => it.StartsWithSpace);
      return [..lines.Select(ReadLine)];

      DiffLine ReadLine(DiffSourceLine line) =>
         line.SignedKind is {} kind ? line.WithoutSign(kind)
         : haveSpaces && !line.IsEmpty ? line.WithoutSign(DifferenceKind.Unchanged)
         : line.AsUnchanged();
   }

   ///<summary>Those only separate the hunk from what comes next: an empty line that is of the file has a space before it.</summary>
   static IEnumerable<DiffSourceLine> RemoveEmptyLinesAtEnd(IReadOnlyList<DiffSourceLine> source) => source.Reverse().SkipWhile(it => it.IsEmpty).Reverse();
}
