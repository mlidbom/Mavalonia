using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>Shows the diagram that a source describes while a person writes that. While it describes none, the one before stays, faded, with why there is none now over it.</summary>
#pragma warning disable CA1812 //review: It is instantiated, in DiagramWindow.axaml, which the analyzer doesn't see.
partial class DiagramPreview : UserControl
#pragma warning restore CA1812
{
   ///<summary>What an outdated diagram is seen through. The opacity of a control does nothing to it, as an image of an SVG is drawn by other than Avalonia.</summary>
   static readonly IBrush MaskOfWhatIsOutdated = new ImmutableSolidColorBrush(Colors.Black, MarkdownAppearance.OpacityOfWhatIsOutdated);

   public DiagramPreview() => InitializeComponent();

   ///<param name="source">The source.</param>
   ///<param name="appearance">What it's drawn with.</param>
   ///<param name="whenOthersAreDrawn">What to do once the diagram may be drawn, when it isn't yet: to show it anew.</param>
   internal void Show(string source, MarkdownAppearance appearance, Action whenOthersAreDrawn)
   {
      Box.Background = ErrorBox.Background = appearance.BackgroundOfDiagrams;
      Error.Foreground = appearance.BrushOfErrors;

      var drawn = string.IsNullOrWhiteSpace(source) ? DrawnDiagram.NotDrawnFor("There is no source.") : appearance.DiagramOf(source, whenOthersAreDrawn);
      if(drawn is { IsDrawn: true }) Show(drawn.Image, appearance);
      ShowTheError(drawn?.Error);
   }

   ///<summary>Where there's less room than it needs, it's made smaller.</summary>
   void Show(IImage diagram, MarkdownAppearance appearance)
   {
      Diagram.Source = diagram;
      Diagram.MaxWidth = appearance.SizeOfADiagram(diagram).Width;
   }

   ///<param name="error">Null when there is none, or it isn't known yet.</param>
   void ShowTheError(string? error)
   {
      Diagram.OpacityMask = error is null ? null : MaskOfWhatIsOutdated;
      Error.Text = error;
      ErrorBox.IsVisible = error is not null;
   }
}
