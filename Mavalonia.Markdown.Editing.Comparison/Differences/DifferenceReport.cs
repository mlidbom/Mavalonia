using Mavalonia.Markdown.Editing.Comparison.SystemBX;

namespace Mavalonia.Markdown.Editing.Comparison.Differences;

///<summary>Prints how many differences there are of each kind, and some of them.</summary>
static class DifferenceReport
{
   internal static void PrintCounts(DocumentSetComparison compared) =>
      Console.WriteLine($"   {compared.Set.Name}: {compared.Differences.Count:N0} of {compared.EditCount:N0} edits in {compared.DocumentCount:N0} documents differ. {compared.Duration.TotalSeconds:0} s");

   internal static void PrintDifferences(IReadOnlyList<Difference> differences, int exampleCount)
   {
      foreach(var kind in differences.GroupBy(it => it.Kind).OrderBy(it => it.Key))
      {
         Console.WriteLine($"\n# {Describe(kind.Key)}: {kind.Count():N0}");
         foreach(var edit in kind.GroupBy(it => (it.Case.Edit.Name, Set: it.Case.Set.Name)))
         {
            Console.WriteLine($"\n## {edit.Key.Name}, in {edit.Key.Set}: {edit.Count():N0}");
            PrintExamples(edit, exampleCount);
         }
      }
   }

   ///<summary>Prints the difference in the shortest document, and others in documents of all lengths, as those in documents of nearly the same length are much alike.</summary>
   static void PrintExamples(IEnumerable<Difference> differences, int count)
   {
      var byLength = differences.OrderBy(it => it.Case.Document.Length).ToList();
      foreach(var example in byLength.TakeEvenlySpaced(count)) Console.WriteLine(example);
   }

   static string Describe(DifferenceKind kind) => kind switch
   {
      DifferenceKind.ExpectedTextLost      => "The release shows the right text, and the checkout doesn't",
      DifferenceKind.ExceptionIntroduced   => "The checkout throws",
      DifferenceKind.UnexpectedTextChanged => "Neither shows the right text",
      DifferenceKind.BlocksOrFormatting    => "The text is the same, but not the blocks or the formatting",
      DifferenceKind.MarkdownOrCaret       => "It looks the same, but the markdown or the caret isn't",
      DifferenceKind.ExpectedTextGained    => "The checkout shows the right text, and the release doesn't",
      DifferenceKind.ExceptionRemoved      => "The release throws",
      DifferenceKind.InitialRendering      => "The document looked different before the edit",
      _                                    => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
   };
}
