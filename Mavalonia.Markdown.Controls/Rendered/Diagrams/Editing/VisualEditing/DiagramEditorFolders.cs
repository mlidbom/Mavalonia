namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>Where the <see cref="DiagramEditor"/> has files on the person's computer.</summary>
static class DiagramEditorFolders
{
   static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mavalonia", "DiagramEditor");

   internal static readonly string Files = Path.Combine(Root, "Files");

   ///<summary>What the engine that shows the page stores. Each program has its own: the engine shows nothing in a program that shares the folder of another, and starts it with other settings.</summary>
   internal static readonly string EngineData = Path.Combine(Root, "EngineData", AppDomain.CurrentDomain.FriendlyName);
}
