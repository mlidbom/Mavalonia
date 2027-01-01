namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>Markdown on a single line, with its white space to be seen: <c>⏎</c> for a line break, <c>⇥</c> for a tab, <c>‸</c> for the caret, and what is selected between <c>⟦</c> and <c>⟧</c>.</summary>
static class VisibleMarkdown
{
   internal static string Of(string markdown, TextSelection selection) =>
      Of(selection.IsEmpty
            ? markdown.Insert(selection.Caret, "‸")
            : markdown.Insert(selection.End, "⟧").Insert(selection.Start, "⟦"));

   internal static string Of(string text) => text.Replace('\n', '⏎').Replace('\t', '⇥');
}
