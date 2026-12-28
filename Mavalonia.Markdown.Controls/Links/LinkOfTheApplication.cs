namespace Mavalonia.Markdown.Controls.Links;

///<summary>A link that the application shows where the markdown has none, apart from what text it's over: where it leads, and how it looks.</summary>
///<param name="Destination">Where it leads.</param>
///<param name="Looks">How it looks.</param>
readonly record struct LinkOfTheApplication(LinkDestination Destination, LinkLooks Looks)
{
   internal static LinkOfTheApplication Of(TextLink link) => new(LinkDestination.From(link), new LinkLooks(link.Underline, link.Foreground));
   internal static LinkOfTheApplication Of(SourceLink link) => new(LinkDestination.From(link.Target), new LinkLooks(link.Underline, link.Foreground));
}
