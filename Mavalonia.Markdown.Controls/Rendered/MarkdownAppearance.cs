using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.TextFormatting;
using Mavalonia.Markdown.Controls.Rendered.CodeColours;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Diagrams;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>The fonts and brushes that rendered markdown is drawn with, how long its lines may be, whether its diagrams can be edited in a window of their own, and opened in one by a link in their captions, whether its diffs are shown as such, and the colours of code, the images, what the application draws in place of links, the room for the views of diffs, and what to show below the blocks that stand for something else, such as a diagram, as far as they are known.</summary>
record MarkdownAppearance(
   FontFamily FontFamily,
   FontFamily MonospaceFontFamily,
   double FontSize,
   IReadOnlyList<double>? HeadingFontSizes,
   int? MaxLineLength,
   IBrush Foreground,
   IBrush FaintForeground,
   IBrush LinkForeground,
   IBrush CodeBackground,
   IBrush LineBrush,
   IBrush SelectionBrush,
   bool IsDark,
   bool CanEditDiagrams,
   bool CanOpenDiagramsFromCaptions,
   bool RecognizesDiffs,
   CodeSheetLayout? CodeSheet,
   double SpaceForCodeBlockButtons,
   Func<CodeBlock, double> WidthOfTheButtonsOf,
   Func<CodeBlock, ColouredCode?> ColoursOf,
   Func<InlineImage, IImage?> ImageOf,
   Func<LinkToDraw, LinkDrawing?> DrawLink,
   Func<string, DiagramTheme, Action, DrawnDiagram?> Draw,
   Action WhenOtherDiagramsAreDrawn,
   Func<DiffBlock, double, Size> MeasureRoomForDiff,
   Func<RenderedBlock, IReadOnlyList<RenderedBlock>> ShownBelow)
{
   const double SizeOfMonospace = 0.93;

   ///<summary>Of a diagram that is still shown though its code has become another since.</summary>
   internal const double OpacityOfWhatIsOutdated = 0.4;

   static readonly IBrush DarkBackgroundOfButtons = new ImmutableSolidColorBrush(Color.FromRgb(50, 50, 50));
   static readonly IBrush LightBackgroundOfButtons = new ImmutableSolidColorBrush(Color.FromRgb(237, 237, 237));

   ///<summary>What is behind the buttons of code and the caption of a diagram, which may be over something else. Nothing is seen through it.</summary>
   internal IBrush BackgroundOfButtons => IsDark ? DarkBackgroundOfButtons : LightBackgroundOfButtons;

   internal DiagramTheme DiagramTheme => IsDark ? DiagramTheme.Dark : DiagramTheme.Light;

   ///<summary>What is behind a diagram, or behind why there is none.</summary>
   internal IBrush BackgroundOfDiagrams => new ImmutableSolidColorBrush(ColourBehindDiagrams);

   internal Color ColourBehindDiagrams => DiagramBackground.Of(CodeBackground, IsDark);

   //performance: Where the theme is dark, a diagram is drawn twice when a view is given its markdown before it's in a window: first in the light theme, which the view has then.
   ///<summary>What comes of drawing the diagram that <paramref name="code"/> describes. Null while it isn't drawn yet.</summary>
   internal DrawnDiagram? DiagramOf(CodeBlock code) => DiagramOf(code.Text.Value, WhenOtherDiagramsAreDrawn);

   ///<summary>What comes of drawing the diagram that <paramref name="description"/> describes. Null while it isn't drawn yet: <paramref name="whenOthersAreDrawn"/> is then done once it may be.</summary>
   internal DrawnDiagram? DiagramOf(string description, Action whenOthersAreDrawn) => Draw(description, DiagramTheme, whenOthersAreDrawn);

   ///<summary>The size that a diagram's <paramref name="image"/> has where there's room for it, for its text to be as large as that around it.</summary>
   internal Size SizeOfADiagram(IImage image) => image.Size * Scaled(1);

   ///<summary>A length that is <paramref name="length"/> where text has a font size of 14, and in proportion where it has another.</summary>
   internal double Scaled(double length) => length * FontSize / 14;

   ///<summary>A length of <paramref name="ems"/> times the font size of text.</summary>
   internal double Ems(double ems) => ems * FontSize;

   ///<summary>The font size of code in text of <paramref name="fontSize"/>: monospace fonts look larger than others.</summary>
   internal static double GetCodeFontSize(double fontSize) => fontSize * SizeOfMonospace;

   internal double CodeLineHeight
   {
      get
      {
         using var line = new TextLayout("0", new Typeface(MonospaceFontFamily), FontSize, foreground: null); // A line of code is as high as one of text in that font.
         return line.Height;
      }
   }

   ///<summary>The font size of the text of <paramref name="block"/>.</summary>
   internal double FontSizeOf(RenderedBlock block) => block is Heading heading ? FontSizeOfHeading(heading.Level) : FontSize;

   ///<summary>What the application draws in place of <paramref name="link"/>, one that it draws in the text of <paramref name="block"/>.</summary>
   internal LinkDrawing DrawingOf(DrawableLink link, RenderedBlock block) => DrawLink(LinkToDraw(link, block)) ?? throw new InvalidOperationException($"The application draws nothing in place of the link to {link.Address}, which is shown as drawn.");

   ///<summary>What the application is asked for, to draw <paramref name="link"/> in the text of <paramref name="block"/>.</summary>
   internal LinkToDraw LinkToDraw(DrawableLink link, RenderedBlock block) => new(link.Address, link.Text.Replace('\n', ' '), FontSizeOf(block));

   double FontSizeOfHeading(int level) => HeadingFontSizes is { Count: > 0 } sizes ? sizes[Math.Min(level, sizes.Count) - 1] : FontSize * InProportion(level);

   static double InProportion(int level) => level switch
   {
      1 => 1.5,
      2 => 1.3,
      3 => 1.15,
      _ => 1
   };

   ///<summary>The colours that GitHub has for them.</summary>
   internal IBrush BrushOf(Alert alert) => BrushOf(alert.Kind);

   ///<summary>What is wrong is told in the colour of the alert that warns most.</summary>
   internal IBrush BrushOfErrors => BrushOf(AlertKind.Caution);

   IBrush BrushOf(AlertKind kind) => new ImmutableSolidColorBrush(Color.Parse((kind, IsDark) switch
   {
      (AlertKind.Note, false) => "#0969DA",
      (AlertKind.Note, true) => "#4493F8",
      (AlertKind.Tip, false) => "#1A7F37",
      (AlertKind.Tip, true) => "#3FB950",
      (AlertKind.Important, false) => "#8250DF",
      (AlertKind.Important, true) => "#AB7DF8",
      (AlertKind.Warning, false) => "#9A6700",
      (AlertKind.Warning, true) => "#D29922",
      (_, false) => "#D1242F",
      (_, true) => "#F85149"
   }));
}
