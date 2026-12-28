namespace Mavalonia.Markdown.Editing;

///<summary>What came of putting other code in place of that of an <see cref="EditedDiagram"/>.</summary>
enum DiagramReplacementOutcome
{
   Replaced,

   ///<summary>Nothing was replaced, as somebody else has changed the code in the document since it was read.</summary>
   ChangedMeanwhile,

   ///<summary>Nothing was replaced, as the diagram is no longer in the document, or another document is edited.</summary>
   Gone
}
