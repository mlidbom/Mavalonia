using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Clipboards;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Menus;
using Mavalonia.Markdown.Controls.Rendered;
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
   [PublicAPI]
   public static readonly StyledProperty<Func<string, Task<IImage?>>?> LoadImageProperty = AvaloniaProperty.Register<MarkdownView, Func<string, Task<IImage?>>?>(nameof(LoadImage));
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

   ///<summary>Null when none are loaded.</summary>
   LoadedImages? _images;

   ///<summary>Created when this view first lays out code.</summary>
   CodeBlockButtons? _codeBlockButtons;
   double _spaceForCodeBlockButtons;

   EventHandler<OpenCodeBlockRequestedEventArgs>? _openCodeBlockRequested;

   ///<summary>Where the pointer is, and the modifier keys that were pressed as it came there. Null when it isn't over the view.</summary>
   (Point Point, KeyModifiers Modifiers)? _pointedAt;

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

   ///<summary>Loads the image that the markdown says is at a place, or returns null when there is none to show. Null to load none, so that images are shown as their descriptions.</summary>
   ///<remarks>
   /// What an AI writes can hold an image whose address carries what it knows to somebody else, who gets it as soon as the image is loaded. So load only what can't do that, such as files, or images from places that are known.<br/>
   /// An exception in it surfaces on the dispatcher.<br/>
   /// The view never disposes an image it loads: each stays its loader's to dispose, once no view shows it any more.
   /// </remarks>
   public Func<string, Task<IImage?>>? LoadImage { get => GetValue(LoadImageProperty); set => SetValue(LoadImageProperty, value); }

   ///<summary>A person has clicked a link, of the markdown or of <see cref="Links"/>, or an image. The view itself opens nothing.</summary>
   public event EventHandler<LinkClickedEventArgs>? LinkClicked { add => AddHandler(LinkClickedEvent, value); remove => RemoveHandler(LinkClickedEvent, value); }

   ///<summary>Offers an Open button beside Copy while the pointer is over a code block and this event has a subscriber.
   /// Clicking Open gives the application the original block, before any link labels.<br/>
   /// A click on a diagram that there's no room for, and that is drawn smaller than it is, does the same: a <see cref="MarkdownView"/> of the block in a wider place shows it larger.</summary>
   public event EventHandler<OpenCodeBlockRequestedEventArgs>? OpenCodeBlockRequested
   {
      add { _openCodeBlockRequested += value; InvalidateMeasure(); }
      remove { _openCodeBlockRequested -= value; InvalidateMeasure(); }
   }

   bool CanOpenCode => _openCodeBlockRequested is not null;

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

   ///<summary>No more than what it shows needs, as a <see cref="Avalonia.Controls.TextBlock"/> asks for: aligned to a side rather than stretched, such as in the bubble of a message, it's no wider than its widest line, or than the buttons of its code.</summary>
   ///<remarks>
   /// Laid out again at that width, its lines end where they did, since each of them fits in it and the next word didn't fit in the width that it was offered.<br/>
   /// It has room for the buttons while they're hidden too, so that it stays as wide as it is when the pointer comes and goes.
   ///</remarks>
   private protected override double WidthToAskFor(DocumentLayout layout, double offered) =>
      layout.CodeBlocks.Select(it => Math.Min(offered, it.Bounds.Left + _codeBlockButtons!.WidthNeededFor(it.Block, CanOpenCode) + Padding.Right))
            .Append(layout.WidthOfWhatItShows)
            .Max();

   ///<summary>Where the text of <paramref name="range"/> is shown: a rectangle for each line of it.</summary>
   public IReadOnlyList<Rect> BoundsOf(PlainTextRange range) => [.._displayed.PartsOf(range).SelectMany(Layout.BoundsOf)];

   ///<summary>Where the link at <paramref name="point"/> of the view leads, as the markdown says it, or else the image there, or else the last of <see cref="Links"/> there. Null when none is there.</summary>
   public string? TargetOfTheLinkAt(Point point) => Layout.TargetAt(point, LinksOfTheApplication);

   ///<summary>Tells when it changes, such as for a command that needs something to be selected.</summary>
   public bool IsAnythingSelected { get; private set => SetAndRaise(IsAnythingSelectedProperty, ref field, value); }

   ///<summary>The markdown of what is selected. Empty when nothing is.</summary>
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
      else if(change.Property == LoadImageProperty) LoadAllImagesAnew();
   }

   ///<summary>To be done when the links change, or the text or the included code that they're among: displays their labels, the diagrams and the code, and finds the parts of each link in the blocks that it's in, once, for drawing and clicking.</summary>
   void ShowTheLinks()
   {
      _displayed = _displayed.FollowedBy(_read.Original, Links, IsShownAsADiagram, CodeOf);
      _read.Display(_displayed.Rendered);
      _linksAsShown = new PartsByBlock<LinkOfTheApplication>(Links.Select(it => (LinkOfTheApplication.Of(it), _displayed.PartsToLink(it.Range))));
      ShowTheHighlights();
   }

   private protected override void ShowOtherIncludedCode() => ShowTheLinks();

   private protected override void ShowOtherDiagrams()
   {
      ShowTheLinks();
      base.ShowOtherDiagrams();
   }

   bool IsShownAsADiagram(CodeBlock code) => code.DescribesADiagram && Appearance.DiagramOf(code) is { IsDrawn: true };

   ///<summary>Why code that should describe a diagram is shown as code.</summary>
   private protected override IReadOnlyList<RenderedBlock> ShownBelow(RenderedBlock block) =>
      block is CodeBlock { DescribesADiagram: true } code && Appearance.DiagramOf(code)?.Error is {} error ? [new DiagramErrorBlock(code, error)] : [];

   ///<summary>To be done when the highlights change, or the text that they're of: finds the parts of each in the blocks that it's in, once, for drawing.</summary>
   void ShowTheHighlights() => _highlightsAsShown = new PartsByBlock<IBrush>(Highlights.Select(it => (it.Background, _displayed.PartsToHighlight(it.Range))));

   void LoadAllImagesAnew()
   {
      _images = LoadImage is {} load ? new LoadedImages(load, whenLoaded: LayOutAnewWithTheSameTexts) : null;
      LayOutAnewWithTheSameTexts();
   }

   private protected override IImage? ImageOf(InlineImage image) => _images?.Of(image);

   private protected override double SpaceForCodeBlockButtons => _spaceForCodeBlockButtons;

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      if(IsAnythingSelected) SelectionOfAWindow.IsNowIn(this);
   }

   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _pointedAt = null;
   }

   protected override Size MeasureOverride(Size availableSize)
   {
      if(_codeBlockButtons is null && _read.Rendered.Blocks.Any(it => it is CodeBlock { HasCode: true })) CreateCodeBlockButtons();
      _codeBlockButtons?.Measure(Size.Infinity);
      var height = _codeBlockButtons?.HeightNeeded ?? 0;
      if(height != _spaceForCodeBlockButtons)
      {
         _spaceForCodeBlockButtons = height;
         LayOutAnew();
      }
      return base.MeasureOverride(availableSize);
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      if(_pointedAt is {} at) ShowWhatIsAt(at.Point, at.Modifiers, LayOutAt(finalSize.Width));
      _codeBlockButtons?.ArrangeAtItsBlock();
      return base.ArrangeOverride(finalSize);
   }

   protected override void OnKeyDown(KeyEventArgs e) => _keys.Press(e);

   internal override void PointAt(Point point, KeyModifiers modifiers)
   {
      _pointedAt = (point, modifiers);
      ShowWhatIsAt(point, modifiers, Layout);
      if(_codeBlockButtons is { IsVisible: true }) InvalidateArrange();
   }

   ///<summary>Shows what can be done with what is at <paramref name="point"/>: that a link can be clicked, and the buttons for a code block.</summary>
   void ShowWhatIsAt(Point point, KeyModifiers modifiers, DocumentLayout layout)
   {
      Cursor = TargetIn(layout, point, modifiers) is null && DiagramToOpenAt(point, layout) is null ? Cursors.OfText : Cursors.OfALink;

      if(layout.CodeAt(point) is {} code) _codeBlockButtons?.ShowFor(_displayed.WithoutLabels(code.Block), code.Bounds, CanOpenCode, IsDark);
      else _codeBlockButtons?.Hide();
   }

   internal override void Click(Point point)
   {
      if(DiagramToOpenAt(point, Layout) is {} diagram) Open(_displayed.WithoutLabels(diagram));
   }

   ///<summary>The diagram at <paramref name="point"/> that a click opens. Null when none is there.</summary>
   DiagramBlock? DiagramToOpenAt(Point point, DocumentLayout layout) => CanOpenCode ? layout.DiagramMadeSmallerAt(point) : null;

   void Open(CodeBlock block) => _openCodeBlockRequested?.Invoke(this, new OpenCodeBlockRequestedEventArgs(block));

   void CreateCodeBlockButtons()
   {
      _codeBlockButtons = new CodeBlockButtons(Open);
      LogicalChildren.Add(_codeBlockButtons);
      VisualChildren.Add(_codeBlockButtons);
   }

   protected override void OnPointerExited(PointerEventArgs e)
   {
      base.OnPointerExited(e);
      _pointedAt = null;
      _codeBlockButtons?.Hide();
   }

   internal override void SelectingStarts() => SelectionOfAWindow.IsNowIn(this);
}
