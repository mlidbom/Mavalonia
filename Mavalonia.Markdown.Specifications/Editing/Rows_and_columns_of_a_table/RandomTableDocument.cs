namespace Mavalonia.Markdown.Specifications.Editing.Rows_and_columns_of_a_table;

///<summary>A document with a table, in or after something else, whose cells have markup that may mean something else beside other cells.</summary>
static class RandomTableDocument
{
   static readonly string[] Cells = ["", "a", "**b**", "`c`", "`", "``", "*", "**", "[", "](x)", "[d](e)", "\\|", "`f\\|g`", "\\", "C:\\h\\", "<b>", "!", "&amp;", "~~", "- i", "# j", "---", "~~k~~ l", "[ ](x)", "https://m.n"];

   ///<summary>What comes before the table, and what each line of it after the first starts with to be in the same quote or list item.</summary>
   static readonly (string Markdown, string LinePrefix)[] Before = [("", ""), ("o\n\n", ""), ("> ", "> "), ("- ", "  "), ("1. p\n2. ", "   ")];

   static readonly string[] After = ["", "\n\nq"];

   internal static string Create(Random random)
   {
      var (before, after) = (Any(Before), Any(After));
      var columnCount = random.Next(1, 4);
      var rows = Enumerable.Range(0, random.Next(1, 4)).Select(CreateRow).ToList();
      var delimiterRow = CreateLine(columnCount, () => random.Next(3) == 0 ? ":-:" : "---");

      return before.Markdown + string.Join($"\n{before.LinePrefix}", [rows[0], delimiterRow, ..rows.Skip(1)]) + after;

      // One of those under the header may have too few cells.
      string CreateRow(int index) => CreateLine(index > 0 && random.Next(4) == 0 ? random.Next(1, columnCount + 1) : columnCount, () => $" {Any(Cells)} ");

      T Any<T>(IReadOnlyList<T> choices) => choices[random.Next(choices.Count)];
   }

   static string CreateLine(int cellCount, Func<string> createCell) => "|" + string.Concat(Enumerable.Range(0, cellCount).Select(_ => $"{createCell()}|"));
}
