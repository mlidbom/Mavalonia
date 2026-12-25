namespace Mavalonia.EditorPlugins.EditorProcess.Texts;

///<summary>Finds which lines differ between a text and what is put in its place.</summary>
///<remarks>When a program writes a file anew, an IDE says that all from the first difference to the last was replaced. With the lines between them left as they are, a caret in one of them stays there.</remarks>
static class LineDifferences
{
   ///<summary>Comparing takes time and memory by the product of the numbers of lines: this many take about 50 ms.</summary>
   const int MostToCompare = 4_000_000;

   ///<summary>Replacements that together do the same as <paramref name="replacement"/>, from the start to the end, each at its offset in the text before any of them.</summary>
   ///<param name="replacement">What puts another text in the place of <paramref name="removed"/>.</param>
   ///<param name="removed">The text that it removes.</param>
   internal static IReadOnlyList<Replacement> InParts(Replacement replacement, string removed)
   {
      var (before, after) = (LinesOf(removed), LinesOf(replacement.Inserted));
      if((long)before.Count * after.Count > MostToCompare) return [replacement.Least(removed)];

      var parts = new List<Replacement>();
      var offset = replacement.Offset;
      var (line, newLine) = (0, 0);
      foreach(var (kept, keptAs) in LinesInBoth(before, after).Append((before.Count, after.Count)))
      {
         var (gone, added) = (string.Concat(before[line..kept]), string.Concat(after[newLine..keptAs]));
         var part = new Replacement(offset, gone.Length, added).Least(gone);
         if(!part.ChangesNothing) parts.Add(part);
         if(kept == before.Count) break;

         offset += gone.Length + before[kept].Length;
         (line, newLine) = (kept + 1, keptAs + 1);
      }

      return parts;
   }

   ///<summary>Each with its line break.</summary>
   static List<string> LinesOf(string text)
   {
      var lines = new List<string>();
      for(var start = 0; start < text.Length;)
      {
         var lineBreak = text.IndexOf('\n', start, StringComparison.Ordinal);
         var end = lineBreak < 0 ? text.Length : lineBreak + 1;
         lines.Add(text[start..end]);
         start = end;
      }

      return lines;
   }

   ///<summary>The longest series of lines that are in both, in the same order: where each is before and after.</summary>
   static IEnumerable<(int Before, int After)> LinesInBoth(List<string> before, List<string> after)
   {
      // How many lines there are in the longest such series from a line of each on.
      var longest = Enumerable.Range(0, before.Count + 1).Select(_ => new int[after.Count + 1]).ToArray();
      for(var line = before.Count - 1; line >= 0; line--)
         for(var newLine = after.Count - 1; newLine >= 0; newLine--)
            longest[line][newLine] = before[line] == after[newLine] ? longest[line + 1][newLine + 1] + 1 : Math.Max(longest[line + 1][newLine], longest[line][newLine + 1]);

      for(var (line, newLine) = (0, 0); line < before.Count && newLine < after.Count;)
      {
         if(before[line] == after[newLine]) yield return (line++, newLine++);
         else if(longest[line + 1][newLine] >= longest[line][newLine + 1]) line++;
         else newLine++;
      }
   }
}
