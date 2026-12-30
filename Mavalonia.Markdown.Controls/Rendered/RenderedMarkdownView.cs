using System.Collections.Immutable;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.CodeInclusions;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;
using Mavalonia.Markdown.Controls.Rendered.Diffs;
using Mavalonia.Markdown.Controls.Rendered.Input;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Controls.Rendered.Windows;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Shows markdown as it is rendered, and lets a person select in it.</summary>
public abstract partial class RenderedMarkdownView : Control
{
   ///<summary>The line width used when the parent offers unlimited horizontal space.
   /// A reader inside a horizontal scroll viewer can use <see cref="double.PositiveInfinity"/> to keep whole lines.</summary>
   protected virtual double WidthWhenAnyIsAvailable => 600;
   const double HeightDrawnBeyondWhatIsSeen = 1200;

   static readonly RenderedMarkdown NothingRendered = RenderedMarkdown.Of("");

   readonly PointerInput _pointer;
   readonly DiffViews _diffViews;
   readonly LatestLayout _latestLayout = new();

   ///<summary>Null when code isn't included from any files.</summary>
   LoadedCode? _loadedCode;

   ///<summary>Null when none are loaded.</summary>
   LoadedImages? _images;

   ///<summary>Null when the application draws none.</summary>
   LinkDrawings? _linkDrawings;

   ///<summary>Null before the first is opened.</summary>
   CodeWindows? _codeWindows;

   Rect _viewport = new(0, 0, double.MaxValue, double.MaxValue);

   ///<summary>The part of the view that was drawn last. Scrolling inside it needs nothing to be drawn anew.</summary>
   Rect _drawn;

   bool _isGettingTheFocus;

   ///<summary>Where the pointer is, and the modifier keys that were pressed as it came there. Null when it isn't over the view.</summary>
   (Point Point, KeyModifiers Modifiers)? _pointedAt;

   static RenderedMarkdownView()
   {
      FocusableProperty.OverrideDefaultValue<RenderedMarkdownView>(true);
      ClipToBoundsProperty.OverrideDefaultValue<RenderedMarkdownView>(true);
      AffectsMeasure<RenderedMarkdownView>(PropertiesThatTheLayoutDependsOn);
      AffectsRender<RenderedMarkdownView>([..PropertiesThatTheLayoutDependsOn, ColoursCodeProperty]);
      GotFocusEvent.AddClassHandler<RenderedMarkdownView>((view, focus) => view._isGettingTheFocus |= ReferenceEquals(focus.Source, view)); // Not when it's a side of a diff in it.
      GotFocusEvent.AddClassHandler<TopLevel>((_, focus) => HasGotTheFocus(focus.Source), handledEventsToo: true); // The last that is told, after what scrolls.
      RequestBringIntoViewEvent.AddClassHandler<RenderedMarkdownView>((view, request) => view.StayWhereItIsWhenItGetsTheFocus(request));
   }

   private protected RenderedMarkdownView()
   {
      _diffViews = new DiffViews(this, VisualChildren, LogicalChildren);
      _pointer = new PointerInput(this);
      Cursor = Cursors.OfText;
      EffectiveViewportChanged += (_, change) => ShowWhatIsIn(change.EffectiveViewport);
      ActualThemeVariantChanged += (_, _) =>
      {
         LayOutAnew();
         RedrawLinks();
      };
      ResourcesChanged += (_, _) => LayOutAnewWhenItLooksOtherwise();
   }

   ///<summary>Avalonia shows a control as in a mirror where the direction is from right to left, unless it says that its text mustn't be.</summary>
   protected override bool BypassFlowDirectionPolicies => true;

   ///<summary>What is shown. Null while nothing is.</summary>
   internal abstract SelectableMarkdown? Shown { get; }

   RenderedMarkdown Rendered => Shown?.Rendered ?? NothingRendered;

   ///<summary>To be done when what is shown, or what is selected in it, has changed.</summary>
   private protected void InvalidateWhatIsShown()
   {
      if(!_latestLayout.IsOf(Rendered, GetLayoutWidth(Bounds.Width))) InvalidateMeasure();
      InvalidateVisual();
      UpdateDiffViews();
   }

   ///<summary>Has the views of the diffs show what is selected, highlighted and linked of them. To be done when any of that is another.</summary>
   private protected void UpdateDiffViews()
   {
      if(_diffViews.IsEmpty || Shown is not {} shown) return;

      _diffViews.ShowSelection(shown.Selection.Range);
      _diffViews.ShowHighlights(HighlightsToDraw);
      _diffViews.ShowLinks(LinksOfTheApplication);
   }

   private protected void LayOutAnew()
   {
      ForgetTheLayout();
      InvalidateMeasure();
      InvalidateVisual();
   }

   ///<summary>To be done when the appearance or the padding changes. The caption is gone until the view is laid out again, since what it's drawn with is disposed with the layout.</summary>
   void ForgetTheLayout()
   {
      _latestLayout.ForgetAll();
      ShownCaption = null;
   }

   ///<summary>Resources change for many reasons, most of which change nothing about the view. While it isn't in a window, it has none, and keeps the looks that it had.</summary>
   void LayOutAnewWhenItLooksOtherwise()
   {
      if(((ILogical)this).IsAttachedToLogicalTree && _latestLayout.LooksOtherwiseThan(Appearance)) LayOutAnew();
   }

   ///<summary>To be done when there are other images or diagrams, or other included code, to show than before.</summary>
   private protected void LayOutAnewWithTheSameTexts()
   {
      _latestLayout.ForgetAllButTheTexts();
      InvalidateMeasure();
      InvalidateVisual();
   }

   ///<summary>The layout of what is rendered now, also when it has changed since the view was measured.</summary>
   internal DocumentLayout Layout => LayOutAt(Bounds.Width);

   ///<summary>The layout of what is rendered now, <paramref name="width"/> wide. The latest layout is used again while it is of that.</summary>
   ///<remarks>review-naming: LayOutAt, renamed from LayOut, as CA1708 refuses two members whose snames differ only in case, and <see cref="Layout"/> is the other.</remarks>
   private protected DocumentLayout LayOutAt(double width)
   {
      _diffViews.Show(Rendered);
      return _latestLayout.LayOut(Rendered, () => Appearance, GetLayoutWidth(width), Padding);
   }

   ///<summary>The width that the view is laid out at while it's <paramref name="width"/> wide.</summary>
   private protected virtual double GetLayoutWidth(double width) => width;

   ///<summary>How wide the view has to be for no line to wrap, but for those that <see cref="MaxLineLength"/> wraps at any width.</summary>
   internal double UnwrappedWidth => _latestLayout.GetUnwrappedWidth(Rendered, () => Appearance, Padding);

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(PropertiesThatTheLayoutDependsOn.Contains(change.Property))
      {
         ForgetTheLayout();
         _diffViews.InvalidateMeasure(); // As high as so many lines are, which may be higher or lower now.
      }
      else if(change.Property == DiffLayoutProperty) ApplyDiffLayout();
      else if(change.Property == MaxDiffLinesProperty) _diffViews.InvalidateMeasure();
      else if(change.Property == ShowCodeWindowProperty) LayOutForCanOpenCode();
      else if(change.Property == CodeFilesProperty) IncludeCodeFrom(change.GetNewValue<ICodeFiles?>());
      else if(change.Property == LoadImageProperty) LoadAllImagesAnew();
      else if(change.Property == DrawLinkProperty) RedrawLinks();

      if(PropertiesThatLinksAreDrawnBy.Contains(change.Property) && _linkDrawings is not null) ShowOtherDrawnLinks();
   }

   ///<summary>Asks <see cref="DrawLink"/> anew for what is drawn in place of each link: to be done when that is to look otherwise than it did, such as when something that links lead to has got another name.</summary>
   ///<remarks>It's done without this when the theme or the font size changes, and when <see cref="DrawLink"/> is set to another.</remarks>
   public void RedrawLinks()
   {
      if(DrawLink is null && _linkDrawings is null) return;

      _linkDrawings = DrawLink is {} draw ? new LinkDrawings(draw) : null;
      ForgetTheLayout(); // It has the drawings that there were.
      ShowOtherDrawnLinks();
   }

   ///<summary>To be done when the application may draw other links than before.</summary>
   private protected virtual void ShowOtherDrawnLinks() => LayOutAnewWithTheSameTexts();

   ///<inheritdoc cref="LinkDrawings.FindDrawnLinks"/>
   ///<remarks>None while the view is in no window: it doesn't have the font size yet that they're to be drawn in.</remarks>
   private protected ImmutableHashSet<string> FindDrawnLinks(RenderedMarkdown rendered) =>
      _linkDrawings is {} drawings && this.IsAttachedToVisualTree() && rendered.Objects.Count > 0 ? drawings.FindDrawnLinks(rendered, Appearance) : [];

   void LoadAllImagesAnew()
   {
      _images = LoadImage is {} load ? new LoadedImages(load, whenLoaded: ShowOtherImages) : null;
      ShowOtherImages();
   }

   ///<summary>To be done when there are other images to show than before.</summary>
   private protected virtual void ShowOtherImages() => LayOutAnewWithTheSameTexts();

   ///<summary>The <see cref="InlineImage.Source"/> of each image that is loaded.</summary>
   internal ImmutableHashSet<string> SourcesOfLoadedImages => _images?.Sources ?? [];

   ///<summary>The images to load that laying out what is shown doesn't ask for, since they're shown as their markup until they're loaded.</summary>
   private protected virtual IEnumerable<InlineImage> ImagesShownAsMarkupToLoad => [];

   ///<summary>Done each time that the view is drawn, so that none is loaded for a view that isn't seen.</summary>
   void LoadImagesShownAsMarkup()
   {
      if(_images is null) return;

      foreach(var image in ImagesShownAsMarkupToLoad) _images.LoadUnlessAskedForBefore(image);
   }

   void IncludeCodeFrom(ICodeFiles? files)
   {
      _loadedCode?.StopFollowingTheFiles();
      _loadedCode = files is null ? null : new LoadedCode(files, included: () => Shown?.MarkdownToCopy.CodeInclusions ?? [], whenOther: ShowOtherIncludedCode);
      if(this.IsAttachedToVisualTree()) _loadedCode?.FollowTheFiles();
      ShowOtherIncludedCode();
   }

   ///<summary>Shows the diffs in the <see cref="DiffLayout"/>. To be done when that is another.</summary>
   private protected abstract void ApplyDiffLayout();

   ///<summary>Whether <paramref name="e"/> is of a side of a diff that is shown side by side, rather than of the text around that.</summary>
   private protected bool IsFromDiffView(RoutedEventArgs e) => _diffViews.Contains(e.Source);

   ///<summary>To be done when there may be other diagrams to show than before.</summary>
   private protected virtual void ShowOtherDiagrams() => LayOutAnewWithTheSameTexts();

   ///<summary>To be done when there is other included code to show than before.</summary>
   private protected virtual void ShowOtherIncludedCode() => LayOutAnewWithTheSameTexts();

   ///<summary>The code that <paramref name="inclusion"/> includes. Null while it isn't loaded, and when code isn't included from any files.</summary>
   private protected IncludedCode? CodeOf(CodeInclusion inclusion) => _loadedCode?.Of(inclusion);

   ///<summary>Where the code that <paramref name="inclusion"/> includes is: the file, and the lines in it once they're known, such as <c>file.cs#L12-L16</c>.</summary>
   internal string TargetOf(CodeInclusion inclusion) => CodeOf(inclusion)?.Target ?? inclusion.Path;

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      _loadedCode?.FollowTheFiles();
      if(_linkDrawings is not null) ShowOtherDrawnLinks();
      LayOutForCanOpenCode();
   }

   ///<summary>To be done when <see cref="CanOpenCode"/> may be another, such as in another window: what code is opened with needs room, and the captions of diagrams have a link for it, or don't.</summary>
   void LayOutForCanOpenCode()
   {
      LayOutAnewWhenItLooksOtherwise();
      InvalidateMeasure();
   }

   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _loadedCode?.StopFollowingTheFiles();
      PointAtNothing();
   }

   protected override Size MeasureOverride(Size availableSize)
   {
      if(IsInCodeWindow) _diffViews.AvailableHeight = FindHeightForOnlyDiff(availableSize);
      if(_diffViews.NeedOtherRoom()) ForgetTheLayout();
      var layout = double.IsInfinity(availableSize.Width) ? LayOutWhereAnyWidthIsAvailable() : LayOutAt(availableSize.Width);
      return new Size(WidthToAskFor(layout), layout.Size.Height);
   }

   ///<summary>As high as <paramref name="available"/> has room for the diff that is all that the view shows, with what is around it. Null when it shows anything else, or when any height is available, as where that is scrolled.</summary>
   double? FindHeightForOnlyDiff(Size available)
   {
      if(Rendered.Blocks is not [DiffBlock diff] || double.IsInfinity(available.Height)) return null;

      var layout = LayOutAt(available.Width);
      var heightAround = layout.Size.Height - layout.BoundsOf(diff).Height;
      return Math.Max(Appearance.CodeLineHeight, available.Height - heightAround);
   }

   ///<summary>The layout that is <see cref="WidthWhenAnyIsAvailable"/> wide, or wider when the buttons of code need that, with the caption of a diagram beside them. In a <see cref="CodeWindow"/>, it's as wide as the longest line.</summary>
   DocumentLayout LayOutWhereAnyWidthIsAvailable()
   {
      var layout = LayOutAt(IsInCodeWindow ? double.PositiveInfinity : WidthWhenAnyIsAvailable);
      return layout.WidthForTheButtons > layout.Size.Width ? LayOutAt(layout.WidthForTheButtons) : layout;
   }

   ///<summary>The width that the view asks for, of the <paramref name="layout"/> at the width that it's offered: all of it, as an editor's view does, which has room to the right to write more in.</summary>
   private protected virtual double WidthToAskFor(DocumentLayout layout) => layout.Size.Width;

   protected override Size ArrangeOverride(Size finalSize)
   {
      var layout = LayOutAt(finalSize.Width);
      _diffViews.Arrange(layout);
      UpdateDiffViews();
      if(_pointedAt is {} at) ShowWhatIsAt(at.Point, at.Modifiers, layout);
      return finalSize;
   }

   void ShowWhatIsIn(Rect viewport)
   {
      _viewport = viewport;
      var seen = viewport.Intersect(new Rect(Bounds.Size));
      if(seen is { Width: > 0, Height: > 0 } && !_drawn.Contains(seen)) InvalidateVisual();
   }

   ///<remarks>
   /// Avalonia draws a view in something hidden too, which it doesn't measure. Drawing that would lay it out, and so measure the buttons of code, and Avalonia throws when anything is measured while it draws.<br/>
   /// So nothing is drawn of it: Avalonia measures it, and draws it anew, once it's shown.
   ///</remarks>
   public sealed override void Render(DrawingContext context)
   {
      if(!IsMeasureValid) return;

      context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size)); // So that the pointer hits the view where nothing is drawn.
      _drawn = _viewport.Inflate(new Thickness(0, HeightDrawnBeyondWhatIsSeen));
      if(Shown is not {} shown) return;

      LoadImagesShownAsMarkup();
      Layout.Draw(context, shown.Selection.IsEmpty ? null : shown.Selection.Range, HighlightsToDraw, LinksOfTheApplication, MisspelledWordsToMark, _drawn);
      DrawOver(context);
      ShownCaption?.Draw(context);
   }

   ///<summary>The caption of the diagram that the pointer is at. Null when it's at none.</summary>
   ///<remarks>It's found as the pointer moves and as the view is laid out, not as it's drawn: Avalonia throws when a view is to be drawn anew while it draws.</remarks>
   private protected PlacedCaption? ShownCaption
   {
      get;
      private set
      {
         if(field == value) return;

         field = value;
         InvalidateVisual();
      }
   }

   ///<summary>What is drawn behind what is highlighted, the uppermost last, in the text that is rendered.</summary>
   private protected virtual PartsByBlock<IBrush> HighlightsToDraw => PartsByBlock<IBrush>.None;

   ///<summary>The text that is shown as links where the markdown has none, the uppermost last, in the text that is rendered.</summary>
   private protected virtual PartsByBlock<LinkOfTheApplication> LinksOfTheApplication => PartsByBlock<LinkOfTheApplication>.None;

   ///<summary>The words that are marked as misspelled, in the text that is rendered.</summary>
   private protected virtual PartsByBlock<SourceRange> MisspelledWordsToMark => PartsByBlock<SourceRange>.None;

   ///<summary>Where what a click with <paramref name="modifiers"/> at <paramref name="point"/> follows leads: a link, also in the caption of a diagram, or else an image, or, with the keys that links are followed with in an editor, first of all included code. Null when none is there.</summary>
   ///<remarks>Code needs those keys in a view too, as a click in it is otherwise the start of selecting, as in other text.</remarks>
   internal string? TargetAt(Point point, KeyModifiers modifiers) => TargetIn(Layout, point, modifiers);

   ///<inheritdoc cref="TargetAt"/>
   private protected string? TargetIn(DocumentLayout layout, Point point, KeyModifiers modifiers) =>
      this.FollowsLinksWith(modifiers) && layout.CodeInclusionAt(point) is {} inclusion ? TargetOf(inclusion) : FindLinkDestination(layout, point)?.Target;

   ///<summary>Where the link at <paramref name="point"/>, or else the image there, leads. The caption of a diagram is over what else is there.</summary>
   private protected LinkDestination? FindLinkDestination(DocumentLayout layout, Point point)
   {
      if(CaptionLinkAt(point) is {} link) return link is CaptionLink.Page page ? LinkDestination.From(page.Address) : null;
      return layout.CodeAt(point) is { DiffLayout: DiffLayout.SideBySide } ? _diffViews.FindLinkDestination(point) : layout.FindDestination(point, LinksOfTheApplication);
   }

   ///<inheritdoc cref="FindLinkDestination(DocumentLayout, Point)"/>
   internal LinkDestination? FindLinkDestination(Point point) => FindLinkDestination(Layout, point);

   ///<summary>Whether a click with <paramref name="modifiers"/> follows a link, rather than being one in text.</summary>
   private protected bool CanFollowLinks(KeyModifiers modifiers) => FollowsLinksOnClick || this.FollowsLinksWith(modifiers);

   ///<summary>Whether a click alone follows a link. Otherwise, that takes the keys that links are followed with in any editor.</summary>
   internal virtual bool FollowsLinksOnClick => true;

   ///<summary>The link at <paramref name="point"/> in the caption of a diagram. Null when none is there.</summary>
   internal CaptionLink? CaptionLinkAt(Point point) => ShownCaption?.LinkAt(point);

   ///<summary>Has the person edit the diagram whose caption is shown while the pointer is at <paramref name="point"/>. Only where the view <see cref="CanEditDiagrams"/>.</summary>
   internal void EditTheDiagramAt(Point point)
   {
      if(Layout.CodeOfTheCaptionAt(point) is {} code) RequestToEdit(code);
   }

   ///<summary>Opens the diagram whose caption is shown while the pointer is at <paramref name="point"/> in a window of its own.</summary>
   internal void OpenDiagramAt(Point point)
   {
      if(Layout.CodeOfTheCaptionAt(point) is {} code) Open(code);
   }

   ///<summary>Has the person edit <paramref name="diagram"/>, one of the blocks that are rendered. Only where the view <see cref="CanEditDiagrams"/>.</summary>
   private protected virtual void RequestToEdit(CodeBlock diagram) => throw new InvalidOperationException("Nothing can be edited in this view.");

   ///<summary>The task whose box is at <paramref name="point"/>, where a person edits. Null when none is.</summary>
   internal TaskParagraph? TaskWhoseBoxIsAt(Point point) => Layout.TaskWhoseBoxIsAt(point);

   ///<summary>Draws what is to be over the text.</summary>
   private protected virtual void DrawOver(DrawingContext context) {}

   ///<summary>Where the end of the selection that moves is.</summary>
   internal Rect CaretRectangle => Shown is null ? default : CaretRectangleAt(Shown.Caret);

   ///<summary>Where <paramref name="caret"/>, which is in what is rendered now, is drawn.</summary>
   internal Rect CaretRectangleAt(Caret caret) => Layout.CaretAt(caret);

   internal void BringTheCaretIntoView()
   {
      UpdateLayout();
      this.BringIntoView(CaretRectangle.Inflate(new Thickness(0, 4)));
   }

   ///<summary>Scrolls as little as it takes for what is selected to be seen, and the caret at an end of it.</summary>
   internal void BringTheSelectionIntoView()
   {
      UpdateLayout();
      if(Shown is {} shown) BringIntoView([..shown.Rendered.PartsShowing(shown.Selection.Range).SelectMany(BoundsOf), CaretRectangle]);
   }

   ///<summary>Scrolls as little as it takes for what is shown of <paramref name="range"/> to be seen, also a diff that it's in, when that is shown side by side.</summary>
   internal void BringIntoView(SourceRange range)
   {
      UpdateLayout();
      var parts = Rendered.PartsToHighlight(range).ToList();
      ScrollDiffsTo(parts);
      BringIntoView([..parts.SelectMany(BoundsOf)]);
   }

   void BringIntoView(IReadOnlyList<Rect> bounds)
   {
      if(bounds.Count > 0) this.BringIntoView(bounds.Aggregate((all, it) => all.Union(it)).Inflate(new Thickness(0, 4)));
   }

   ///<summary>Scrolls the diffs that are shown side by side to those of <paramref name="parts"/> that are in them, unless a person sees those already.</summary>
   private protected void ScrollDiffsTo(IEnumerable<PartOfABlock> parts)
   {
      UpdateLayout(); // A diff that was never shown has no place for its lines before it is laid out.
      _diffViews.Show(Rendered); // Laying out does nothing while the view is hidden.
      _diffViews.ScrollTo(parts);
   }

   ///<summary>Where <paramref name="part"/> is shown: a rectangle for each line of it. Of a part of a diff that is shown side by side, that's on the sides that have it, or else all of the diff.</summary>
   private protected IEnumerable<Rect> BoundsOf(PartOfABlock part)
   {
      var layout = Layout;
      return part.Block is DiffBlock && part != PartOfABlock.AllOf(part.Block) && _diffViews.FindVisibleBounds(part) is { Count: > 0 } onSides ? onSides : layout.BoundsOf(part);
   }

   ///<summary>A view that gets the focus is to be brought into view as a whole. What is higher than the place it's in would be scrolled to its start by that.</summary>
   void StayWhereItIsWhenItGetsTheFocus(RequestBringIntoViewEventArgs request)
   {
      if(_isGettingTheFocus) request.Handled = true;
   }

   static void HasGotTheFocus(object? focused)
   {
      if(focused is RenderedMarkdownView view) view._isGettingTheFocus = false;
   }

   protected override AutomationPeer OnCreateAutomationPeer() => new RenderedMarkdownAutomationPeer(this);

   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      base.OnPointerPressed(e);
      _pointer.Press(e);
   }

   protected override void OnPointerMoved(PointerEventArgs e)
   {
      base.OnPointerMoved(e);
      _pointer.Move(e);
   }

   protected override void OnPointerReleased(PointerReleasedEventArgs e)
   {
      _pointer.Release(e);
      base.OnPointerReleased(e); // Opens the menu.
   }

   protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
   {
      base.OnPointerCaptureLost(e);
      _pointer.EndSelecting();
   }

   ///<summary>The pointer is at <paramref name="point"/>, and isn't selecting.</summary>
   internal virtual void PointAt(Point point, KeyModifiers modifiers)
   {
      _pointedAt = (point, modifiers);
      ShowWhatIsAt(point, modifiers, Layout);
   }

   protected override void OnPointerExited(PointerEventArgs e)
   {
      base.OnPointerExited(e);
      PointAtNothing();
   }

   ///<summary>The pointer isn't over the view, or the view is no longer in a window: Avalonia doesn't tell that the pointer has left a view that is taken out of one and put back at once.</summary>
   private protected virtual void PointAtNothing()
   {
      _pointedAt = null;
      ShownCaption = null;
   }

   ///<summary>Shows what can be done with what is at <paramref name="point"/>, such as that a link can be clicked, and the caption of a diagram. Done anew when the view is laid out while the pointer is over it.</summary>
   private protected virtual void ShowWhatIsAt(Point point, KeyModifiers modifiers, DocumentLayout layout) => ShownCaption = layout.CaptionAt(point);

   ///<summary>A person has clicked at <paramref name="point"/>, where there's no link.</summary>
   internal void Click(Point point)
   {
      if(DiagramToOpenAt(point, Layout) is {} code) Open(code);
   }

   ///<summary>The code of the diagram at <paramref name="point"/> that a click opens. Null when none is there.</summary>
   private protected CodeBlock? DiagramToOpenAt(Point point, DocumentLayout layout) => CanOpenCode ? layout.CodeOfTheDiagramMadeSmallerAt(point) : null;

   ///<summary>Whether code can be opened in a window of its own. Not in such a window itself.</summary>
   internal bool CanOpenCode => !IsInCodeWindow && CodeWindows.CanOpenFrom(this);

   ///<summary>Opens <paramref name="shown"/>, one of the blocks that are rendered, in a window of its own, as the markdown has it.</summary>
   private protected abstract void Open(CodeBlock shown);

   ///<summary>Opens <paramref name="block"/> in a window of its own.</summary>
   ///<param name="block">As the markdown has it.</param>
   ///<param name="links">What the application shows as links in it, in the text of <paramref name="block"/>.</param>
   private protected void OpenInWindow(CodeBlock block, IReadOnlyList<TextLink> links) => (_codeWindows ??= new CodeWindows(this)).Open(block, links).SurfaceExceptions();

   ///<summary>A person has started to select in the view.</summary>
   internal virtual void SelectingStarts() {}
}
