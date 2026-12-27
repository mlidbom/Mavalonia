namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>Diagrams described in Mermaid, as they are in markdown.</summary>
static class ADiagram
{
   internal const string Description = "classDiagram\n    class Order {\n        +Total() Money\n    }\n    Order *-- OrderLine";

   ///<summary>The class that it starts on line 2 is never ended.</summary>
   internal const string DescriptionWithAnError = "classDiagram\n    class Order {\n        +Total() Money";

   ///<summary>Of a chain of boxes that is wider than a window.</summary>
   internal static readonly string DescriptionOfAWideOne = $"flowchart LR\n    {string.Join(" --> ", Enumerable.Range(1, 8).Select(it => $"box{it}[Box number {it}]"))}";

   ///<summary>Of messages between two participants, the first of which is <paramref name="message"/>.</summary>
   internal static string DescriptionOfASequenceWith(string message) => $"""
                                                                         sequenceDiagram
                                                                             participant Cloyt
                                                                             participant Aigent
                                                                             Cloyt->>Aigent: {message}
                                                                             Aigent->>Cloyt: Load a skill
                                                                             Cloyt-->>Aigent: Its text, and a list of the skills inside it
                                                                         """.ReplaceLineEndings("\n");

   internal static string InMarkdown(string description, string language = "mermaid") => $"```{language}\n{description}\n```";

   internal static readonly string Markdown = InMarkdown(Description);
   internal static readonly string MarkdownOfAWideOne = InMarkdown(DescriptionOfAWideOne);
}
