namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>What a click on a link in a <see cref="DiagramCaption"/> does.</summary>
abstract record CaptionLink
{
   CaptionLink() {}

   ///<summary>Leads to a page about the type of the diagram.</summary>
   ///<param name="Address">That of the page.</param>
   internal sealed record Page(string Address) : CaptionLink;

   ///<summary>Opens the window that the diagram is edited in.</summary>
   internal sealed record Edit : CaptionLink;

   ///<summary>Opens the diagram in a window of its own, where a person only reads it.</summary>
   internal sealed record Open : CaptionLink;
}
