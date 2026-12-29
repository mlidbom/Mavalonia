using System.Text.Json;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>What the application tells the page of the <see cref="DiagramEditor"/>, as JavaScript, and what the page tells it, as messages in JSON. All of it is described in the README.md of the package Visimer.</summary>
sealed class DiagramEditorProtocol
{
   readonly IDiagramEditorPage _page;

   internal DiagramEditorProtocol(IDiagramEditorPage page)
   {
      _page = page;
      page.MessageReceived += message => Receive(JsonElement.Parse(message));
   }

   ///<summary>The page is ready for <see cref="Open"/>. Raised again when it's loaded again.</summary>
   internal event Action? Loaded;

   internal event Action<DiagramEdit>? Edited;

   ///<summary>The answer to <see cref="FinishLabel"/>: whether what was typed is a part of the source now. Otherwise the page says why it can't be, and the person can go on typing.</summary>
   internal event Action<bool>? LabelFinished;

   internal event Action? UndoRequested;
   internal event Action? RedoRequested;
   internal event Action? AcceptRequested;
   internal event Action? CancelRequested;

   ///<summary>To be called once for each <see cref="Loaded"/>, before anything else is.</summary>
   internal void Open(string source, DiagramEditorLooks looks) => _page.Run($"diagramEditor.open({InJson(source)}, {InJson(looks)})");

   internal void SetSource(string source) => _page.Run($"diagramEditor.setSource({InJson(source)})");
   internal void SetLooks(DiagramEditorLooks looks) => _page.Run($"diagramEditor.setLooks({InJson(looks)})");
   internal void SetHistory(bool canUndo, bool canRedo) => _page.Run($"diagramEditor.setHistory({JsonSerializer.Serialize(new { canUndo, canRedo })})");

   ///<summary>Has what the person is typing in the diagram, if they are, become a part of the source. The page tells the end of it as <see cref="LabelFinished"/>, after the edit.</summary>
   internal void FinishLabel() => _page.Run("diagramEditor.finishLabel()");

   static string InJson(string text) => JsonSerializer.Serialize(text);
   static string InJson(DiagramEditorLooks looks) => JsonSerializer.Serialize(new { theme = looks.Theme, background = looks.BackgroundInCss });

   void Receive(JsonElement message)
   {
      switch(message.GetProperty("kind").GetString())
      {
         case "loaded": Loaded?.Invoke(); break;
         case "edited": Edited?.Invoke(new DiagramEdit(message.GetProperty("source").GetString()!, message.GetProperty("previous").GetString()!, message.GetProperty("edit").GetInt32())); break;
         case "finished": LabelFinished?.Invoke(message.GetProperty("isWritten").GetBoolean()); break;
         case "undo": UndoRequested?.Invoke(); break;
         case "redo": RedoRequested?.Invoke(); break;
         case "accept": AcceptRequested?.Invoke(); break;
         case "cancel": CancelRequested?.Invoke(); break;
      }
   }
}
