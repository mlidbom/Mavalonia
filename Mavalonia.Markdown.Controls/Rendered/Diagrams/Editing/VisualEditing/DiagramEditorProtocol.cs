using System.Text.Json;
using Mavalonia.Markdown.Diagrams;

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

   ///<summary>The response to <see cref="CloseDialog"/>, once for each call: whether there was anything to close.</summary>
   internal event Action<bool>? DialogClosed;

   internal event Action? UndoRequested;
   internal event Action? RedoRequested;
   internal event Action? AcceptRequested;
   internal event Action? CancelRequested;

   ///<summary>To be called once for each <see cref="Loaded"/>, before anything else is.</summary>
   internal void Open(string source, DiagramEditorLooks looks) => _page.Run($"diagramEditor.open({ToJson(source)}, {ToJson(looks)})");

   internal void SetSource(string source) => _page.Run($"diagramEditor.setSource({ToJson(source)})");
   internal void SetLooks(DiagramEditorLooks looks) => _page.Run($"diagramEditor.setLooks({ToJson(looks)})");
   internal void SetHistory(bool canUndo, bool canRedo) => _page.Run($"diagramEditor.setHistory({JsonSerializer.Serialize(new { canUndo, canRedo })})");

   ///<summary>Has the page say why the source can't be drawn, until the next call. Null when it can.</summary>
   ///<remarks>The page has its own copy of Mermaid, and would say that in other words, or not at all, as when the diagram is too large for the document.</remarks>
   internal void SetError(DiagramError? error) => _page.Run($"diagramEditor.setError({JsonSerializer.Serialize(error?.Text)})");

   ///<summary>Has what the person is typing in the diagram, if they are, become a part of the source. The page responds with <see cref="LabelFinished"/>, after the edit.</summary>
   internal void FinishLabel() => _page.Run("diagramEditor.finishLabel()");

   ///<summary>Closes the dialog that is open in the page, or else the label being typed there, and drops what was typed, unless that's in the source already. The page responds with <see cref="DialogClosed"/>, after an edit that was on its way.</summary>
   internal void CloseDialog() => _page.Run("diagramEditor.closeDialog()");

   static string ToJson(string text) => JsonSerializer.Serialize(text);
   static string ToJson(DiagramEditorLooks looks) => JsonSerializer.Serialize(new { theme = looks.Theme.GetMermaidName(), background = looks.BackgroundInCss, fontFamily = DiagramFonts.Families });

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
         case "dialogClosed": DialogClosed?.Invoke(message.GetProperty("wasOpen").GetBoolean()); break;
         case "undo": UndoRequested?.Invoke(); break;
         case "redo": RedoRequested?.Invoke(); break;
         case "accept": AcceptRequested?.Invoke(); break;
         case "cancel": CancelRequested?.Invoke(); break;
         case "drawn": break; // It's the document that says whether the source can be drawn: see SetError.
      }
   }

   DiagramEdit ReadEdit(JsonElement message)
   {
      _lastEdit = _lastEditBeforeLoading + message.GetProperty("edit").GetInt32();
      return new DiagramEdit(message.GetProperty("source").GetString()!, message.GetProperty("previous").GetString()!, _lastEdit);
   }
}
