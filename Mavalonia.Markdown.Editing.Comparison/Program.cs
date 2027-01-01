using System.Text;
using Mavalonia.Markdown.Editing.Comparison;
using Mavalonia.Markdown.Editing.Comparison.Differences;
using Mavalonia.Markdown.Editing.Comparison.Versions;

Console.OutputEncoding = Encoding.UTF8;
var options = Options.Parse(args);

var release = LastRelease.Load();
var checkout = EditorVersion.Checkout;
Console.WriteLine($"The last release is {release.Version}, and the checkout is {checkout.Version}.");
if(release.Version == checkout.Version) Console.WriteLine("They are built from the same commit, so only what isn't committed can make a difference.");

var comparison = new EditComparison(release, checkout, options);
var differences = new List<Difference>();
foreach(var set in options.Sets)
{
   var compared = comparison.Compare(set);
   DifferenceReport.PrintCounts(compared);
   differences.AddRange(compared.Differences);
}

DifferenceReport.PrintDifferences(differences, options.ExampleCount);
