namespace Mavalonia.Markdown.Controls.Links;

///<summary>Where a link leads.</summary>
///<param name="Target">The <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
///<param name="CopiedTarget">What Copy link in the menu copies: the <paramref name="Target"/>, unless the application says otherwise.</param>
readonly record struct LinkDestination(string Target, string CopiedTarget)
{
   ///<summary>That of what the markdown has, or a caption, which is copied as it is.</summary>
   internal static LinkDestination From(string target) => new(target, target);

   internal static LinkDestination From(TextLink link) => new(link.Target, link.CopiedTarget ?? link.Target);
}
