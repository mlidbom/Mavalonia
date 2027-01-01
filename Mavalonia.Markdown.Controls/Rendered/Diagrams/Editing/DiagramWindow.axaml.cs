using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;
using Mavalonia.Markdown.Diagrams;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>A window in which a person edits the source of a diagram, with the diagram to the right of it, which follows what they type.<br/>
/// With a <see cref="DiagramEditor"/>, they can edit the diagram there too, and the source follows that.</summary>
///<remarks>It knows nothing of the document that the diagram is in: whoever shows it puts what the person accepts there.</remarks>
partial class DiagramWindow : Window
{
   ///<summary>Whether the window may close without asking: the person has accepted the source, or discarded it.</summary>
   bool _isDone;

   ///<summary>Null when there is none, and the diagram can only be looked at.</summary>
   DiagramEditor? _diagramEditor;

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

   ///<summary>Whether the document gets the diagram only once the person accepts it, also when they haven't changed it.</summary>
   internal required bool IsNew
   {
      private get;
      init
      {
         field = value;
         if(value) Title = "New diagram";
      }
   }

   ///<summary>Has the diagram in the document be the one that a source describes. The second argument says whether to do so even if somebody else has changed it meanwhile.</summary>
   internal required Func<string, bool, DiagramWriteOutcome> Write { private get; init; }

   ///<summary>Gives the window its <see cref="DiagramEditor"/>, or null for none.</summary>
   internal required Func<TopLevel, DiagramEditor?> CreateDiagramEditor { private get; init; }

   ///<summary>Raised when the source is changed, with what it is now, and with null when it's the original one again, or the person has accepted or discarded it.</summary>
   internal event Action<string?>? DraftChanged;

   ///<summary>Has <paramref name="draft"/> in place of the source, as if the person had just written that.</summary>
   internal void GoOnWith(string draft) => Source.Document.Text = draft;

   string EditedSource => Source.Text.ReplaceLineEndings("\n");

   bool IsChanged => EditedSource != OriginalSource;

   internal void ComeToTheFront()
   {
      if(WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
      Activate();
   }

   protected override void OnOpened(EventArgs e)
   {
      base.OnOpened(e);
      if(_diagramEditor is null && CreateDiagramEditor(this) is {} diagramEditor) UseDiagramEditor(diagramEditor); // It has one already when the application has hidden it, and shows it again.
      else ShowTheDiagram();
      Source.TextArea.Focus();
   }

   void UseDiagramEditor(DiagramEditor diagramEditor)
   {
      _diagramEditor = diagramEditor;
      diagramEditor.Edited += edit => Source.Document.Apply(edit);
      diagramEditor.UndoRequested += () => Source.Undo();
      diagramEditor.RedoRequested += () => Source.Redo();
      diagramEditor.AcceptRequested += Accept;
      diagramEditor.CancelRequested += GoBackOneStep;
      Source.Document.UndoStack.PropertyChanged += (_, _) => diagramEditor.ShowHistory(Source.CanUndo, Source.CanRedo);
      ShowTheDiagram(); // Before it's in the window, where it's loaded and shows what it has been given.
      DiagramHost.Child = diagramEditor;
   }

   void FollowTheSource()
   {
      DraftChanged?.Invoke(IsChanged ? EditedSource : null);
      Message.Hide();
      ShowTheDiagram();
   }

   void ShowTheDiagram()
   {
      if(!IsVisible) return; // It isn't in the theme yet, or any more.

      var appearance = GetAppearance();
      Source.FontFamily = appearance.MonospaceFontFamily;
      Source.FontSize = appearance.FontSize;
      var drawn = Draw(EditedSource, appearance);
      if(_diagramEditor is null) Preview.Show(drawn, appearance);
      else
      {
         _diagramEditor.Show(EditedSource, appearance);
         if(drawn is not null) _diagramEditor.ShowError(drawn.Error);
      }
   }

   ///<summary>As in the document. The <see cref="DiagramEditor"/> draws the source by itself, but one that is drawn there may be too large for the document. Null while it isn't drawn yet: it's then shown once it is.</summary>
   DrawnDiagram? Draw(string source, MarkdownAppearance appearance) =>
      string.IsNullOrWhiteSpace(source) ? DrawnDiagram.NotDrawnFor(new DiagramError(source, Offset: null, "There is no source.")) : appearance.DiagramOf(source, whenOthersAreDrawn: ShowTheDiagram);

   void Press(object? sender, KeyEventArgs e)
   {
      if(ActionOf(e) is not {} action) return;

      e.Handled = true;
      action();
   }

   ///<summary>The Escape key goes back one step: from the search in the source, which does that itself while the person is there, from a message, or from a dialog in the diagram, and otherwise out of the window.</summary>
   ///<remarks>A key that is pressed in the diagram doesn't come here: the page has the keyboard focus of Windows then, and deals with the key itself.</remarks>
   Action? ActionOf(KeyEventArgs e) => (e.Key, e.KeyModifiers) switch
   {
      (Key.Enter, var modifiers) when modifiers == PlatformKeys.ControlOrCommand => Accept,
      (Key.Escape, KeyModifiers.None) when Source is { SearchPanel.IsOpened: true, IsKeyboardFocusWithin: true } => null,
      (Key.Escape, KeyModifiers.None) when Message.IsVisible => KeepEditing,
      (Key.Escape, KeyModifiers.None) => () => CloseDialogOrWindow().SurfaceExceptions(),
      _ => null
   };

   ///<summary>For the Escape key in the diagram when nothing is open there.</summary>
   void GoBackOneStep()
   {
      if(Message.IsVisible) KeepEditing();
      else Close();
   }

   ///<summary>Closes the dialog that is open in the diagram. When there is none, or the diagram doesn't respond, closes the window.</summary>
   async Task CloseDialogOrWindow()
   {
      var isDialogClosed = _diagramEditor is not null && await _diagramEditor.TryCloseDialog();
      if(!isDialogClosed && IsVisible) Close(); // They may have closed the window meanwhile.
   }

   void ClickOk(object? sender, RoutedEventArgs e) => Accept();
   void ClickCancel(object? sender, RoutedEventArgs e) => Close();

   void Accept() => FinishLabelAndAccept().SurfaceExceptions();

   ///<summary>The person may still be typing a label in the diagram, which is to be a part of the source first.</summary>
   async Task FinishLabelAndAccept()
   {
      var isLabelFinished = _diagramEditor is null || await _diagramEditor.TryFinishLabel();
      if(isLabelFinished && IsVisible) Accept(evenIfChangedMeanwhile: false); // They may have closed the window meanwhile.
   }

   void Accept(bool evenIfChangedMeanwhile)
   {
      switch(IsNew || IsChanged ? Write(EditedSource, evenIfChangedMeanwhile) : DiagramWriteOutcome.Written)
      {
         case DiagramWriteOutcome.Written: CloseWithoutAsking(); break;
         case DiagramWriteOutcome.ChangedMeanwhile: Message.Ask("The source has been changed in the text since you opened this window. Replace that with yours?", yes: "Replace", () => Accept(evenIfChangedMeanwhile: true)); break;
         case DiagramWriteOutcome.Gone when IsNew: Message.Say("The text that the diagram is for is gone, so it can’t be put there. Copy the source if you want to keep it."); break;
         case DiagramWriteOutcome.Gone: Message.Say("The diagram is no longer in the text, so your changes can’t be put there. Copy the source if you want to keep it."); break;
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
      DraftChanged?.Invoke(null);
      Close();
   }

   void KeepEditing()
   {
      Message.Hide();
      Source.TextArea.Focus();
   }
}
