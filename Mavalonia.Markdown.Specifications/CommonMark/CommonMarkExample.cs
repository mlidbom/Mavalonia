using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mavalonia.Markdown.Specifications.CommonMark;

///<summary>One of the examples in the specification of CommonMark, which together use all of it.</summary>
// ReSharper disable once ClassNeverInstantiated.Global : the JSON serializer does.
#pragma warning disable CA1812 //review: JsonSerializer creates each example, by reflection, from the examples' JSON file. The analyzer sees no code that creates one.
record CommonMarkExample([property: JsonPropertyName("markdown")] string Markdown, [property: JsonPropertyName("example")] int Number)
#pragma warning restore CA1812
{
   internal static readonly IReadOnlyList<CommonMarkExample> All =
      JsonSerializer.Deserialize<IReadOnlyList<CommonMarkExample>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "CommonMark", "CommonMark-0.31.2-examples.json")))!;

   internal bool DefinesLinks => Markdown.Contains("]:", StringComparison.Ordinal);
   internal bool HasEntities => Markdown.Contains('&', StringComparison.Ordinal);
}
