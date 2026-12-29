using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>Says in place of the diagram why a person can't edit it there, and what they can do about that.</summary>
partial class DiagramEditorFailureView : UserControl
{
   public DiagramEditorFailureView() => InitializeComponent();

   internal MarkdownAppearance Appearance
   {
      set
      {
         Box.Background = value.BackgroundOfDiagrams;
         FailureTitle.Foreground = Explanation.Foreground = value.BrushOfErrors;
      }
   }

   internal void Show(DiagramEditorFailure failure)
   {
      FailureTitle.Text = GetTitle(failure.Kind);
      Explanation.Text = GetExplanation(failure);
      Download.IsVisible = failure.Kind == DiagramEditorFailureKind.EngineNotInstalled;
      Details.Text = failure.Details;
      DetailsBox.IsVisible = failure is { Details: not null, Kind: not DiagramEditorFailureKind.EngineNotInstalled }; // The explanation of that says all that the details do.
   }

   static string GetTitle(DiagramEditorFailureKind kind) => kind switch
   {
      DiagramEditorFailureKind.EngineNotInstalled or DiagramEditorFailureKind.NotShown => "The diagram editor can’t be shown",
      DiagramEditorFailureKind.Stopped => "The diagram editor has stopped",
      DiagramEditorFailureKind.NotResponding => "The diagram editor doesn’t respond",
      _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, message: null)
   };

   static string GetExplanation(DiagramEditorFailure failure) => failure.Kind switch
   {
      DiagramEditorFailureKind.EngineNotInstalled => "Microsoft Edge WebView2 Runtime isn’t installed on this computer, and the diagram editor needs it.",
      DiagramEditorFailureKind.NotShown when failure.Details is null => $"It hasn’t appeared within {DiagramEditor.DefaultResponseTimeout.TotalSeconds:0} seconds.",
      DiagramEditorFailureKind.NotShown => "Something went wrong as it was opened.",
      DiagramEditorFailureKind.Stopped => "What you have changed in the diagram is in the source to the left. To edit the diagram here again, click OK, and open this window again.",
      DiagramEditorFailureKind.NotResponding => "What you typed last in the diagram may be missing in the source to the left.",
      _ => throw new ArgumentOutOfRangeException(nameof(failure), failure, message: null)
   };
}
