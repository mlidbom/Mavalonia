using Mavalonia.Markdown.Differences.Versions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Differences.Changes;

///<summary>Lines that have replaced others, compared with them word by word. Has no words when the two have little in common.</summary>
sealed class LineReplacement
{
   ///<param name="before">Has the lines that were replaced.</param>
   ///<param name="after">Has the lines that replaced them.</param>
   ///<param name="change">One that <see cref="ChangedLines.IsReplacement"/>.</param>
   public LineReplacement(RenderedVersion before, RenderedVersion after, ChangedLines change)
   {
      var (removed, added) = (before.GetRange(change.Before), after.GetRange(change.After));
      var lines = new WordDifference([..SplitLines(before.GetText(removed), DifferenceKind.Removed), .. SplitLines(after.GetText(added), DifferenceKind.Added)]).Lines;
      RemovedWords = [..LocateChangedWords(lines.Where(it => it.Kind == DifferenceKind.Removed), removed.Start)];
      AddedWords = [..LocateChangedWords(lines.Where(it => it.Kind == DifferenceKind.Added), added.Start)];
   }

   ///<summary>Where the former version has words that the new lines don't have.</summary>
   public IReadOnlyList<PlainTextRange> RemovedWords { get; }

   ///<summary>Where the other version has words that the replaced lines don't have.</summary>
   public IReadOnlyList<PlainTextRange> AddedWords { get; }

   static IEnumerable<DifferenceLine> SplitLines(string text, DifferenceKind kind) => text.Split('\n').Select(it => new DifferenceLine(kind, it));

   ///<param name="lines">Lines that follow each other.</param>
   ///<param name="start">Where the first of them starts.</param>
   static IEnumerable<PlainTextRange> LocateChangedWords(IEnumerable<DifferenceLine> lines, int start)
   {
      foreach(var line in lines)
      {
         foreach(var part in line.Parts)
         {
            if(part.IsChangedWord) yield return new PlainTextRange(start, part.Text.Length);
            start += part.Text.Length;
         }

         start++; // The line break.
      }
   }
}
