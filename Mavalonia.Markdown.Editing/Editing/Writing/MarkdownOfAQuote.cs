namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes markdown as a quote of it.</summary>
static class MarkdownOfAQuote
{
   internal static string Of(string markdown) => string.Join('\n', markdown.Trim('\r', '\n').ReplaceLineEndings("\n").Split('\n').Select(it => it.Length == 0 ? ">" : "> " + it));
}
