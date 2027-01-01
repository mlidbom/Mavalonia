namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>What somebody writes tabs for before the text of a line.</summary>
[Flags]
enum UseOfTabs
{
   None = 0,

   ///<summary>To indent the line.</summary>
   Indenting = 1,

   ///<summary>Between the marker of a list item and its text.</summary>
   AfterMarkers = 2
}
