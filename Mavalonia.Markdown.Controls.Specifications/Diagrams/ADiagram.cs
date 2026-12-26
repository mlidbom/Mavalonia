namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>Diagrams described in Mermaid, as they are in markdown.</summary>
static class ADiagram
{
   internal const string Description = "classDiagram\n    class Order {\n        +Total() Money\n    }\n    Order *-- OrderLine";

   ///<summary>The class that it starts on line 2 is never ended.</summary>
   internal const string DescriptionWithAnError = "classDiagram\n    class Order {\n        +Total() Money";

   ///<summary>Of a chain of boxes that is far wider than a window.</summary>
   internal static readonly string DescriptionOfAWideOne = $"flowchart LR\n    {string.Join(" --> ", Enumerable.Range(1, 20).Select(it => $"box{it}[Box number {it}]"))}";

   internal static string InMarkdown(string description, string language = "mermaid") => $"```{language}\n{description}\n```";

   internal static readonly string Markdown = InMarkdown(Description);
   internal static readonly string MarkdownWithAnError = InMarkdown(DescriptionWithAnError);
   internal static readonly string MarkdownOfAWideOne = InMarkdown(DescriptionOfAWideOne);
}
