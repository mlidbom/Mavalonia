using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.Differences;

///<summary>How the removed and the added lines of one change differ, word by word.</summary>
sealed partial class WordDifference
{
   const int MaxComparedWords = 2500;

   ///<summary>How much of the shorter side must be the same for the two to be versions of one text.</summary>
   const double SmallestCommonShare = 0.4;

   const string LineBreak = "\n";

   readonly IReadOnlyList<DifferenceLine> _changed;
   readonly IReadOnlyList<string> _before;
   readonly IReadOnlyList<string> _after;

   ///<param name="changed">Lines that are next to each other, all of them removed or added.</param>
   public WordDifference(IReadOnlyList<DifferenceLine> changed) => (_changed, _before, _after) = (changed, SplitWords(changed, DifferenceKind.Removed), SplitWords(changed, DifferenceKind.Added));

   ///<summary>The removed lines and then the added ones. Their changed words are marked when they are similar enough to be versions of one text.</summary>
   public IReadOnlyList<DifferenceLine> Lines
   {
      get
      {
         if(!CanBeCompared) return _changed;
         var words = SequenceDifference.Find(_before, _after, AreEqual);
         if(!AreVersionsOfOneText(words)) return _changed;
         return
         [
            .. JoinLines(DifferenceKind.Removed, words.Where(it => it.Before is not null).Select(it => new DifferenceLine.Part(it.Before!, it.Kind == DifferenceKind.Removed))),
            .. JoinLines(DifferenceKind.Added, words.Where(it => it.After is not null).Select(it => new DifferenceLine.Part(it.After!, it.Kind == DifferenceKind.Added)))
         ];
      }
   }

   bool CanBeCompared => _before.Count is > 0 and <= MaxComparedWords && _after.Count is > 0 and <= MaxComparedWords;

   bool AreVersionsOfOneText(IEnumerable<ComparedItem<string>> words) =>
      words.Count(it => it.Kind == DifferenceKind.Unchanged && IsWord(it.Latest)) >= SmallestCommonShare * Math.Min(_before.Count(IsWord), _after.Count(IsWord));

   ///<summary>Any white space equals any other, so that wrapping a paragraph anew changes no word.</summary>
   static bool AreEqual(string before, string after) => before == after || (string.IsNullOrWhiteSpace(before) && string.IsNullOrWhiteSpace(after));

   static bool IsWord(string item) => char.IsLetterOrDigit(item[0]) || item[0] == '_';

   static List<string> SplitWords(IEnumerable<DifferenceLine> lines, DifferenceKind side) =>
      [..WordRegex().Matches(string.Join(LineBreak, lines.Where(it => it.Kind == side).Select(it => it.Text))).Select(it => it.Value)];

   static IEnumerable<DifferenceLine> JoinLines(DifferenceKind side, IEnumerable<DifferenceLine.Part> words)
   {
      var parts = new List<DifferenceLine.Part>();
      foreach(var word in words)
         if(word.Text == LineBreak)
         {
            yield return new DifferenceLine(side, parts);
            parts = [];
         }
         else if(parts.Count > 0 && parts[^1].IsChangedWord == word.IsChangedWord) parts[^1] = word with { Text = parts[^1].Text + word.Text };
         else parts.Add(word);

      yield return new DifferenceLine(side, parts);
   }

   [GeneratedRegex(@"\w+|\s|[^\w\s]")]
   private static partial Regex WordRegex();
}
