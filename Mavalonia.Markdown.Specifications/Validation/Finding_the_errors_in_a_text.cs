using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Validation;
using static Compze.Must.MustActions;

namespace Mavalonia.Markdown.Specifications.Validation;

public class Finding_the_errors_in_a_text
{
   const string Diagram = "```mermaid\nflowchart LR\n    A[One] --> B[Two]\n```";

   ///<summary>The first parenthesis is on line 2 of the diagram, in column 11.</summary>
   const string DiagramWithAnError = "```mermaid\nflowchart LR\n    A[One (1)] --> B[Two]\n```";

   const string ErrorInTheDiagram = "Expected label text or `]`, got `(`; to use brackets in a label, put it in quotes, e.g. `A[\"a (b)\"]`.";

   static string InADiagram(string description) => $"```mermaid\n{description}\n```";

   static async Task<IReadOnlyList<string>> ErrorsIn(string markdown, ICodeFiles? codeFiles = null) => [..(await MarkdownValidator.FindErrorsAsync(markdown, codeFiles)).Select(it => it.ToString())];

   static async Task<string> TheErrorOf(string description) => (await ErrorsIn(InADiagram(description))).Single();

   public class finds_none_in : Finding_the_errors_in_a_text
   {
      [XF] public async Task an_empty_text() => (await ErrorsIn("")).Must().BeEmpty();
      [XF] public async Task text_without_diagrams() => (await ErrorsIn("# One\n\n**two** `three` [four](five)\n\n```\n(\n```")).Must().BeEmpty();
      [XF] public async Task a_diagram_that_can_be_drawn() => (await ErrorsIn($"one\n\n{Diagram}\n\ntwo")).Must().BeEmpty();
      [XF] public async Task a_block_in_another_language() => (await ErrorsIn(DiagramWithAnError.Replace("mermaid", "text", StringComparison.Ordinal))).Must().BeEmpty();
      [XF] public async Task a_diagram_that_no_fence_ends_which_is_shown_as_code() => (await ErrorsIn(DiagramWithAnError[..^3])).Must().BeEmpty();
      [XF] public async Task a_line_that_includes_code_where_the_application_gives_no_files() => (await ErrorsIn("[!code-csharp[](missing.cs)]")).Must().BeEmpty();
   }

   public class tells_where_in_the_whole_text_an_error_in_a_diagram_is : Finding_the_errors_in_a_text
   {
      [XF] public async Task at_the_start_of_the_text() => (await ErrorsIn(DiagramWithAnError)).Must().SequenceEqual([$"Line 3, column 11: {ErrorInTheDiagram}"]);
      [XF] public async Task after_other_text() => (await ErrorsIn($"one\n\ntwo\n\n{DiagramWithAnError}")).Must().SequenceEqual([$"Line 7, column 11: {ErrorInTheDiagram}"]);
      [XF] public async Task in_a_text_with_the_line_breaks_of_Windows() => (await ErrorsIn($"one\n\ntwo\n\n{DiagramWithAnError}".ReplaceLineEndings("\r\n"))).Must().SequenceEqual([$"Line 7, column 11: {ErrorInTheDiagram}"]);
      [XF] public async Task in_a_quote() => (await ErrorsIn($"> {DiagramWithAnError.ReplaceLineEndings("\n> ")}")).Must().SequenceEqual([$"Line 3, column 13: {ErrorInTheDiagram}"]);
      [XF] public async Task in_an_item_of_a_list() => (await ErrorsIn($"- one\n\n  {DiagramWithAnError.ReplaceLineEndings("\n  ")}")).Must().SequenceEqual([$"Line 5, column 13: {ErrorInTheDiagram}"]);
      [XF] public async Task at_the_end_of_a_line() => (await TheErrorOf("sequenceDiagram\n    A->>B")).Must().StartWith("Line 3, column 10: ");
      [XF] public async Task at_the_end_of_the_diagram() => (await TheErrorOf("classDiagram")).Must().StartWith("Line 2, column 13: ");
   }

   [XF] public async Task tells_of_each_diagram_with_an_error_from_the_first_to_the_last() =>
      (await ErrorsIn($"{DiagramWithAnError}\n\n{Diagram}\n\n{DiagramWithAnError}")).Must().SequenceEqual([$"Line 3, column 11: {ErrorInTheDiagram}", $"Line 13, column 11: {ErrorInTheDiagram}"]);

   public class tells_in_other_words_than_Mermaid : Finding_the_errors_in_a_text
   {
      const string HowToSayTheType = "The first line has to say the type, such as `flowchart LR`, `sequenceDiagram` or `classDiagram`.";

      [XF] public async Task that_there_is_no_such_type_of_diagram() => (await TheErrorOf("%% a comment\nflowchar LR\n    A --> B")).Must().Be($"Line 3, column 1: There is no type of diagram called `flowchar`. {HowToSayTheType}");
      [XF] public async Task that_there_is_no_such_type_when_half_a_character_is_in_it_which_is_replaced() => (await TheErrorOf($"flow{(char)0xD83D}chart LR\n    A --> B")).Must().Be($"Line 2, column 1: There is no type of diagram called `flow{(char)0xFFFD}chart`. {HowToSayTheType}");
      [XF] public async Task that_there_are_only_comments() => (await TheErrorOf("%% a comment")).Must().Be($"Line 1, column 1: There is no diagram in it. {HowToSayTheType}");
      [XF] public async Task that_there_is_nothing_to_draw() => (await TheErrorOf("flowchart LR")).Must().Be("Line 1, column 1: There is nothing in it that can be drawn.");

      public class that_a_diagram_is_too_large : tells_in_other_words_than_Mermaid
      {
         const string TooLarge = "Line 1, column 1: The diagram is too large to be drawn. Divide it into smaller ones.";

         [XF] public async Task as_it_is_longer_than_Mermaid_takes() => (await TheErrorOf($"flowchart TD\n    {string.Join(" --> ", Enumerable.Repeat("a", 12_500))}")).Must().Be(TooLarge);
         [XF] public async Task as_it_has_more_arrows_than_Mermaid_takes() => (await TheErrorOf($"flowchart TD\n    {string.Join(" & ", Enumerable.Range(1, 100))} --> {string.Join(" & ", Enumerable.Range(101, 100))}")).Must().Be(TooLarge);
         [XF] public async Task as_too_many_of_its_parts_are_inside_one_another() => (await TheErrorOf($"flowchart TD\n{string.Concat(Enumerable.Range(1, 600).Select(it => $"subgraph part{it}\n"))}a --> b\n{string.Concat(Enumerable.Repeat("end\n", 600))}".TrimEnd())).Must().Be(TooLarge);
         [XF] public async Task as_its_text_would_be_a_million_pixels_high() => (await TheErrorOf("%%{init: {\"fontSize\": 1e6}}%%\nsequenceDiagram\n    A->>B: Hi")).Must().Be(TooLarge);
      }

      public class that_a_diagram_takes_too_long : tells_in_other_words_than_Mermaid
      {
         ///<summary>It would take about 10 seconds.</summary>
         static readonly string Description = $"gitGraph{string.Concat(Enumerable.Repeat("\ncommit", 7_000))}";

         [XF] public async Task and_the_one_after_it_can_be_drawn() => (await ErrorsIn($"{InADiagram(Description)}\n\n{Diagram}\n\n{DiagramWithAnError}")).Must().SequenceEqual(
         [
            "Line 1, column 1: The diagram takes longer than 5 seconds to draw. Divide it into smaller ones.",
            $"Line {Description.Split('\n').Length + 11}, column 11: {ErrorInTheDiagram}"
         ]);
      }
   }

   [XF] public async Task finds_the_same_when_many_texts_are_checked_at_once()
   {
      var errors = await Task.WhenAll(Enumerable.Range(1, 40).Select(it => ErrorsIn(it % 2 == 0 ? Diagram : DiagramWithAnError)));
      errors.Select(it => it.Count).Must().SequenceEqual(Enumerable.Range(1, 40).Select(it => it % 2));
   }

   [XF] public async Task ends_when_it_is_cancelled() => await InvokingAsync(async () => await MarkdownValidator.FindErrorsAsync(Diagram, cancellationToken: new CancellationToken(canceled: true))).Must().ThrowAsync<OperationCanceledException>();

   public class where_the_application_gives_files_to_include_code_from : Finding_the_errors_in_a_text
   {
      sealed class CodeFiles : ICodeFiles
      {
         public Task<string?> TextOf(string path) => Task.FromResult(path == "a.cs" ? "class A;\n" : null);
         public event EventHandler? Changed { add {} remove {} }
      }

      [XF] public async Task it_finds_none_where_the_code_is_there() => (await ErrorsIn("[!code-csharp[](a.cs)]", new CodeFiles())).Must().BeEmpty();
      [XF] public async Task it_tells_of_a_file_that_is_not_there() => (await ErrorsIn("one\n\n[!code-csharp[](b.cs)]", new CodeFiles())).Must().SequenceEqual(["Line 3, column 1: There is no file b.cs that can be shown."]);
      [XF] public async Task it_tells_of_a_region_that_is_not_there() => (await ErrorsIn("[!code-csharp[](a.cs#Two)]", new CodeFiles())).Single().Must().StartWith("Line 1, column 1: a.cs has no ");
      [XF] public async Task it_tells_of_those_and_of_diagrams_in_the_order_of_the_text() => (await ErrorsIn($"{DiagramWithAnError}\n\n[!code-csharp[](b.cs)]\n\n{DiagramWithAnError}", new CodeFiles())).Select(it => it.Split(':')[0]).Must().SequenceEqual(["Line 3, column 11", "Line 6, column 1", "Line 10, column 11"]);
   }
}
