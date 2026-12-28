namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>What a click on a link in a <see cref="DiagramCaption"/> does.</summary>
///<param name="Page">The address of the page that it leads to. Null when it opens the window that the diagram is edited in.</param>
sealed record CaptionLink(string? Page)
{
   internal static readonly CaptionLink ToEditTheDiagram = new(Page: null);
}
