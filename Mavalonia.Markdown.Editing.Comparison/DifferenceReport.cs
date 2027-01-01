namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>Prints how many differences there are of each kind, and some of them.</summary>
static class DifferenceReport
{
   internal static void Print(IReadOnlyList<Difference> differences, int exampleCount)
   {
      foreach(var ofAKind in differences.GroupBy(it => it.Kind).OrderBy(it => it.Key))
      {
         Console.WriteLine($"\n# {Describe(ofAKind.Key)}: {ofAKind.Count():N0}");
         foreach(var ofAnEdit in ofAKind.GroupBy(it => (it.Case.Edit.Name, Set: it.Case.Set.Name)))
         {
            Console.WriteLine($"\n## {ofAnEdit.Key.Name}, in {ofAnEdit.Key.Set}: {ofAnEdit.Count():N0}");
            foreach(var example in SpreadOver([..ofAnEdit.OrderBy(it => it.Case.Document.Length)], exampleCount)) Console.WriteLine(example);
         }
      }
   }

   ///<summary>The first of <paramref name="differences"/>, which is the shortest, and others at even distances after it, as those close to each other are much alike.</summary>
   static IEnumerable<Difference> SpreadOver(IReadOnlyList<Difference> differences, int count) =>
      differences.Count <= count ? differences : Enumerable.Range(0, count).Select(it => differences[(int)((long)it * differences.Count / count)]);

   static string Describe(DifferenceKind kind) => kind switch
   {
      DifferenceKind.WrongTextNow         => "The release shows the right text, and the checkout doesn't",
      DifferenceKind.ThrowsNow            => "The checkout throws",
      DifferenceKind.OtherWrongText       => "Neither shows the right text",
      DifferenceKind.ShownOtherwise       => "The text is the same, but not the blocks or the formatting",
      DifferenceKind.MarkdownOrCaret      => "It looks the same, but the markdown or the caret isn't",
      DifferenceKind.RightTextNow         => "The checkout shows the right text, and the release doesn't",
      DifferenceKind.ThrowsNoLonger       => "The release throws",
      DifferenceKind.ShownOtherwiseBefore => "The document looked different before the edit",
      _                                   => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
   };
}
