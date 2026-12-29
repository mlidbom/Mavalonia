namespace Mavalonia.Markdown.Controls.Help;

///<summary>Something that a person can do in a <see cref="MarkdownEditor"/>, and how.</summary>
///<param name="Action">What they can do, such as <c>Next cell</c>.</param>
///<param name="Way">How they do it, such as <c>Tab</c>.</param>
sealed record HelpEntry(string Action, string Way)
{
   ///<summary>Null when there is no way to do it: when each of <paramref name="ways"/> is null, such as for keys that the application has set to none.</summary>
   internal static HelpEntry? CreateOrNull(string action, params IEnumerable<string?> ways)
   {
      var way = string.Join(", or ", ways.OfType<string>());
      return way.Length == 0 ? null : new HelpEntry(action, char.ToUpperInvariant(way[0]) + way[1..]);
   }
}
