using System.Diagnostics;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>Makes the same edits with the last release and with the checkout.</summary>
sealed class EditComparison
{
   readonly EditorVersion _release;
   readonly EditorVersion _checkout;
   readonly Options _options;

   internal EditComparison(EditorVersion release, EditorVersion checkout, Options options)
   {
      _release = release;
      _checkout = checkout;
      _options = options;
   }

   ///<summary>Makes the edits of <paramref name="set"/>, and prints how many of them differ.</summary>
   internal IReadOnlyList<Difference> FindDifferences(DocumentSet set)
   {
      var time = Stopwatch.StartNew();
      var documents = (_options.AllDocuments ? set.Documents : set.Sample).ToList();
      var compared = documents.AsParallel().AsOrdered().Select(it => Compare([..set.CasesIn(it)])).ToList();
      IReadOnlyList<Difference> differences = [..compared.SelectMany(it => it.Differences)];
      Console.WriteLine($"   {set.Name}: {differences.Count:N0} of {compared.Sum(it => it.EditCount):N0} edits in {documents.Count:N0} documents differ. {time.Elapsed.TotalSeconds:0} s");
      return differences;
   }

   (int EditCount, IReadOnlyList<Difference> Differences) Compare(IReadOnlyList<EditCase> edits) => (edits.Count, [..edits.Select(Compare).Where(it => it.OfRelease != it.OfCheckout && !IsLeftOut(it))]);

   Difference Compare(EditCase edit) => new(edit, _release.Make(edit), _checkout.Make(edit));

   bool IsLeftOut(Difference difference) => _options.Without?.IsMatch(difference.ToString()) == true;
}
