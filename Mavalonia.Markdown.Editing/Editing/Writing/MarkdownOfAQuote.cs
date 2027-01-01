using Mavalonia.Markdown.Editing.Edits.Tabs;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes markdown as a quote of it.</summary>
static class MarkdownOfAQuote
{
   internal static string Of(string markdown) => string.Join('\n', ExpandedTabs.In(markdown).Trim('\r', '\n').ReplaceLineEndings("\n").Split('\n').Select(it => it.Length == 0 ? ">" : "> " + it));
}
