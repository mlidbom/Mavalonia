using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>A window in which a person edits the source of a diagram, with the diagram to the right of it, which follows what they type.</summary>
///<remarks>It knows nothing of the document that the diagram is in: whoever shows it puts what the person accepts there.</remarks>
partial class DiagramWindow : Window
{
   ///<summary>What an outdated diagram is seen through. The opacity of the control does nothing to it, as an image of an SVG is drawn by other than Avalonia.</summary>
   static readonly IBrush MaskOfWhatIsOutdated = new ImmutableSolidColorBrush(Colors.Black, MarkdownAppearance.OpacityOfWhatIsOutdated);

   ///<summary>Whether the window may close without asking: the person has accepted the source, or discarded it.</summary>
   bool _isDone;

   ///<summary>What the person says yes to in the message that is shown. Null when it's no question, and when none is shown.</summary>
   Action? _whenTheySayYes;

   public DiagramWindow()
   {
      InitializeComponent();
      Source.TextArea.TextView.Margin = new Thickness(8, 0, 0, 0); // After the numbers of the lines.
      Source.Options.ConvertTabsToSpaces = true;
      Source.Options.EnableHyperlinks = false;
      Source.Options.EnableEmailHyperlinks = false;
      Source.TextChanged += (_, _) => FollowTheSource();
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

   protected override void OnOpened(EventArgs e)
   {
      base.OnOpened(e);
      ShowTheDiagram();
      Source.TextArea.Focus();
   }

   void FollowTheSource()
   {
      HideTheMessage();
      ShowTheDiagram();
   }

   ///<summary>Shows the diagram that the source describes. While it describes none, the one before stays, faded, with why there is none now over it.</summary>
   void ShowTheDiagram()
   {
      if(!IsVisible) return; // It isn't in the theme yet, or any more.

      var appearance = GetAppearance();
      Source.FontFamily = appearance.MonospaceFontFamily;
      Source.FontSize = appearance.FontSize;
      Preview.Background = ErrorBox.Background = appearance.BackgroundOfDiagrams;
      Error.Foreground = appearance.BrushOfErrors;

      var drawn = string.IsNullOrWhiteSpace(EditedSource) ? DrawnDiagram.NotDrawnFor("There is no source.") : appearance.DiagramOf(EditedSource, whenOthersAreDrawn: ShowTheDiagram);
      if(drawn is { IsDrawn: true })
      {
         Diagram.Source = drawn.Image;
         Diagram.MaxWidth = appearance.SizeOfADiagram(drawn.Image).Width; // Where there's less room than that, it's made smaller.
      }

      Diagram.OpacityMask = drawn?.Error is null ? null : MaskOfWhatIsOutdated;
      Error.Text = drawn?.Error;
      ErrorBox.IsVisible = drawn?.Error is not null;
   }

   void Press(object? sender, KeyEventArgs e)
   {
      if(ActionOf(e) is not {} action) return;

      e.Handled = true;
      action();
   }

   ///<summary>The Escape key goes back one step: from the search in the source, which does that itself, or from a message, and otherwise out of the window.</summary>
   Action? ActionOf(KeyEventArgs e) => (e.Key, e.KeyModifiers) switch
   {
      (Key.Enter, var modifiers) when modifiers == PlatformKeys.ControlOrCommand => () => Accept(evenIfChangedMeanwhile: false),
      (Key.Escape, KeyModifiers.None) when Source.SearchPanel is { IsOpened: true } => null,
      (Key.Escape, KeyModifiers.None) => Message.IsVisible ? GoOnEditing : Close,
      _ => null
   };

   void ClickOK(object? sender, RoutedEventArgs e) => Accept(evenIfChangedMeanwhile: false);
   void ClickCancel(object? sender, RoutedEventArgs e) => Close();
   void ClickYes(object? sender, RoutedEventArgs e) => _whenTheySayYes!();
   void ClickNo(object? sender, RoutedEventArgs e) => GoOnEditing();

   void Accept(bool evenIfChangedMeanwhile)
   {
      switch(IsChanged ? Replace(EditedSource, evenIfChangedMeanwhile) : DiagramReplacementOutcome.Replaced)
      {
         case DiagramReplacementOutcome.Replaced: CloseWithoutAsking(); break;
         case DiagramReplacementOutcome.ChangedMeanwhile: Ask("The source has been changed in the text since you opened this window. Replace that with yours?", yes: "Replace", () => Accept(evenIfChangedMeanwhile: true)); break;
         case DiagramReplacementOutcome.Gone: Say("The diagram is no longer in the text, so your changes can’t be put there. Copy the source if you want to keep it."); break;
      }
   }

   ///<summary>However a person closes it, they're asked before what they have changed is lost. Not when the window that it belongs to is closed, or the application ends.</summary>
   protected override void OnClosing(WindowClosingEventArgs e)
   {
      base.OnClosing(e);
      if(_isDone || !IsChanged || e.CloseReason is not (WindowCloseReason.WindowClosing or WindowCloseReason.Undefined)) return;

      e.Cancel = true;
      Ask("Discard your changes?", yes: "Discard", CloseWithoutAsking);
   }

   void CloseWithoutAsking()
   {
      _isDone = true;
      Close();
   }

   void Ask(string question, string yes, Action whenTheySayYes)
   {
      Say(question);
      _whenTheySayYes = whenTheySayYes;
      Yes.Content = yes;
      Yes.IsVisible = true;
      Yes.Focus();
   }

   ///<summary>Until something is typed, or the person says that they go on editing.</summary>
   void Say(string message)
   {
      _whenTheySayYes = null;
      Yes.IsVisible = false;
      WhatIsSaid.Text = message;
      Message.IsVisible = true;
   }

   void HideTheMessage()
   {
      Message.IsVisible = false;
      _whenTheySayYes = null;
   }

   void GoOnEditing()
   {
      HideTheMessage();
      Source.TextArea.Focus();
   }
}
