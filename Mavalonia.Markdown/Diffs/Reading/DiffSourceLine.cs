using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Diffs.Reading;

///<param name="Text">A line of the code of a diff, as it's written.</param>
///<param name="Start">The index of its first char in the code.</param>
readonly record struct DiffSourceLine(string Text, int Start)
{
   internal static IEnumerable<DiffSourceLine> Split(string code)
   {
      var start = 0;
      foreach(var line in code.Split('\n'))
      {
         yield return new DiffSourceLine(line, start);
         start += line.Length + 1;
      }
   }

   internal bool IsEmpty => Text.Length == 0;

   ///<summary>Whether it says something about the lines of the file and is none of them, such as <c>\ No newline at end of file</c>.</summary>
   internal bool IsComment => Text is ['\\', ..];

   ///<summary>Whether it starts as the lines that weren't changed do in a diff that a program has written.</summary>
   internal bool StartsWithSpace => Text is [' ', ..];

   ///<summary>What the sign before the line says. Null when it has none.</summary>
   internal DifferenceKind? SignedKind => Text switch
   {
      ['+', ..] => DifferenceKind.Added,
      ['-', ..] => DifferenceKind.Removed,
      _ => null
   };

   ///<summary>The line of the file, without the sign or the space before it.</summary>
   internal DiffLine WithoutSign(DifferenceKind kind) => new(kind, Text[1..], Start + 1);

   ///<summary>The line of the file, which wasn't changed, and is written without a space before it.</summary>
   internal DiffLine AsUnchanged() => new(DifferenceKind.Unchanged, Text, Start);
}
