namespace Mavalonia.Markdown.Editing;

///<summary>What came of writing what an <see cref="EditedDiagram"/> has been changed into in its document.</summary>
enum DiagramWriteOutcome
{
   Written,

   ///<summary>Nothing was written, as somebody else has changed the code in the document since it was read.</summary>
   ChangedMeanwhile,

   ///<summary>Nothing was written, as the diagram is no longer in the document, or another document is edited.</summary>
   Gone
}
