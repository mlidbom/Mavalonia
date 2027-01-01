using Avalonia;
using Avalonia.Controls;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>Shows the diagram that a source describes, for a person to edit by clicking, dragging and typing in the diagram itself. When that doesn't work, it says why instead.</summary>
///<remarks>Our fork of Visimer does that, in a web page: <see cref="IDiagramEditorPage"/>. The source and its history are the application's, which is notified of the person's edits.</remarks>
sealed class DiagramEditor : Panel
{
   ///<summary>Many times longer than it takes for the page to be loaded, or to respond.</summary>
   internal static readonly TimeSpan DefaultResponseTimeout = TimeSpan.FromSeconds(5);

   readonly IDiagramEditorPage _page;
   readonly DiagramEditorProtocol _protocol;
   readonly DiagramEditorFailureView _failureView = new() { IsVisible = false };

   ///<summary>What the page shows, or is to show once it's loaded.</summary>
   string _source = "";

   DiagramError? _error;
   DiagramEditorLooks _looks;
   (bool CanUndo, bool CanRedo) _history;
   bool _isLoaded;

   ///<summary>Completed once the page has responded whether the label being typed is a part of the source. Null while no response is awaited.</summary>
   TaskCompletionSource<bool>? _labelFinished;

   ///<summary>One for each <see cref="DiagramEditorProtocol.CloseDialog"/> that the page hasn't responded to, in the order of the calls. Completed once it has, or once that isn't to be awaited any more.</summary>
   readonly Queue<TaskCompletionSource<bool>> _dialogClosings = new();

   internal DiagramEditor(IDiagramEditorPage page)
   {
      _page = page;
      _page.MessageReceived += _ => HideFailure(); // It works, however late. The protocol gets the message after this.
      _page.Failed += Fail;
      _protocol = new DiagramEditorProtocol(page);
      _protocol.Loaded += Open;
      _protocol.Edited += HandleEdit;
      _protocol.LabelFinished += isWritten => _labelFinished?.TrySetResult(isWritten);
      _protocol.DialogClosed += HandleDialogClosed;
      Children.Add(page.Control);
      Children.Add(_failureView);
   }

   ///<summary>Null where <paramref name="window"/> can't show the page.</summary>
   internal static DiagramEditor? CreateFor(TopLevel window) => DiagramEditorWebView.IsSupportedIn(window) ? new DiagramEditor(new DiagramEditorWebView(window)) : null;

   ///<summary>How long the page may take to be loaded, or to respond, before that is a failure.</summary>
   internal TimeSpan ResponseTimeout { get; init; } = DefaultResponseTimeout;

   ///<summary>Raised with each edit that the person has made in the source that is shown.</summary>
   internal event Action<DiagramEdit>? Edited;

   internal event Action? UndoRequested { add => _protocol.UndoRequested += value; remove => _protocol.UndoRequested -= value; }
   internal event Action? RedoRequested { add => _protocol.RedoRequested += value; remove => _protocol.RedoRequested -= value; }
   internal event Action? AcceptRequested { add => _protocol.AcceptRequested += value; remove => _protocol.AcceptRequested -= value; }
   internal event Action? CancelRequested { add => _protocol.CancelRequested += value; remove => _protocol.CancelRequested -= value; }

   bool HasFailed => _failureView.IsVisible;

   ///<summary>Whether the page is out of the window for good, since what shows it has ended.</summary>
   bool HasStopped => !Children.Contains(_page.Control);

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      _page.Load();
      FailAfterLoadingTimeout().SurfaceExceptions();
   }

   async Task FailAfterLoadingTimeout()
   {
      await Task.Delay(ResponseTimeout);
      if(!_isLoaded && !HasFailed) Fail(new DiagramEditorFailure(DiagramEditorFailureKind.NotShown));
   }

   internal void Show(string source, MarkdownAppearance appearance)
   {
      _failureView.Appearance = appearance;
      ShowLooks(DiagramEditorLooks.From(appearance));
      if(source == _source) return;

      _source = source;
      if(_isLoaded) _protocol.SetSource(source);
   }

   ///<param name="error">Why the source can't be drawn in the document. Null when it can.</param>
   internal void ShowError(DiagramError? error)
   {
      if(error == _error) return;

      _error = error;
      if(_isLoaded) _protocol.SetError(error);
   }

   void ShowLooks(DiagramEditorLooks looks)
   {
      if(looks == _looks) return;

      _looks = looks;
      _page.Background = looks.Background;
      if(_isLoaded) _protocol.SetLooks(looks);
   }

   ///<summary>Shows whether there is anything to undo and redo, on the buttons for that.</summary>
   internal void ShowHistory(bool canUndo, bool canRedo)
   {
      if((canUndo, canRedo) == _history) return;

      _history = (canUndo, canRedo);
      if(_isLoaded) _protocol.SetHistory(canUndo, canRedo);
   }

   ///<summary>Has what the person is typing in the diagram, if they are, become a part of the source, which raises <see cref="Edited"/>.</summary>
   ///<returns>False when it can't be a part of it, or that isn't known. The diagram then says why, and has the keyboard focus, for the person to go on. Also false when this is called again before that is known: the first caller goes on then.</returns>
   internal async Task<bool> TryFinishLabel()
   {
      if(!_isLoaded || HasFailed) return true;

      if(_labelFinished is not null) return false;

      _labelFinished = new TaskCompletionSource<bool>();
      _protocol.FinishLabel();
      var isWritten = await AwaitResponse(_labelFinished);
      _labelFinished = null;
      if(!isWritten && !HasFailed) _page.Focus();
      return isWritten;
   }

   ///<summary>Closes the dialog that is open in the diagram, or drops what the person has typed there that isn't a part of the source. Leaves the keyboard focus where it is.</summary>
   ///<remarks>To be called only while the page doesn't have the keyboard focus: nothing that is being typed in it is a part of the source yet.</remarks>
   ///<returns>False when there was neither, and also when that isn't known, as the page isn't loaded, has failed or doesn't respond.</returns>
   internal async Task<bool> TryCloseDialog()
   {
      if(!_isLoaded || HasFailed) return false;

      var closed = new TaskCompletionSource<bool>();
      _dialogClosings.Enqueue(closed);
      _protocol.CloseDialog();
      return await AwaitResponse(closed);
   }

   ///<returns>False when the page doesn't respond in time, which is a failure.</returns>
   async Task<bool> AwaitResponse(TaskCompletionSource<bool> response)
   {
      try
      {
         return await response.Task.WaitAsync(ResponseTimeout);
      }
      catch(TimeoutException)
      {
         Fail(new DiagramEditorFailure(DiagramEditorFailureKind.NotResponding));
         return false;
      }
   }

   ///<summary>Each call gets its own response, also one that is no longer awaited, so that a later call doesn't get that.</summary>
   void HandleDialogClosed(bool wasOpen)
   {
      if(_dialogClosings.TryDequeue(out var closed)) closed.TrySetResult(wasOpen); // There is none for a call that was made before the page was loaded again.
   }

   void StopAwaitingDialogClosings()
   {
      foreach(var closed in _dialogClosings) closed.TrySetResult(false);
   }

   void Open()
   {
      _isLoaded = true;
      _protocol.Open(_source, _looks);
      _protocol.SetError(_error);
      _protocol.SetHistory(_history.CanUndo, _history.CanRedo);
      StopAwaitingDialogClosings();
      _dialogClosings.Clear(); // The page that was to respond is gone, when this one is loaded in place of it.
   }

   ///<summary>Ignores an edit that was made in another source than there is by now: what was typed in that would be lost.<br/>
   /// The page gets the source again then. It may show another one for good otherwise, as when somebody types and deletes a character in the source while an edit is on its way.</summary>
   void HandleEdit(DiagramEdit edit)
   {
      if(edit.PreviousSource != _source)
      {
         if(_isLoaded) _protocol.SetSource(_source);
         return;
      }

      _source = edit.Source;
      Edited?.Invoke(edit);
   }

   void Fail(DiagramEditorFailure failure)
   {
      if(failure.Kind != DiagramEditorFailureKind.NotResponding) _isLoaded = false;
      if(failure.Kind == DiagramEditorFailureKind.Stopped) Children.Remove(_page.Control); // Avalonia's web view ends the application when it's hidden or gets another size after its engine has stopped.
      _failureView.Show(failure);
      SetHasFailed(true);
      _labelFinished?.TrySetResult(false);
      StopAwaitingDialogClosings();
   }

   void HideFailure()
   {
      if(HasFailed && !HasStopped) SetHasFailed(false); // A message may arrive after its sender has stopped.
   }

   ///<summary>The web view is drawn over all that Avalonia draws, so it's hidden while there is a failure to show.</summary>
   void SetHasFailed(bool value)
   {
      _failureView.IsVisible = value;
      _page.Control.IsVisible = !value;
   }
}
