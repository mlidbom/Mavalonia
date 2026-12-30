using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Diffs.Versions;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>Shows a diff in a <see cref="RenderedMarkdownView"/>, in place of its code: what the code was before the change and what it is after that, side by side.</summary>
sealed class DiffView : Panel, IDisposable
{
   ///<summary>The bindings to what the <see cref="_markdown"/> has, which would keep the view alive as long as that is.</summary>
   readonly List<IDisposable> _bindings = [];

   readonly RenderedMarkdownView _markdown;
   readonly DiffVersions _versions;
   readonly SideBySideDifferenceView _sides;
   readonly Func<double> _getMaxHeight;

   ///<summary>Null when the diff is of a file that was added or deleted as a whole.</summary>
   readonly HunkLeveling? _leveling;

   ///<summary>Is over all of the diff while it's selected, as nothing would be seen of what is behind the changes.</summary>
   readonly Border _selection = new() { IsHitTestVisible = false, IsVisible = false, Opacity = 0.5 };

   ///<summary>The width that <see cref="MeasureRoom"/> was given last, and the height that it returned. Null before that.</summary>
   (double Width, double Height)? _measuredRoom;

   ///<param name="diff">The diff.</param>
   ///<param name="markdown">Is to show it, among other markdown.</param>
   ///<param name="getMaxHeight">Gives how high it is at most. One with more lines is scrolled.</param>
   internal DiffView(DiffBlock diff, RenderedMarkdownView markdown, Func<double> getMaxHeight)
   {
      (Code, _markdown, _versions, _getMaxHeight) = (diff.Text.Value, markdown, new DiffVersions(diff.Diff!), getMaxHeight);
      Cursor = Cursor.Default; // Not that of the text around it.
      _sides = new SideBySideDifferenceView(_versions.Difference, CreateSide);
      if(_sides is { Before: DiffSideView before, After: DiffSideView after }) _leveling = new HunkLeveling(_versions.Difference, before, after);
      _bindings.Add(_selection.Bind(Border.BackgroundProperty, markdown.GetObservable(RenderedMarkdownView.SelectionBrushProperty)));
      Children.AddRange([_sides, _selection]);
   }

   DiffSideView CreateSide()
   {
      var side = new DiffSideView(_markdown.FollowsLinksOnClick);
      foreach(var property in (AvaloniaProperty[])[RenderedMarkdownView.MonospaceFontFamilyProperty, RenderedMarkdownView.SelectionBrushProperty, RenderedMarkdownView.LinkForegroundProperty, RenderedMarkdownView.ColoursCodeProperty])
         _bindings.Add(side.Bind(property, _markdown.GetObservable(property)));
      return side;
   }

   public void Dispose() => _bindings.ForEach(it => it.Dispose());

   ///<summary>What the diff is written as.</summary>
   internal string Code { get; }

   internal bool IsSelected { get => _selection.IsVisible; set => _selection.IsVisible = value; }

   ///<summary>What each side shows, first what the code was before the change. Only the sides that there are.</summary>
   IEnumerable<(VersionView View, DiffVersion Version)> Sides
   {
      get
      {
         if(_sides.BeforeView is {} before) yield return (before, _versions.Before);
         if(_sides.AfterView is {} after) yield return (after, _versions.After);
      }
   }

   ///<summary>What was shown last. It's to be shown anew each time that something else is selected in the markdown, and there may be thousands.</summary>
   (IReadOnlyList<(IBrush, PartOfABlock)> Highlights, IReadOnlyList<(LinkOfTheApplication, PartOfABlock)> Links) _shown = ([], []);

   ///<summary>Shows <paramref name="highlights"/>, each over a part of the diff as it's written, on the sides that have that.</summary>
   internal void ShowHighlights(IReadOnlyList<(IBrush Background, PartOfABlock Part)> highlights)
   {
      if(ReferenceEquals(highlights, _shown.Highlights)) return;

      _shown.Highlights = highlights;
      foreach(var side in Sides) side.View.ShowHighlights([..highlights.SelectMany(it => side.Version.Find(it.Part).Select(range => new TextHighlight(range, it.Background)))]);
   }

   ///<summary>Shows <paramref name="links"/>, each over a part of the diff as it's written, on the sides that have that.</summary>
   internal void ShowLinks(IReadOnlyList<(LinkOfTheApplication Link, PartOfABlock Part)> links)
   {
      if(ReferenceEquals(links, _shown.Links)) return;

      _shown.Links = links;
      foreach(var side in Sides) side.View.ShowLinks([..links.SelectMany(it => side.Version.Find(it.Part).Select(it.Link.PlaceOver))]);
   }

   ///<summary>Where the link at <paramref name="point"/> of the view leads. Null when none is there.</summary>
   internal LinkDestination? FindLinkDestination(Point point) => Sides.Select(it => it.View.FindLinkDestination(point - GetPosition(it.View))).FirstOrDefault(it => it is not null);

   ///<returns>Where a person sees <paramref name="part"/> of the diff as it's written, on the sides that have it. Empty when it isn't in view, or isn't shown, as the line above a hunk isn't.</returns>
   internal IReadOnlyList<Rect> FindVisibleBounds(PartOfABlock part) =>
      [..Sides.SelectMany(side => side.Version.Find(part).SelectMany(side.View.FindVisibleBounds).Select(it => it.Translate(GetPosition(side.View))))];

   Vector GetPosition(VersionView side) => side.TranslatePoint(default, this)!.Value;

   ///<summary>Scrolls to the start of <paramref name="part"/> of the diff as it's written, unless a person sees that already. Both sides go there, also when only one has it.</summary>
   internal void ScrollTo(PartOfABlock part)
   {
      foreach(var (view, version) in Sides.Reverse())
      {
         if(version.Find(part).ToList() is not [var start, ..]) continue;
         view.ScrollTo(start);
         return;
      }
   }

   ///<returns>The room that it needs where <paramref name="width"/> is available, which it takes all of, unless that is infinite.</returns>
   internal Size MeasureRoom(double width)
   {
      MeasureAt(width);
      _measuredRoom = (width, DesiredSize.Height);
      return new Size(double.IsInfinity(width) ? _sides.WidthOfAllLines : width, DesiredSize.Height);
   }

   ///<summary>Whether it needs more room or less than <see cref="MeasureRoom"/> returned, as it has changed since, such as by another font.</summary>
   internal bool NeedsOtherRoom()
   {
      if(_measuredRoom is not {} measured) return false;

      MeasureAt(measured.Width);
      return !DesiredSize.Height.Equals(measured.Height);
   }

   void MeasureAt(double width) => Measure(new Size(width, double.PositiveInfinity));

   ///<remarks>It takes the width that it's given, and asks for none, so that what it asks for is the same at any width: no line of it wraps.</remarks>
   protected override Size MeasureOverride(Size availableSize)
   {
      _sides.MaxHeight = _getMaxHeight();
      _leveling?.Level(_sides.MaxHeight);
      return base.MeasureOverride(availableSize).WithWidth(0);
   }

   ///<summary>What is pressed here isn't pressed in the markdown around the diff.</summary>
   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      base.OnPointerPressed(e);
      e.Handled = true;
   }
}
