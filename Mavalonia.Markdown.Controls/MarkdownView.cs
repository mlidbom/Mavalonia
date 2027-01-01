using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Clipboards;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Menus;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Rendered.CodeButtons;
using Mavalonia.Markdown.Controls.Rendered.Input;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls;

///<summary>A control that shows markdown to be read. A person can select in it, and copies what is selected as the text that is seen, beside the markdown that it is.</summary>
///<remarks>
/// Setting <see cref="Markdown"/> again is quick, such as for text that is still being written. What is selected stays selected, when the text before it is the same.
/// </remarks>
public class MarkdownView : RenderedMarkdownView
{
   [PublicAPI]
   public static readonly StyledProperty<string> MarkdownProperty = AvaloniaProperty.Register<MarkdownView, string>(nameof(Markdown), "", coerce: Coercion.InsteadOfNull(""));
   [PublicAPI]
   public static readonly StyledProperty<MarkdownDialect> DialectProperty = AvaloniaProperty.Register<MarkdownView, MarkdownDialect>(nameof(Dialect), MarkdownDialect.ForReading, coerce: Coercion.InsteadOfNull(MarkdownDialect.ForReading));
   [PublicAPI]
   public static readonly StyledProperty<bool> ReadsFrontMatterProperty = AvaloniaProperty.Register<MarkdownView, bool>(nameof(ReadsFrontMatter));
   [PublicAPI]
   public static readonly StyledProperty<IReadOnlyList<TextHighlight>> HighlightsProperty = AvaloniaProperty.Register<MarkdownView, IReadOnlyList<TextHighlight>>(nameof(Highlights), [], coerce: Coercion.InsteadOfNull<IReadOnlyList<TextHighlight>>([]));
   [PublicAPI]
   public static readonly StyledProperty<IReadOnlyList<TextLink>> LinksProperty = AvaloniaProperty.Register<MarkdownView, IReadOnlyList<TextLink>>(nameof(Links), [], coerce: Coercion.InsteadOfNull<IReadOnlyList<TextLink>>([]));
   public static readonly StyledProperty<KeyGesture?> CopyAsMarkdownGestureProperty = AvaloniaProperty.Register<MarkdownView, KeyGesture?>(nameof(CopyAsMarkdownGesture), new KeyGesture(Key.C, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));
   public static readonly DirectProperty<MarkdownView, bool> IsAnythingSelectedProperty = AvaloniaProperty.RegisterDirect<MarkdownView, bool>(nameof(IsAnythingSelected), it => it.IsAnythingSelected);
   public static readonly RoutedEvent<LinkClickedEventArgs> LinkClickedEvent = RoutedEvent.Register<MarkdownView, LinkClickedEventArgs>(nameof(LinkClicked), RoutingStrategies.Bubble);
   public static readonly RoutedEvent<MenuOpeningEventArgs> MenuOpeningEvent = RoutedEvent.Register<MarkdownView, MenuOpeningEventArgs>(nameof(MenuOpening), RoutingStrategies.Bubble);

   static readonly AvaloniaProperty[] PropertiesThatWhatIsReadDependsOn = [MarkdownProperty, DialectProperty, ReadsFrontMatterProperty, CodeFilesProperty];

   readonly ReadingKeys _keys;
   readonly MarkdownToRead _read = new("", MarkdownDialect.ForReading);
   DisplayedMarkdown _displayed = DisplayedMarkdown.Of(RenderedMarkdown.Of(""));
   PartsByBlock<LinkOfTheApplication> _linksAsShown = PartsByBlock<LinkOfTheApplication>.None;
   PartsByBlock<IBrush> _highlightsAsShown = PartsByBlock<IBrush>.None;

   ///<summary>Created when this view first lays out code.</summary>
   CodeBlockButtons? _codeBlockButtons;

   ///<summary>See <see cref="CodeBlockButtons.RoomNeeded"/>. Empty when there are none.</summary>
   Size _roomForCodeBlockButtons;

   static MarkdownView()
   {
      IsTabStopProperty.OverrideDefaultValue<MarkdownView>(false);
      AffectsRender<MarkdownView>(HighlightsProperty, LinksProperty);
   }

   public MarkdownView()
   {
      _keys = new ReadingKeys(this);
      _read.Changed += (_, _) => ShowTheChange();
      SetCurrentValue(ContextFlyoutProperty, new MenuOfAMarkdownView(this));
   }

   void ShowTheChange()
   {
      InvalidateWhatIsShown();
      IsAnythingSelected = !_read.Selection.IsEmpty;
   }

   public string Markdown { get => GetValue(MarkdownProperty); set => SetValue(MarkdownProperty, value); }

   ///<summary>What is markup in <see cref="Markdown"/>. <see cref="MarkdownDialect.PlainText"/> shows text that isn't markdown.</summary>
   public MarkdownDialect Dialect { get => GetValue(DialectProperty); set => SetValue(DialectProperty, value); }

   ///<summary>Whether YAML between two <c>---</c> lines at the very start of <see cref="Markdown"/> is front matter, as in a skill or a memory:<br/>
   /// shown in a box as code is, with YAML's colours. Otherwise the first <c>---</c> is a line across the page.<br/>
   /// In <see cref="MarkdownDialect.PlainText"/>, nothing is markup, and there is no front matter either.</summary>
   public bool ReadsFrontMatter { get => GetValue(ReadsFrontMatterProperty); set => SetValue(ReadsFrontMatterProperty, value); }

   ///<summary>What is markup in <see cref="Markdown"/> as the view reads it: <see cref="Dialect"/>, with front matter where <see cref="ReadsFrontMatter"/> is on, and with included code where there are <see cref="RenderedMarkdownView.CodeFiles"/>.<br/>
   /// <c>RenderedMarkdown.Of(Markdown, EffectiveDialect)</c>, such as off the UI thread, has the same <see cref="PlainText"/> as the view.</summary>
   [PublicAPI]
   public MarkdownDialect EffectiveDialect
   {
      get
      {
         var dialect = ReadsFrontMatter ? Dialect.WithFrontMatter : Dialect;
         return CodeFiles is null ? dialect : dialect.WithIncludedCode;
      }
   }

   ///<summary>A person has clicked a link, of the markdown or of <see cref="Links"/>, or an image. The view itself opens nothing.</summary>
   public event EventHandler<LinkClickedEventArgs>? LinkClicked { add => AddHandler(LinkClickedEvent, value); remove => RemoveHandler(LinkClickedEvent, value); }

   ///<summary>The menu that the right button or the menu key opens is opening. The application can add its own items to a section of it, such as <see cref="MenuOpeningEventArgs.Clipboard"/>, or anywhere in <see cref="MenuOpeningEventArgs.Items"/>.</summary>
   ///<remarks>The event isn't raised while the application has given the view a menu of its own, in <c>ContextMenu</c> or <c>ContextFlyout</c>.</remarks>
   public event EventHandler<MenuOpeningEventArgs>? MenuOpening { add => AddHandler(MenuOpeningEvent, value); remove => RemoveHandler(MenuOpeningEvent, value); }

   ///<summary>The plain text of the markdown before link labels, and with the lines that include code rather than the code. All ranges passed to this view use these positions.</summary>
   public PlainText PlainText => _read.Original.PlainText;

   ///<summary>The text on screen, with each <see cref="TextLink.Label"/> in place of its original words, and included code in place of the line that includes it.</summary>
   public string DisplayedText => _read.Rendered.PlainText.Value;

   ///<summary>What is highlighted. Where highlights overlap, the last is uppermost. They are drawn of the text that is there now: when that changes, set them anew.</summary>
   public IReadOnlyList<TextHighlight> Highlights { get => GetValue(HighlightsProperty); set => SetValue(HighlightsProperty, value); }

   private protected override PartsByBlock<IBrush> HighlightsToDraw => _highlightsAsShown;

   ///<summary>
   /// Text that is shown as links where the markdown has none, such as names that the application knows. They are drawn as the markdown's links are, in
   /// <see cref="RenderedMarkdownView.LinkForeground"/> or each in its own <see cref="TextLink.Foreground"/>, and underlined,<br/>
   /// solid or dotted as each <see cref="TextLink.Underline"/> says, in code too, and are clicked as they are: see <see cref="LinkClicked"/>.
   ///</summary>
   ///<remarks>
   /// The markdown stays as it is, as does what is copied of it. Where one overlaps a link of the markdown, that of the markdown is clicked. Where they overlap
   /// one another, the last is. They are of the text that is there now: when that changes, set them anew.<br/>
   /// Links with a <see cref="TextLink.Label"/> can change wrapping and size.
   ///</remarks>
   public IReadOnlyList<TextLink> Links { get => GetValue(LinksProperty); set => SetValue(LinksProperty, value); }

   private protected override PartsByBlock<LinkOfTheApplication> LinksOfTheApplication => _linksAsShown;

   ///<summary>No more than what it shows needs, as a <see cref="Avalonia.Controls.TextBlock"/> asks for: aligned to a side rather than stretched, such as in the bubble of a message, it's no wider than its widest line, or than the buttons of its code, with the caption of a diagram beside them.</summary>
   ///<remarks>
   /// Laid out again at that width, its lines end where they did, since each of them fits in it and the next word didn't fit in the width that it was offered.<br/>
   /// It has room for the buttons while they're hidden too, so that it stays as wide as it is when the pointer comes and goes.
   ///</remarks>
   private protected override double WidthToAskFor(DocumentLayout layout) => layout.WidthOfWhatItShows;

   ///<summary>0 before this view first lays out code, when it has no buttons yet.</summary>
   private protected override double WidthOfTheButtonsOf(CodeBlock block) => _codeBlockButtons?.WidthNeededFor(block, CanOpenCode) ?? 0;

   ///<summary>Where the text of <paramref name="range"/> is shown: a rectangle for each line of it.</summary>
   ///<remarks>What is in a diff that is shown side by side is on one of its sides, or on both. Where that isn't seen, such as as the diff is scrolled elsewhere, it's all of the diff: see <see cref="ScrollDiffsTo(PlainTextRange)"/>.</remarks>
   public IReadOnlyList<Rect> BoundsOf(PlainTextRange range) => [.._displayed.PartsOf(range).SelectMany(BoundsOf)];

   ///<summary>
   /// Scrolls the diffs that are shown side by side to what they have of <paramref name="range"/>, such as what a search has found, unless a person sees that already.<br/>
   /// To be done before what the view is in is scrolled to its <see cref="BoundsOf(PlainTextRange)"/>.
   ///</summary>
   ///<remarks>Only while the view is in a window.</remarks>
   public void ScrollDiffsTo(PlainTextRange range) => ScrollDiffsTo(_displayed.PartsOf(range));

   ///<summary>Where <paramref name="range"/>, all of a line of the text, is shown, on however many lines that is. One without text has no width.</summary>
   internal Rect GetBoundsOfLine(PlainTextRange range) =>
      BoundsOf(range) is { Count: > 0 } bounds ? bounds.Aggregate((all, it) => all.Union(it)) : Layout.LineOf(_displayed.PositionOf(range.Start)).Bounds.WithWidth(0);

   ///<summary>Where the link at <paramref name="point"/> of the view leads, as the markdown says it, or else the image there, or else the last of <see cref="Links"/> there. Null when none is there.</summary>
   ///<remarks>While the pointer is at a diagram, the links to pages about its type are some too.</remarks>
   public string? TargetOfTheLinkAt(Point point) => FindLinkDestination(point)?.Target;

   ///<summary>
   /// Where in <see cref="Markdown"/> the caret goes when a person clicks at <paramref name="point"/> of the view to write there, such as in a <see cref="MarkdownEditor"/> that the application<br/>
   /// puts in place of the view: the offset that a click at the same place in that puts its caret at. See <see cref="MarkdownEditor.Selection"/>.
   ///</summary>
   ///<remarks>
   /// It's always a place in the text, the nearest one, also when the point is beside, above or below the text.<br/>
   /// It's an offset in the markdown, not in <see cref="PlainText"/>: after the last letter of a bold word, it's before the <c>**</c>, so that what is typed there is bold too.<br/>
   /// What is shown as a whole has only its start and its end, and the nearer one is returned: of a diagram or a diff side by side, those of its code, inside the fences; of an image, a drawn link<br/>
   /// or included code, those of the markdown that it's shown in place of; and of a <see cref="TextLink.Label"/>, those of the text that it's over. At the box of a task, it's the start of the text after it.<br/>
   /// Before the view is laid out, nothing is at any point yet. An offset in the text is returned then too, but which one says nothing.
   ///</remarks>
   public int GetOffsetAt(Point point) => _displayed.Rendered.OffsetToWriteAt(Layout.PositionNearestTo(point));

   ///<summary>What Copy link in the menu copies when it's opened at <paramref name="point"/>. Null when no link is there.</summary>
   internal string? FindCopiedTarget(Point point) => FindLinkDestination(point)?.CopiedTarget;

   ///<summary>Tells when it changes, such as for a command that needs something to be selected.</summary>
   public bool IsAnythingSelected { get; private set => SetAndRaise(IsAnythingSelectedProperty, ref field, value); }

   ///<summary>The markdown of what is selected. Empty when nothing is. Of a diagram alone, it's all of its block of code, with the fences.</summary>
   public string SelectedMarkdown => _read.SelectedMarkdown;

   public void SelectAll()
   {
      SelectingStarts();
      _read.SelectAll();
   }

   [PublicAPI]
   public void SelectNothing() => _read.SelectNothing();

   ///<summary>Puts what is selected on the clipboard as the text that is seen, without markup, for programs that know nothing of markdown. Does nothing when nothing is selected.</summary>
   ///<remarks>Beside it go the markdown, in a format of our own, which pasting in a <see cref="MarkdownEditor"/> takes, and rich text, for programs that take that.</remarks>
   [PublicAPI]
   public Task Copy() => IsAnythingSelected ? CopiedSelection.AsItIsSeen(_read).PutOn(this.Clipboard) : Task.CompletedTask;

   ///<summary>Does what <see cref="Copy"/> does, but with the markdown as the text, for programs that take markdown as text, such as a terminal.</summary>
   [PublicAPI]
   public Task CopyAsMarkdown() => IsAnythingSelected ? CopiedSelection.AsMarkdown(_read).PutOn(this.Clipboard) : Task.CompletedTask;

   ///<summary>The keys that do what <see cref="CopyAsMarkdown"/> does. Null for none.</summary>
   public KeyGesture? CopyAsMarkdownGesture { get => GetValue(CopyAsMarkdownGestureProperty); set => SetValue(CopyAsMarkdownGestureProperty, value); }

   internal override SelectableMarkdown Shown => _read;

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(PropertiesThatWhatIsReadDependsOn.Contains(change.Property))
      {
         _read.Show(Markdown, EffectiveDialect);
         ShowTheLinks();
      }
      else if(change.Property == LinksProperty) ShowTheLinks();
      else if(change.Property == HighlightsProperty) ShowTheHighlights();
   }

   ///<summary>To be done when the links change, or the text or the included code that they're among: displays their labels, those that the application draws, the diagrams and the code, and finds the parts of each link in the blocks that it's in, once, for drawing and clicking.</summary>
   void ShowTheLinks()
   {
      _displayed = _displayed.FollowedBy(_read.Original, Links, FindDrawnLinks(_read.Original), IsVisualized, CodeOf);
      _read.Display(_displayed.Rendered);
      _linksAsShown = new PartsByBlock<LinkOfTheApplication>(Links.Select(it => (LinkOfTheApplication.Of(it), _displayed.PartsToLink(it.Range))));
      ShowTheHighlights();
   }

   private protected override void ShowOtherIncludedCode() => ShowTheLinks();

   private protected override void ShowOtherDrawnLinks()
   {
      ShowTheLinks();
      base.ShowOtherDrawnLinks();
   }

   private protected override void ShowOtherDiagrams()
   {
      ShowTheLinks();
      base.ShowOtherDiagrams();
   }

   bool IsVisualized(CodeBlock code) => code.DescribesDiagram ? Appearance.DiagramOf(code) is { IsDrawn: true } : RecognizesDiffs && DiffLayout == DiffLayout.SideBySide && code.DescribesDiff;

   private protected override void ApplyDiffLayout()
   {
      ShowTheLinks();
      LayOutAnewWithTheSameTexts();
   }

   ///<summary>Why code that should describe a diagram is shown as code.</summary>
   private protected override IReadOnlyList<RenderedBlock> ShownBelow(RenderedBlock block) =>
      block is CodeBlock { DescribesDiagram: true } code && Appearance.DiagramOf(code)?.Error is {} error ? [new DiagramErrorBlock(code, error)] : [];

   ///<summary>To be done when the highlights change, or the text that they're of: finds the parts of each in the blocks that it's in, once, for drawing.</summary>
   void ShowTheHighlights()
   {
      _highlightsAsShown = new PartsByBlock<IBrush>(Highlights.Select(it => (it.Background, _displayed.PartsToHighlight(it.Range))));
      UpdateDiffViews();
   }

   ///<summary>Whether there are buttons at a block of code, such as to copy it, while the pointer is at it.</summary>
   private protected virtual bool HasCodeBlockButtons => true;

   private protected override double SpaceForCodeBlockButtons => _roomForCodeBlockButtons.Height;

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      if(IsAnythingSelected) SelectionOfAWindow.IsNowIn(this);
   }

   protected override Size MeasureOverride(Size availableSize)
   {
      if(_codeBlockButtons is null && HasCodeBlockButtons && _read.Rendered.Blocks.Any(it => it is CodeBlock { HasCode: true })) CreateCodeBlockButtons();
      _codeBlockButtons?.Measure(Size.Infinity);
      var room = _codeBlockButtons?.RoomNeeded(CanOpenCode) ?? default;
      if(room != _roomForCodeBlockButtons)
      {
         _roomForCodeBlockButtons = room;
         LayOutAnew();
      }
      return base.MeasureOverride(availableSize);
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      var size = base.ArrangeOverride(finalSize);
      _codeBlockButtons?.ArrangeAtItsBlock();
      return size;
   }

   protected override void OnKeyDown(KeyEventArgs e)
   {
      if(!IsFromDiffView(e)) _keys.Press(e);
   }

   internal override void PointAt(Point point, KeyModifiers modifiers)
   {
      base.PointAt(point, modifiers);
      if(_codeBlockButtons is { IsVisible: true }) InvalidateArrange();
   }

   ///<summary>Shows what can be done with what is at <paramref name="point"/>: that a link can be clicked, the caption of a diagram, and the buttons for a code block.</summary>
   private protected override void ShowWhatIsAt(Point point, KeyModifiers modifiers, DocumentLayout layout)
   {
      base.ShowWhatIsAt(point, modifiers, layout);

      var canBeClicked = TargetIn(layout, point, modifiers) is not null ? CanFollowLinks(modifiers) : DiagramToOpenAt(point, layout) is not null;
      Cursor = canBeClicked ? Cursors.OfALink : Cursors.OfText;

      if(layout.CodeAt(point) is {} code) _codeBlockButtons?.ShowFor(_displayed.WithoutLabels(code.Block), code, CanOpenCode, Appearance.BackgroundOfButtons);
      else _codeBlockButtons?.Hide();
   }

   private protected override void Open(CodeBlock shown) => OpenOriginal(_displayed.WithoutLabels(shown));

   void OpenOriginal(CodeBlock block) => OpenInWindow(block, GetLinksIn(block));

   ///<summary>Those of <see cref="Links"/> that are over <paramref name="block"/>, one of the blocks of the markdown, in the text of that.</summary>
   IReadOnlyList<TextLink> GetLinksIn(CodeBlock block) =>
      [..Links.SelectMany(link => PlainText.PartsOf(link.Range).Where(it => it.Block == block).Select(it => link with { Range = it.RangeInBlock }))];

   void CreateCodeBlockButtons()
   {
      _codeBlockButtons = new CodeBlockButtons(OpenOriginal, RecognizesDiffs ? layout => SetCurrentValue(DiffLayoutProperty, layout) : null);
      LogicalChildren.Add(_codeBlockButtons);
      VisualChildren.Add(_codeBlockButtons);
   }

   private protected override void PointAtNothing()
   {
      base.PointAtNothing();
      _codeBlockButtons?.Hide();
   }

   internal override void SelectingStarts() => SelectionOfAWindow.IsNowIn(this);
}
