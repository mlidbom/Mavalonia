namespace Mavalonia.Markdown.Differences;

///<summary>How a line of one text or the other takes part in the difference between them.</summary>
public enum DifferenceKind
{
   ///<summary>Both texts have it.</summary>
   Unchanged,

   ///<summary>Only the former text has it.</summary>
   Removed,

   ///<summary>Only the latter text has it.</summary>
   Added
}
