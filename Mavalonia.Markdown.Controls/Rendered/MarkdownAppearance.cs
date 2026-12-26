using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Mavalonia.Markdown.Controls.Rendered.CodeColours;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>The fonts and brushes that rendered markdown is drawn with, how long its lines may be, and the colours of code, the images, and what to show below the blocks that stand for something else, such as a diagram, as far as they are known.</summary>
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
   double SpaceForCodeBlockButtons,
   Func<CodeBlock, ColouredCode?> ColoursOf,
   Func<InlineImage, IImage?> ImageOf,
   Func<RenderedBlock, IReadOnlyList<RenderedBlock>> ShownBelow)
{
   DiagramLooks LooksOfDiagrams => DiagramLooks.Of(this);

   ///<summary>What is behind a diagram, or behind why there is none.</summary>
   internal IBrush BackgroundOfDiagrams => new ImmutableSolidColorBrush(LooksOfDiagrams.Background);

   ///<summary>What comes of drawing the diagram that <paramref name="code"/> describes.</summary>
   internal DrawnDiagram DiagramOf(CodeBlock code) => DrawnDiagrams.OfTheApplication.Of(code.Text.Value, LooksOfDiagrams);

   ///<summary>The image of <paramref name="diagram"/>, which can be drawn whatever it's drawn with, since it was made a <see cref="DiagramBlock"/>.</summary>
   internal IImage PictureOf(DiagramBlock diagram) => DiagramOf(diagram) is { IsDrawn: true } drawn ? drawn.Image : throw new InvalidOperationException($"The code of a {nameof(DiagramBlock)} is not a diagram: {diagram.Text.Value}");

   ///<summary>How large <paramref name="diagram"/> is where there's room for it, for its text to be as large as that around it.</summary>
   internal Size SizeOf(DiagramBlock diagram) => PictureOf(diagram).Size * Scaled(1);

   ///<summary>A length that is <paramref name="length"/> where text has a font size of 14, and in proportion where it has another.</summary>
   internal double Scaled(double length) => length * FontSize / 14;

   ///<summary>A length of <paramref name="ems"/> times the font size of text.</summary>
   internal double Ems(double ems) => ems * FontSize;

   internal double FontSizeOfHeading(int level) => HeadingFontSizes is { Count: > 0 } sizes ? sizes[Math.Min(level, sizes.Count) - 1] : FontSize * InProportion(level);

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
