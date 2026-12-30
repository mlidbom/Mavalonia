namespace Mavalonia.Markdown.Controls;

///<summary>How a diff is shown: code in the language <c>diff</c>.</summary>
public enum DiffLayout
{
   ///<summary>As it's written: in one text, with a sign before each line that was removed or added.</summary>
   Unified,

   ///<summary>As two texts beside each other: what the code was before the change, and what it is after that.</summary>
   SideBySide
}
