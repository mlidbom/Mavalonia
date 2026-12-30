using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Controls.Differences;

///<summary>Marks what of a version differs from the other one: the lines behind their text, and the words in lines that are similar.</summary>
sealed class ChangeHighlighter : Decorator
{
   readonly ComparedVersion _version;
   readonly VersionColors _colors;

   LineBoundaries? _boundaries;

   ///<summary>What is highlighted of the version besides the changed words, and over those, such as what a search has found.</summary>
   IReadOnlyList<TextHighlight> _otherHighlights = [];

   ///<summary>What the <see cref="_boundaries"/> are of. Null until the view has been laid out.</summary>
   DocumentLayout? _layout;

   ///<param name="version">The version.</param>
   ///<param name="colors">What its changes are drawn in.</param>
   ///<param name="markdown">Is to show it.</param>
   internal ChangeHighlighter(ComparedVersion version, VersionColors colors, VersionMarkdownView markdown)
   {
      (_version, _colors) = (version, colors);
      VerticalAlignment = VerticalAlignment.Top;
      Child = Markdown = markdown;
      markdown.Markdown = version.Version.Markdown;
      UpdateHighlights();
      ActualThemeVariantChanged += (_, _) =>
      {
         UpdateHighlights();
         InvalidateVisual();
      };
   }

   internal VersionMarkdownView Markdown { get; }

   ///<summary>Not while the view is hidden and has never been shown.</summary>
   internal bool IsLaidOut => _boundaries is not null;

   internal LineBoundaries Boundaries => _boundaries ?? throw new InvalidOperationException($"A {nameof(ChangeHighlighter)} has {nameof(LineBoundaries)} only once it has been laid out.");

   ///<summary>There are new <see cref="Boundaries"/>. Is raised while Avalonia lays out the view.</summary>
   internal event Action? LinesPlaced;

   void UpdateHighlights()
   {
      var background = _colors.ChangedWord.GetFor(ActualThemeVariant);
      Markdown.Highlights = [.._version.ChangedWords.Select(it => new TextHighlight(it, background)), .._otherHighlights];
   }

   ///<summary>Shows <paramref name="highlights"/> over those of the changed words, instead of the ones that it was given before.</summary>
   internal void ShowHighlights(IReadOnlyList<TextHighlight> highlights)
   {
      if(highlights.SequenceEqual(_otherHighlights)) return;

      _otherHighlights = highlights;
      UpdateHighlights();
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      var size = base.ArrangeOverride(finalSize);
      if(Markdown.Layout != _layout) PlaceLines();
      return size;
   }

   ///<remarks>It takes long in a long text, and Avalonia arranges the view each time that it's scrolled too.</remarks>
   void PlaceLines()
   {
      _layout = Markdown.Layout;
      _boundaries = new LineBoundaries(_version, Markdown);
      InvalidateVisual();
      LinesPlaced?.Invoke();
   }

   public override void Render(DrawingContext context)
   {
      base.Render(context);
      if(!IsLaidOut) return; // Avalonia also renders a view that it hasn't laid out because it is hidden.

      foreach(var header in _version.Headers) Fill(Boundaries.GetRange(header), DifferenceColors.Header);
      foreach(var change in _version.Changes) Fill(Boundaries.GetMarkedRange(change), change.IsEmpty ? _colors.MissingLines : _colors.ChangedLine);

      void Fill(VerticalRange range, ThemeBrush brush) => context.FillRectangle(brush.GetFor(ActualThemeVariant), new Rect(0, range.Top, Bounds.Width, range.Height));
   }
}
