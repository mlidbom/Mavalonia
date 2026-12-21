namespace Mavalonia.Markdown.Controls.Links;

///<summary>A link that the application shows where the markdown has none, apart from what text it's over: where it leads, and how it looks.</summary>
///<param name="Target">Where it leads: the <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
///<param name="Looks">How it looks.</param>
readonly record struct LinkOfTheApplication(string Target, LinkLooks Looks)
{
   internal static LinkOfTheApplication Of(TextLink link) => new(link.Target, new LinkLooks(link.Underline, link.Foreground));
   internal static LinkOfTheApplication Of(SourceLink link) => new(link.Target, new LinkLooks(link.Underline, link.Foreground));
}
