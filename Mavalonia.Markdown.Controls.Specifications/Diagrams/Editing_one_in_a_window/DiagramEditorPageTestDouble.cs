using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>Stands in for the page of the diagram editor, which only a real window can show. It remembers what it's told to show, and sends what the page sends when a person does something there.</summary>
class DiagramEditorPageTestDouble : IDiagramEditorPage
{
   int _edits;

   ///<summary>What becomes of the source once the label being typed is a part of it. Null when none is being typed.</summary>
   Func<string, string>? _label;

   ///<summary>What an edit that is on its way changes. Null when there is none.</summary>
   Func<string, string>? _pendingChange;

   ///<summary>How many calls to close the dialog it hasn't responded to.</summary>
   int _pendingClosings;

   public Control Control { get; } = new Border { Focusable = true };
   public Color Background { set {} }

   public event Action<string>? MessageReceived;
   public event Action<DiagramEditorFailure>? Failed;

   ///<summary>False for one that hangs, or takes long to load.</summary>
   internal bool Responds { get; set; } = true;

   ///<summary>False for one that is typed what can't be a label.</summary>
   internal bool IsLabelValid { get; set; } = true;

   ///<summary>The source of the diagram that it shows. Null before it's loaded.</summary>
   internal string? Source { get; private set; }

   ///<summary>Why it says that the source can't be drawn. Null when it says nothing.</summary>
   internal string? Error { get; private set; }

   internal string? Theme { get; private set; }

   ///<summary>Whether it asks for something in a dialog, such as the name of a new property.</summary>
   internal bool HasDialog { get; set; }

   internal bool CanUndo { get; private set; }
   internal bool CanRedo { get; private set; }

   public void Load()
   {
      if(Responds) FinishLoading();
   }

   ///<summary>Also when a person has it loaded again.</summary>
   internal void FinishLoading()
   {
      (_edits, _pendingClosings) = (0, 0);
      Send(new { kind = "loaded" });
   }

   public void Run(string script)
   {
      var (function, arguments) = Read(script);
      switch(function)
      {
         case "open":
            Source = arguments[0].GetString();
            Theme = arguments[1].GetProperty("theme").GetString();
            break;
         case "setSource": Source = arguments[0].GetString(); break;
         case "setError": Error = arguments[0].GetString(); break;
         case "setLooks": Theme = arguments[0].GetProperty("theme").GetString(); break;
         case "setHistory": (CanUndo, CanRedo) = (arguments[0].GetProperty("canUndo").GetBoolean(), arguments[0].GetProperty("canRedo").GetBoolean()); break;
         case "finishLabel" when Responds: FinishLabel(); break;
         case "finishLabel": break;
         case "closeDialog":
            _pendingClosings++;
            if(Responds) CloseDialogs();
            break;
         default: throw new ArgumentException($"The page has no {function}.", nameof(script));
      }
   }

   static (string Function, JsonElement Arguments) Read(string script)
   {
      const string page = "diagramEditor.";
      var start = script.IndexOf('(', StringComparison.Ordinal);
      return (script[page.Length..start], JsonElement.Parse($"[{script[(start + 1)..^1]}]"));
   }

   public void Focus() => Control.Focus();

   void FinishLabel()
   {
      if(_label is not null && IsLabelValid)
      {
         Change(_label);
         _label = null;
      }

      Send(new { kind = "finished", isWritten = _label is null });
   }

   ///<summary>Responds to each call that it hasn't responded to, as one does that has only been slow.</summary>
   internal void RespondAfterAll()
   {
      Responds = true;
      CloseDialogs();
   }

   void CloseDialogs()
   {
      for(; _pendingClosings > 0; _pendingClosings--)
      {
         if(_pendingChange is {} change) Change(change);
         _pendingChange = null;
         var wasOpen = HasDialog;
         HasDialog = false;
         Send(new { kind = "dialogClosed", wasOpen });
      }
   }

   ///<summary>As a person does by one edit in the diagram, which changes the source as each of <paramref name="changes"/> says, one after the other: a label is written at each pause in the typing.</summary>
   internal void Change(params Func<string, string>[] changes)
   {
      _edits++;
      foreach(var change in changes) SendEdit(Source!, change);
   }

   ///<summary>As by an edit that the page sends only with its next response.</summary>
   internal void ChangeLater(Func<string, string> change) => _pendingChange = change;

   ///<summary>As when the source is changed while an edit of the one before, <paramref name="previous"/>, is on its way.</summary>
   internal void ChangeOutdated(string previous, Func<string, string> change)
   {
      _edits++;
      SendEdit(previous, change);
   }

   void SendEdit(string previous, Func<string, string> change)
   {
      Source = change(previous);
      Send(new { kind = "edited", source = Source, previous, edit = _edits });
   }

   ///<summary>Types a label, and doesn't finish that.</summary>
   internal void TypeLabel(Func<string, string> change) => _label = change;

   ///<param name="kind">As the page calls it, such as <c>undo</c>.</param>
   internal void Request(string kind) => Send(new { kind });

   internal void Fail(DiagramEditorFailureKind kind, string details)
   {
      Failed?.Invoke(new DiagramEditorFailure(kind, details));
      HeadlessWindow.DoWhatIsPending();
   }

   void Send(object message)
   {
      MessageReceived?.Invoke(JsonSerializer.Serialize(message));
      HeadlessWindow.DoWhatIsPending();
   }
}
