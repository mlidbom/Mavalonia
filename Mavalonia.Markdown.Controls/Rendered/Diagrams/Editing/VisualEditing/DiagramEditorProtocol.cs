using System.Text.Json;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>What the application and the page of the <see cref="DiagramEditor"/> send each other: calls in JavaScript to the page, and messages in JSON from it. The README.md of the package Visimer describes them all.</summary>
sealed class DiagramEditorProtocol
{
   readonly IDiagramEditorPage _page;

   ///<summary>The <see cref="DiagramEdit.Number"/> of the last edit, and of the last before the page was loaded: that numbers its edits from 1 again each time it's loaded.</summary>
   int _lastEdit, _lastEditBeforeLoading;

   internal DiagramEditorProtocol(IDiagramEditorPage page)
   {
      _page = page;
      page.MessageReceived += message => Receive(JsonElement.Parse(message));
   }

   ///<summary>The page is ready for <see cref="Open"/>. Raised again when it's loaded again.</summary>
   internal event Action? Loaded;

   internal event Action<DiagramEdit>? Edited;

   ///<summary>The response to <see cref="FinishLabel"/>: whether what was typed is a part of the source now. Otherwise the page says why it can't be, and the person can go on typing.</summary>
   internal event Action<bool>? LabelFinished;

   internal event Action? UndoRequested;
   internal event Action? RedoRequested;
   internal event Action? AcceptRequested;
   internal event Action? CancelRequested;

   ///<summary>To be called once for each <see cref="Loaded"/>, before anything else is.</summary>
   internal void Open(string source, DiagramEditorLooks looks) => _page.Run($"diagramEditor.open({ToJson(source)}, {ToJson(looks)})");

   internal void SetSource(string source) => _page.Run($"diagramEditor.setSource({ToJson(source)})");
   internal void SetLooks(DiagramEditorLooks looks) => _page.Run($"diagramEditor.setLooks({ToJson(looks)})");
   internal void SetHistory(bool canUndo, bool canRedo) => _page.Run($"diagramEditor.setHistory({JsonSerializer.Serialize(new { canUndo, canRedo })})");

   ///<summary>Has what the person is typing in the diagram, if they are, become a part of the source. The page responds with <see cref="LabelFinished"/>, after the edit.</summary>
   internal void FinishLabel() => _page.Run("diagramEditor.finishLabel()");

   static string ToJson(string text) => JsonSerializer.Serialize(text);
   static string ToJson(DiagramEditorLooks looks) => JsonSerializer.Serialize(new { theme = looks.Theme, background = looks.BackgroundInCss });

   void Receive(JsonElement message)
   {
      switch(message.GetProperty("kind").GetString())
      {
         case "loaded":
            _lastEditBeforeLoading = _lastEdit;
            Loaded?.Invoke();
            break;
         case "edited": Edited?.Invoke(ReadEdit(message)); break;
         case "finished": LabelFinished?.Invoke(message.GetProperty("isWritten").GetBoolean()); break;
         case "undo": UndoRequested?.Invoke(); break;
         case "redo": RedoRequested?.Invoke(); break;
         case "accept": AcceptRequested?.Invoke(); break;
         case "cancel": CancelRequested?.Invoke(); break;
         case "drawn": break; // The page itself says when the source can't be drawn.
      }
   }

   DiagramEdit ReadEdit(JsonElement message)
   {
      _lastEdit = _lastEditBeforeLoading + message.GetProperty("edit").GetInt32();
      return new DiagramEdit(message.GetProperty("source").GetString()!, message.GetProperty("previous").GetString()!, _lastEdit);
   }
}
