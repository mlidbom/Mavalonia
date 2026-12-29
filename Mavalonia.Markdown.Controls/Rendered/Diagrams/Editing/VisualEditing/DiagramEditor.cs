using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>Shows the diagram that a source describes, for a person to edit by clicking, dragging and typing in the diagram itself. When that doesn't work, it says why instead.</summary>
///<remarks>Our fork of Visimer does that, in a web page: <see cref="IDiagramEditorPage"/>. The source and its history are the application's, which the person's edits are told to.</remarks>
sealed class DiagramEditor : Panel
{
   ///<summary>Many times longer than it takes for the page to be loaded, or to respond.</summary>
   internal static readonly TimeSpan DefaultResponseTimeout = TimeSpan.FromSeconds(5);

   readonly IDiagramEditorPage _page;
   readonly DiagramEditorProtocol _protocol;
   readonly DiagramEditorFailureView _failureView = new() { IsVisible = false };

   ///<summary>What the page shows, or is to show once it's loaded.</summary>
   string _source = "";

   DiagramEditorLooks _looks;
   (bool CanUndo, bool CanRedo) _history;
   bool _isLoaded;

   ///<summary>Fails when the page isn't loaded in time. Null while the control is in no window.</summary>
   IDisposable? _loadingTimer;

   ///<summary>Ends when the page has told what became of the label being typed. Null while nobody waits for that.</summary>
   TaskCompletionSource<bool>? _labelFinished;

   internal DiagramEditor(IDiagramEditorPage page)
   {
      _page = page;
      _page.MessageReceived += _ => HideFailure(); // It works, however late. The protocol gets the message after this.
      _page.Failed += Fail;
      _protocol = new DiagramEditorProtocol(page);
      _protocol.Loaded += Open;
      _protocol.Edited += Accept;
      _protocol.LabelFinished += isWritten => _labelFinished?.TrySetResult(isWritten);
      Children.Add(page.Control);
      Children.Add(_failureView);
   }

   ///<summary>Null where <paramref name="window"/> can't show the page.</summary>
   internal static DiagramEditor? CreateFor(TopLevel window) => DiagramEditorWebView.IsSupportedIn(window) ? new DiagramEditor(new DiagramEditorWebView()) : null;

   ///<summary>How long the page may take to be loaded, or to respond, before the person is told.</summary>
   internal TimeSpan ResponseTimeout { get; init; } = DefaultResponseTimeout;

   ///<summary>Raised with each edit that the person has made in the source that is shown.</summary>
   internal event Action<DiagramEdit>? Edited;

   internal event Action? UndoRequested { add => _protocol.UndoRequested += value; remove => _protocol.UndoRequested -= value; }
   internal event Action? RedoRequested { add => _protocol.RedoRequested += value; remove => _protocol.RedoRequested -= value; }
   internal event Action? AcceptRequested { add => _protocol.AcceptRequested += value; remove => _protocol.AcceptRequested -= value; }
   internal event Action? CancelRequested { add => _protocol.CancelRequested += value; remove => _protocol.CancelRequested -= value; }

   bool HasFailed => _failureView.IsVisible;

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      _loadingTimer = DispatcherTimer.RunOnce(FailUnlessLoaded, ResponseTimeout);
      _page.Load();
   }

   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _loadingTimer?.Dispose();
      _loadingTimer = null;
   }

   internal void Show(string source, MarkdownAppearance appearance)
   {
      _failureView.Appearance = appearance;
      ShowLooks(DiagramEditorLooks.From(appearance));
      if(source == _source) return;

      _source = source;
      if(_isLoaded) _protocol.SetSource(source);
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

   ///<summary>Has what the person is typing in the diagram, if they are, become a part of the source, and tells that as another edit.</summary>
   ///<returns>False when it can't be a part of it, or that isn't known. The diagram then says why, and the person can go on. Also false when this is called again before that is known: the first caller goes on then.</returns>
   internal async Task<bool> TryFinishLabel()
   {
      if(!_isLoaded || HasFailed) return true;

      if(_labelFinished is not null) return false;

      _labelFinished = new TaskCompletionSource<bool>();
      try
      {
         _protocol.FinishLabel();
         return await _labelFinished.Task.WaitAsync(ResponseTimeout);
      }
      catch(TimeoutException)
      {
         Fail(new DiagramEditorFailure(DiagramEditorFailureKind.NotResponding));
         return false;
      }
      finally
      {
         _labelFinished = null;
      }
   }

   void Open()
   {
      _isLoaded = true;
      _protocol.Open(_source, _looks);
      _protocol.SetHistory(_history.CanUndo, _history.CanRedo);
   }

   ///<summary>Not one that was made in another source than there is by now, which is on its way to the page: what was typed in that would be lost.</summary>
   void Accept(DiagramEdit edit)
   {
      if(edit.PreviousSource != _source) return;

      _source = edit.Source;
      Edited?.Invoke(edit);
   }

   void FailUnlessLoaded()
   {
      if(!_isLoaded && !HasFailed) Fail(new DiagramEditorFailure(DiagramEditorFailureKind.NotShown));
   }

   void Fail(DiagramEditorFailure failure)
   {
      if(failure.Kind != DiagramEditorFailureKind.NotResponding) _isLoaded = false;
      if(failure.Kind == DiagramEditorFailureKind.Stopped) Children.Remove(_page.Control); // Avalonia's web view ends the application when it's hidden or gets another size after its engine has stopped.
      _failureView.Show(failure);
      SetHasFailed(true);
      _labelFinished?.TrySetResult(false);
   }

   void HideFailure()
   {
      if(HasFailed) SetHasFailed(false);
   }

   ///<summary>The web view is drawn over all that Avalonia draws, so it's hidden while there is a failure to show.</summary>
   void SetHasFailed(bool value)
   {
      _failureView.IsVisible = value;
      _page.Control.IsVisible = !value;
   }
}
