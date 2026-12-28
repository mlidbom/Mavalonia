using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>A window in which a person edits the source of a diagram, with the diagram to the right of it, which follows what they type.<br/>
/// Where a web page can be shown, they can edit the diagram there too, and the source follows that.</summary>
///<remarks>It knows nothing of the document that the diagram is in: whoever shows it puts what the person accepts there.</remarks>
partial class DiagramWindow : Window
{
   ///<summary>Whether the window may close without asking: the person has accepted the source, or discarded it.</summary>
   bool _isDone;

   ///<summary>Null where no web page can be shown. The diagram can only be looked at then.</summary>
   DiagramCanvas? _canvas;

   public DiagramWindow()
   {
      InitializeComponent();
      Source.Options.ConvertTabsToSpaces = true;
      Source.Options.EnableHyperlinks = false;
      Source.Options.EnableEmailHyperlinks = false;
      Source.TextArea.TextView.Margin = new Thickness(8, 0, 0, 0); // After the numbers of the lines.
      Source.TextChanged += (_, _) => FollowTheSource();
      Message.KeepsEditing += KeepEditing;
      ActualThemeVariantChanged += (_, _) => ShowTheDiagram();
      AddHandler(KeyDownEvent, Press, RoutingStrategies.Tunnel); // Before the source, in which the Enter key starts a line, and which handles the Escape key though it does nothing with it.
   }

   ///<summary>What is edited, before anything is changed.</summary>
   internal required string OriginalSource
   {
      get;
      init
      {
         field = value;
         Source.Document = new TextDocument(value);
      }
   }

   ///<summary>The looks that the diagram has where it's shown in the document, as they are now.</summary>
   internal required Func<MarkdownAppearance> GetAppearance { private get; init; }

   ///<summary>Puts a source in place of that of the diagram in the document. The second argument says whether to do so even if somebody else has changed that meanwhile.</summary>
   internal required Func<string, bool, DiagramReplacementOutcome> Replace { private get; init; }

   string EditedSource => Source.Text.ReplaceLineEndings("\n");

   bool IsChanged => EditedSource != OriginalSource;

   ///<summary>Makes it smaller where the screen that <paramref name="other"/> is on has no room for all of it: some is left for its title bar.</summary>
   internal void FitOnTheScreenOf(TopLevel other)
   {
      const double most = 0.9;
      if(other.Screens?.ScreenFromTopLevel(other) is not {} screen) return;

      var room = screen.WorkingArea.Size.ToSize(other.RenderScaling) * most;
      Width = Math.Min(Width, room.Width);
      Height = Math.Min(Height, room.Height);
   }

   internal void ComeToTheFront()
   {
      if(WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
      Activate();
   }

   protected override void OnOpened(EventArgs e)
   {
      base.OnOpened(e);
      if(DiagramCanvas.IsSupportedIn(this)) UseACanvas();
      ShowTheDiagram();
      Source.TextArea.Focus();
   }

   void UseACanvas()
   {
      _canvas = new DiagramCanvas();
      _canvas.SourceEdited += FollowTheCanvas;
      _canvas.UndoRequested += () => Source.Undo();
      _canvas.RedoRequested += () => Source.Redo();
      _canvas.AcceptRequested += Accept;
      _canvas.CancelRequested += GoBackOneStep;
      Source.Document.UndoStack.PropertyChanged += (_, _) => _canvas.ShowHistory(Source.CanUndo, Source.CanRedo);
      _canvas.ShowHistory(Source.CanUndo, Source.CanRedo);
      PlaceOfTheDiagram.Child = _canvas;
   }

   ///<summary>Changes only the part of the source that differs. All the changes of one edit are one step to undo.</summary>
   void FollowTheCanvas(string source, int edit)
   {
      var old = Source.Text;
      var start = old.Zip(source).TakeWhile(it => it.First == it.Second).Count();
      var most = Math.Min(old.Length, source.Length) - start;
      var end = old.Reverse().Zip(source.Reverse()).Take(most).TakeWhile(it => it.First == it.Second).Count();

      var history = Source.Document.UndoStack;
      if(edit.Equals(history.LastGroupDescriptor)) history.StartContinuedUndoGroup(edit);
      else history.StartUndoGroup(edit);
      Source.Document.Replace(start, old.Length - start - end, source[start..^end]);
      history.EndUndoGroup();
   }

   void FollowTheSource()
   {
      Message.Hide();
      ShowTheDiagram();
   }

   void ShowTheDiagram()
   {
      if(!IsVisible) return; // It isn't in the theme yet, or any more.

      var appearance = GetAppearance();
      Source.FontFamily = appearance.MonospaceFontFamily;
      Source.FontSize = appearance.FontSize;
      if(_canvas is null) Preview.Show(EditedSource, appearance, whenOthersAreDrawn: ShowTheDiagram);
      else _canvas.Show(EditedSource, appearance);
   }

   void Press(object? sender, KeyEventArgs e)
   {
      if(ActionOf(e) is not {} action) return;

      e.Handled = true;
      action();
   }

   ///<summary>The Escape key goes back one step: from the search in the source, which does that itself while the person is there, or from a message, and otherwise out of the window.</summary>
   Action? ActionOf(KeyEventArgs e) => (e.Key, e.KeyModifiers) switch
   {
      (Key.Enter, var modifiers) when modifiers == PlatformKeys.ControlOrCommand => Accept,
      (Key.Escape, KeyModifiers.None) when Source is { SearchPanel.IsOpened: true, IsKeyboardFocusWithin: true } => null,
      (Key.Escape, KeyModifiers.None) => GoBackOneStep,
      _ => null
   };

   void GoBackOneStep()
   {
      if(Message.IsVisible) KeepEditing();
      else Close();
   }

   void ClickOk(object? sender, RoutedEventArgs e) => Accept();
   void ClickCancel(object? sender, RoutedEventArgs e) => Close();

   void Accept() => AcceptWithTheLabelBeingTyped().SurfaceExceptions();

   async Task AcceptWithTheLabelBeingTyped()
   {
      if(_canvas is null || await _canvas.TryFinishLabel()) Accept(evenIfChangedMeanwhile: false);
   }

   void Accept(bool evenIfChangedMeanwhile)
   {
      switch(IsChanged ? Replace(EditedSource, evenIfChangedMeanwhile) : DiagramReplacementOutcome.Replaced)
      {
         case DiagramReplacementOutcome.Replaced: CloseWithoutAsking(); break;
         case DiagramReplacementOutcome.ChangedMeanwhile: Message.Ask("The source has been changed in the text since you opened this window. Replace that with yours?", yes: "Replace", () => Accept(evenIfChangedMeanwhile: true)); break;
         case DiagramReplacementOutcome.Gone: Message.Say("The diagram is no longer in the text, so your changes can’t be put there. Copy the source if you want to keep it."); break;
      }
   }

   ///<summary>However a person closes it, they're asked before what they have changed is lost. Not when the window that it belongs to is closed, or the application ends.</summary>
   protected override void OnClosing(WindowClosingEventArgs e)
   {
      base.OnClosing(e);
      if(_isDone || !IsChanged || e.CloseReason is not (WindowCloseReason.WindowClosing or WindowCloseReason.Undefined)) return;

      e.Cancel = true;
      Message.Ask("Discard your changes?", yes: "Discard", CloseWithoutAsking);
   }

   void CloseWithoutAsking()
   {
      _isDone = true;
      Close();
   }

   void KeepEditing()
   {
      Message.Hide();
      Source.TextArea.Focus();
   }
}
