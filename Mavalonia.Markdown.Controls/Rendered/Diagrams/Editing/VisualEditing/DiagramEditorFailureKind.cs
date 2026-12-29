namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

enum DiagramEditorFailureKind
{
   ///<summary>The computer has no Microsoft Edge WebView2 Runtime, which is what shows the page on Windows.</summary>
   EngineNotInstalled = 1,

   ///<summary>The page couldn't be loaded, or hasn't been in time.</summary>
   NotShown,

   ///<summary>What shows the page has ended, or crashed.</summary>
   Stopped,

   ///<summary>The page is shown, but hasn't responded in time.</summary>
   NotResponding
}
