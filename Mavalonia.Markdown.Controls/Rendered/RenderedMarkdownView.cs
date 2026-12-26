using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.CodeInclusions;
using Mavalonia.Markdown.Controls.Rendered.Input;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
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
   readonly LatestLayout _latestLayout = new();

   ///<summary>Null when code isn't included from any files.</summary>
   LoadedCode? _loadedCode;

   Rect _viewport = new(0, 0, double.MaxValue, double.MaxValue);

   ///<summary>The part of the view that was drawn last. Scrolling inside it needs nothing to be drawn anew.</summary>
   Rect _drawn;

   bool _isGettingTheFocus;

   static RenderedMarkdownView()
   {
      FocusableProperty.OverrideDefaultValue<RenderedMarkdownView>(true);
      ClipToBoundsProperty.OverrideDefaultValue<RenderedMarkdownView>(true);
      AffectsMeasure<RenderedMarkdownView>(PropertiesThatTheLayoutDependsOn);
      AffectsRender<RenderedMarkdownView>([..PropertiesThatTheLayoutDependsOn, ColoursCodeProperty]);
      GotFocusEvent.AddClassHandler<RenderedMarkdownView>((view, _) => view._isGettingTheFocus = true);
      GotFocusEvent.AddClassHandler<TopLevel>((_, focus) => HasGotTheFocus(focus.Source), handledEventsToo: true); // The last that is told, after what scrolls.
      RequestBringIntoViewEvent.AddClassHandler<RenderedMarkdownView>((view, request) => view.StayWhereItIsWhenItGetsTheFocus(request));
   }

   private protected RenderedMarkdownView()
   {
      _pointer = new PointerInput(this);
      Cursor = Cursors.OfText;
      EffectiveViewportChanged += (_, change) => ShowWhatIsIn(change.EffectiveViewport);
      ActualThemeVariantChanged += (_, _) => LayOutAnew();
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
      if(!_latestLayout.IsOf(Rendered, Bounds.Width)) InvalidateMeasure();
      InvalidateVisual();
   }

   private protected void LayOutAnew()
   {
      _latestLayout.ForgetAll();
      InvalidateMeasure();
      InvalidateVisual();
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
   private protected DocumentLayout LayOutAt(double width) => _latestLayout.LayOut(Rendered, () => Appearance, width, Padding);

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(PropertiesThatTheLayoutDependsOn.Contains(change.Property)) _latestLayout.ForgetAll();
      else if(change.Property == CodeFilesProperty) IncludeCodeFrom(change.GetNewValue<ICodeFiles?>());
   }

   void IncludeCodeFrom(ICodeFiles? files)
   {
      _loadedCode?.StopFollowingTheFiles();
      _loadedCode = files is null ? null : new LoadedCode(files, included: () => Shown?.MarkdownToCopy.CodeInclusions ?? [], whenOther: ShowOtherIncludedCode);
      if(this.IsAttachedToVisualTree()) _loadedCode?.FollowTheFiles();
      ShowOtherIncludedCode();
   }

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
   }

   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _loadedCode?.StopFollowingTheFiles();
   }

   protected override Size MeasureOverride(Size availableSize)
   {
      var width = double.IsInfinity(availableSize.Width) ? WidthWhenAnyIsAvailable : availableSize.Width;
      var layout = LayOutAt(width);
      return new Size(WidthToAskFor(layout, availableSize.Width), layout.Size.Height);
   }

   ///<summary>The width that the view asks for, of the <paramref name="layout"/> at the width that it's <paramref name="offered"/>: all of it, as an editor's view does, which has room to the right to write more in.</summary>
   private protected virtual double WidthToAskFor(DocumentLayout layout, double offered) => layout.Size.Width;

   protected override Size ArrangeOverride(Size finalSize)
   {
      LayOutAt(finalSize.Width);
      return finalSize;
   }

   void ShowWhatIsIn(Rect viewport)
   {
      _viewport = viewport;
      var seen = viewport.Intersect(new Rect(Bounds.Size));
      if(seen is { Width: > 0, Height: > 0 } && !_drawn.Contains(seen)) InvalidateVisual();
   }

   public sealed override void Render(DrawingContext context)
   {
      context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size)); // So that the pointer hits the view where nothing is drawn.
      _drawn = _viewport.Inflate(new Thickness(0, HeightDrawnBeyondWhatIsSeen));
      if(Shown is not {} shown) return;

      Layout.Draw(context, shown.Selection.IsEmpty ? null : shown.Selection.Range, HighlightsToDraw, LinksOfTheApplication, _drawn);
      DrawOver(context);
   }

   ///<summary>What is drawn behind what is highlighted, the uppermost last, in the text that is rendered.</summary>
   private protected virtual PartsByBlock<IBrush> HighlightsToDraw => PartsByBlock<IBrush>.None;

   ///<summary>The text that is shown as links where the markdown has none, the uppermost last, in the text that is rendered.</summary>
   private protected virtual PartsByBlock<LinkOfTheApplication> LinksOfTheApplication => PartsByBlock<LinkOfTheApplication>.None;

   ///<summary>Where what a click with <paramref name="modifiers"/> at <paramref name="point"/> follows leads: a link, or else an image, or, with the keys that links are followed with in an editor, first of all included code. Null when none is there.</summary>
   ///<remarks>Code needs those keys in a view too, as a click in it is otherwise the start of selecting, as in other text.</remarks>
   internal string? TargetAt(Point point, KeyModifiers modifiers) => TargetIn(Layout, point, modifiers);

   ///<inheritdoc cref="TargetAt"/>
   private protected string? TargetIn(DocumentLayout layout, Point point, KeyModifiers modifiers) =>
      this.FollowsLinksWith(modifiers) && layout.CodeInclusionAt(point) is {} inclusion ? TargetOf(inclusion) : layout.TargetAt(point, LinksOfTheApplication);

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
      if(Shown is not {} shown) return;

      var selected = shown.Rendered.PartsShowing(shown.Selection.Range).SelectMany(Layout.BoundsOf).Aggregate(CaretRectangle, (all, it) => all.Union(it));
      this.BringIntoView(selected.Inflate(new Thickness(0, 4)));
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
   internal virtual void PointAt(Point point, KeyModifiers modifiers) {}

   ///<summary>A person has clicked at <paramref name="point"/>, where there's no link.</summary>
   internal void Click(Point point)
   {
      if(DiagramToOpenAt(point, Layout) is {} code) RequestToOpen(code);
   }

   ///<summary>The code of the diagram at <paramref name="point"/> that a click opens. Null when none is there.</summary>
   private protected CodeBlock? DiagramToOpenAt(Point point, DocumentLayout layout) => CanOpenCode ? layout.CodeOfTheDiagramMadeSmallerAt(point) : null;

   ///<summary>Whether the application opens blocks of code, such as in windows of their own.</summary>
   private protected abstract bool CanOpenCode { get; }

   ///<summary>Asks the application to open <paramref name="shown"/>, one of the blocks that are rendered, as the markdown has it.</summary>
   private protected abstract void RequestToOpen(CodeBlock shown);

   ///<summary>A person has started to select in the view.</summary>
   internal virtual void SelectingStarts() {}
}
