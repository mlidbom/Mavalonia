using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>Shows the diagram that a source describes while a person writes that. While it describes none, the one before stays, faded, with why there is none now over it.</summary>
#pragma warning disable CA1812 //review: It is instantiated, in DiagramWindow.axaml, which the analyzer doesn't see.
partial class DiagramPreview : UserControl
#pragma warning restore CA1812
{
   ///<summary>What an outdated diagram is seen through. The opacity of a control does nothing to it, as an image of an SVG is drawn by other than Avalonia.</summary>
   static readonly IBrush MaskOfWhatIsOutdated = new ImmutableSolidColorBrush(Colors.Black, MarkdownAppearance.OpacityOfWhatIsOutdated);

   public DiagramPreview() => InitializeComponent();

   ///<param name="drawn">What comes of drawing the source. Null while it isn't drawn yet.</param>
   ///<param name="appearance">What it's drawn with.</param>
   internal void Show(DrawnDiagram? drawn, MarkdownAppearance appearance)
   {
      Box.Background = ErrorBox.Background = appearance.BackgroundOfDiagrams;
      Error.Foreground = appearance.BrushOfErrors;

      if(drawn is { IsDrawn: true }) Show(drawn.Image, appearance);
      ShowTheError(drawn?.Error, appearance.MonospaceFontFamily);
   }

   ///<summary>Where there's less room than it needs, it's made smaller.</summary>
   void Show(IImage diagram, MarkdownAppearance appearance)
   {
      Diagram.Source = diagram;
      Diagram.MaxWidth = appearance.SizeOfADiagram(diagram).Width;
   }

   ///<param name="error">Null when there is none, or it isn't known yet.</param>
   ///<param name="fontOfCode">The font of the code in it.</param>
   void ShowTheError(DiagramError? error, FontFamily fontOfCode)
   {
      Diagram.OpacityMask = error is null ? null : MaskOfWhatIsOutdated;
      Error.Inlines = error is null ? null : [..error.Parts.Select(it => it.IsCode ? new Run(it.Text) { FontFamily = fontOfCode } : new Run(it.Text))];
      ErrorBox.IsVisible = error is not null;
   }
}
