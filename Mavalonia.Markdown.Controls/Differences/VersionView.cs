using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Differences;
using Mavalonia.Markdown.Differences.Versions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Differences;

///<summary>One of two versions, which a person can scroll.</summary>
sealed class VersionView : ScrollViewer
{
   readonly ChangeHighlighter _highlighter;

   ///<param name="version">The version.</param>
   ///<param name="colors">What its changes are drawn in.</param>
   ///<param name="markdown">Is to show it.</param>
   internal VersionView(ComparedVersion version, VersionColors colors, VersionMarkdownView markdown)
   {
      HorizontalScrollBarVisibility = markdown.WrapsLines ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
      Content = _highlighter = new ChangeHighlighter(version, colors, markdown);
   }

   protected override Type StyleKeyOverride => typeof(ScrollViewer);

   internal VersionMarkdownView Markdown => _highlighter.Markdown;

   ///<inheritdoc cref="VersionMarkdownView.WrapsLines"/>
   internal bool WrapsLines => Markdown.WrapsLines;

   ///<inheritdoc cref="ChangeHighlighter.ShowHighlights"/>
   internal void ShowHighlights(IReadOnlyList<TextHighlight> highlights) => _highlighter.ShowHighlights(highlights);

   ///<summary>Shows <paramref name="links"/>, instead of the ones that it was given before.</summary>
   internal void ShowLinks(IReadOnlyList<TextLink> links)
   {
      if(!links.SequenceEqual(Markdown.Links)) Markdown.Links = links;
   }

   ///<summary>Where the link at <paramref name="point"/> of the view leads. Null when none is seen there.</summary>
   internal LinkDestination? FindLinkDestination(Point point) => IsInView(point) ? Markdown.FindLinkDestination(point + Offset) : null;

   bool IsInView(Point point) => new Rect(Viewport).Contains(point);

   ///<returns>Where a person sees the text of <paramref name="range"/> in the view as it is scrolled now: a rectangle for each line of it that is in view.</returns>
   internal IEnumerable<Rect> FindVisibleBounds(PlainTextRange range) => Markdown.BoundsOf(range).Select(it => it.Translate(-Offset).Intersect(new Rect(Viewport))).Where(it => it is { Width: > 0, Height: > 0 });

   ///<inheritdoc cref="ChangeHighlighter.IsLaidOut"/>
   internal bool IsLaidOut => _highlighter.IsLaidOut;

   ///<summary>Where the lines are in the version, however far it is scrolled. Only once the view <see cref="IsLaidOut"/>.</summary>
   internal LineBoundaries Boundaries => _highlighter.Boundaries;

   ///<inheritdoc cref="ChangeHighlighter.LinesPlaced"/>
   internal event Action? LinesPlaced
   {
      add => _highlighter.LinesPlaced += value;
      remove => _highlighter.LinesPlaced -= value;
   }

   ///<summary>How wide it has to be for no line of all the version to wrap, or to need scrolling sideways.</summary>
   internal double WidthOfAllLines => WrapsLines ? Markdown.UnwrappedWidth : Markdown.DesiredSize.Width;

   ///<summary>How wide it has to be for the lines that count: those that a person sees now, or all of them where they wrap, and before it's known which are seen.</summary>
   internal double NeededWidth => WrapsLines || !IsLaidOut ? WidthOfAllLines : Boundaries.GetRightEdge(RangeInView) + Markdown.Padding.Right;

   ///<summary>What a person sees of the version as it is scrolled now.</summary>
   VerticalRange RangeInView => new(VerticalOffset, VerticalOffset + Viewport.Height);

   ///<summary>To be done when the view gets another <paramref name="width"/>, or a person sees other lines, where those don't wrap.</summary>
   internal void UpdateHasRoomForLines(double width) => HasRoomForLines = NeededWidth - Markdown.Padding.Right <= width;

   ///<summary>Whether it's wide enough for the lines that a person sees now, as <see cref="UpdateHasRoomForLines"/> found last. It isn't scrolled sideways then, which would only hide some of them.</summary>
   internal bool HasRoomForLines
   {
      get;
      private set
      {
         if(field == value) return;

         field = value;
         HorizontalScrollBarVisibility = value ? ScrollBarVisibility.Hidden : ScrollBarVisibility.Auto;
         StayAtStartOfLines();
      }
   }

   void StayAtStartOfLines()
   {
      if(HasRoomForLines && Offset.X != 0) Offset = Offset.WithX(0);
   }

   ///<summary>The version has moved in the view.</summary>
   internal event Action? Scrolled;

   internal double VerticalOffset => Offset.Y;

   ///<summary>The greatest <see cref="VerticalOffset"/>, at which a person sees the end of the version.</summary>
   internal double ScrollableHeight => ScrollBarMaximum.Y;

   ///<summary>Scrolls to <paramref name="verticalOffset"/>, or to the start or the end when that is beyond it.</summary>
   internal void ScrollTo(double verticalOffset) => Offset = Offset.WithY(Math.Clamp(verticalOffset, 0, ScrollableHeight));

   ///<summary>Scrolls sideways to <paramref name="horizontalOffset"/>, or to the end of the longest line when that is before it.</summary>
   internal void ScrollSidewaysTo(double horizontalOffset) => Offset = Offset.WithX(Math.Clamp(horizontalOffset, 0, ScrollBarMaximum.X));

   ///<summary>Scrolls so that the first line of <paramref name="range"/> is in the middle of the view, unless a person sees it already.</summary>
   internal void ScrollTo(PlainTextRange range)
   {
      if(Markdown.BoundsOf(range) is not [var line, ..]) return;
      if(line.Top < Offset.Y || line.Bottom > Offset.Y + Viewport.Height) ScrollTo(line.Center.Y - Viewport.Height / 2);
      if(line.Left < Offset.X || line.Right > Offset.X + Viewport.Width) ScrollSidewaysTo(Math.Min(line.Left, line.Center.X - Viewport.Width / 2));
   }

   ///<returns>Where the <paramref name="lines"/>, or the mark in their place, are in the view as it is scrolled now. That can be outside what a person sees.</returns>
   internal VerticalRange GetVisibleRange(LineSpan lines) => Boundaries.GetMarkedRange(lines).MoveBy(-VerticalOffset);

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(change.Property != OffsetProperty) return;

      StayAtStartOfLines();
      Scrolled?.Invoke();
   }
}
