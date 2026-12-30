using Mavalonia.Markdown.Differences.Versions;

namespace Mavalonia.Markdown.Differences.Changes;

///<summary>Finds the <see cref="ChangedLines"/> of two versions of a text.</summary>
sealed class ChangedLinesFinder
{
   ///<summary>In a larger change, no line is compared with those that may have replaced it.</summary>
   const int MaxComparedPairs = 100_000;

   readonly RenderedVersion _before;
   readonly RenderedVersion _after;

   public ChangedLinesFinder(RenderedVersion before, RenderedVersion after) => (_before, _after) = (before, after);

   ///<returns>From the first to the last. Any lines between two of them are the same in both versions.</returns>
   public IEnumerable<ChangedLines> FindChanges() =>
      SeparateSimilarLines(Divide(_before.AllLines, _after.AllLines, (lineBefore, lineAfter) => lineBefore.HasSameAppearanceAs(lineAfter)).Where(it => !it.IsPair).Select(it => it.ToChangedLines()));

   ///<summary>Makes a change of its own of each line in <paramref name="changes"/> that was replaced by a similar one, so that a person sees what became of it.</summary>
   public IEnumerable<ChangedLines> SeparateSimilarLines(IEnumerable<ChangedLines> changes) => changes.SelectMany(SeparateSimilarLines);

   IEnumerable<ChangedLines> SeparateSimilarLines(ChangedLines change) =>
      change.Before.Count * (long)change.After.Count <= MaxComparedPairs
         ? Divide(change.Before, change.After, (lineBefore, lineAfter) => lineBefore.IsSimilarTo(lineAfter)).Select(it => it.ToChangedLines())
         : [change];

   ///<summary>Divides the lines at each pair of one from either version that belong together.</summary>
   ///<param name="beforeLines">What to divide of the former version.</param>
   ///<param name="afterLines">What to divide of the other version.</param>
   ///<param name="belongTogether">Whether a line of the former version and one of the other version are a pair.</param>
   ///<returns>The pairs and what is between them, from the first to the last.</returns>
   IEnumerable<Section> Divide(LineSpan beforeLines, LineSpan afterLines, Func<RenderedLine, RenderedLine, bool> belongTogether)
   {
      var unpaired = Section.CreateEmpty(beforeLines.Start, afterLines.Start);
      foreach(var line in SequenceDifference.Find(_before.GetLines(beforeLines), _after.GetLines(afterLines), belongTogether))
         switch(line.Kind)
         {
            case DifferenceKind.Removed: unpaired = unpaired with { Before = unpaired.Before.Extend() }; break;
            case DifferenceKind.Added: unpaired = unpaired with { After = unpaired.After.Extend() }; break;
            default:
               if(!unpaired.IsEmpty) yield return unpaired;
               var pair = new Section(unpaired.Before.Next, unpaired.After.Next, IsPair: true);
               yield return pair;
               unpaired = Section.CreateEmpty(pair.Before.End, pair.After.End);
               break;
         }

      if(!unpaired.IsEmpty) yield return unpaired;
   }

   ///<param name="Before">Lines of the former version.</param>
   ///<param name="After">Lines of the other version.</param>
   ///<param name="IsPair">Whether these are two lines that belong together, or else lines between two such pairs.</param>
   sealed record Section(LineSpan Before, LineSpan After, bool IsPair)
   {
      public static Section CreateEmpty(int beforeStart, int afterStart) => new(LineSpan.CreateEmpty(beforeStart), LineSpan.CreateEmpty(afterStart), IsPair: false);

      public bool IsEmpty => Before.IsEmpty && After.IsEmpty;

      public ChangedLines ToChangedLines() => new(Before, After);
   }
}
