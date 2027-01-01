using System.Text;
using Mavalonia.Markdown.Editing.Comparison;

Console.OutputEncoding = Encoding.UTF8;
var options = Options.Parse(args);

var release = LastRelease.Load();
var checkout = EditorVersion.Checkout;
Console.WriteLine($"The last release is {release.Version}, and the checkout is {checkout.Version}.");
if(release.Version == checkout.Version) Console.WriteLine("They are built from the same commit, so only what isn't committed can make a difference.");

var comparison = new EditComparison(release, checkout, options);
DifferenceReport.Print([..options.Sets.SelectMany(comparison.FindDifferences)], options.ExampleCount);
