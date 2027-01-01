using System.Diagnostics;
using Mavalonia.Markdown.Editing.Comparison.Cases;
using Mavalonia.Markdown.Editing.Comparison.Differences;
using Mavalonia.Markdown.Editing.Comparison.Versions;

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

   internal DocumentSetComparison Compare(DocumentSet set)
   {
      var time = Stopwatch.StartNew();
      var documents = _options.GetDocuments(set).ToList();
      var compared = documents.AsParallel().AsOrdered().Select(it => Compare([..set.GetCases(it)])).ToList();
      return new DocumentSetComparison(set, documents.Count, compared.Sum(it => it.EditCount), [..compared.SelectMany(it => it.Differences)], time.Elapsed);
   }

   (int EditCount, IReadOnlyList<Difference> Differences) Compare(IReadOnlyList<EditCase> cases) =>
      (cases.Count, [..cases.Select(FindDifference).OfType<Difference>().Where(it => !_options.IsLeftOut(it))]);

   Difference? FindDifference(EditCase editCase)
   {
      var (release, checkout) = (_release.Make(editCase), _checkout.Make(editCase));
      return release == checkout ? null : new Difference(editCase, release, checkout);
   }
}
