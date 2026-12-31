using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>What makes a line a list item or a heading when the line starts with it and a space follows it, such as <c>-</c>, <c>1.</c> or <c>##</c>.</summary>
static partial class BlockMarker
{
   ///<summary>Whether a line that so far is <paramref name="startOfALine"/> is a marker and nothing else.</summary>
   internal static bool IsAllOf(string startOfALine) => Marker().IsMatch(startOfALine);

   [GeneratedRegex(@"^\s*([-*+]|\d{1,9}[.)]|#{1,6})$")]
   private static partial Regex Marker();
}
