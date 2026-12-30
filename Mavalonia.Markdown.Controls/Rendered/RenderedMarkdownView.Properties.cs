using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using JetBrains.Annotations;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Rendered.CodeColours;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

partial class RenderedMarkdownView
{
   [PublicAPI]
   public static readonly StyledProperty<FontFamily> FontFamilyProperty = TextElement.FontFamilyProperty.AddOwner<RenderedMarkdownView>();
   [PublicAPI]
   public static readonly StyledProperty<double> FontSizeProperty = TextElement.FontSizeProperty.AddOwner<RenderedMarkdownView>();
   public static readonly StyledProperty<IBrush?> ForegroundProperty = TextElement.ForegroundProperty.AddOwner<RenderedMarkdownView>();
   public static readonly StyledProperty<FontFamily> MonospaceFontFamilyProperty = AvaloniaProperty.Register<RenderedMarkdownView, FontFamily>(nameof(MonospaceFontFamily), new FontFamily("Cascadia Mono, Consolas, Menlo, monospace"));
   [PublicAPI]
   public static readonly StyledProperty<IReadOnlyList<double>?> HeadingFontSizesProperty = AvaloniaProperty.Register<RenderedMarkdownView, IReadOnlyList<double>?>(nameof(HeadingFontSizes));
   public static readonly StyledProperty<int?> MaxLineLengthProperty = AvaloniaProperty.Register<RenderedMarkdownView, int?>(nameof(MaxLineLength), validate: it => it is null or > 0);
   [PublicAPI]
   public static readonly StyledProperty<IBrush?> FaintForegroundProperty = AvaloniaProperty.Register<RenderedMarkdownView, IBrush?>(nameof(FaintForeground));
   [PublicAPI]
   public static readonly StyledProperty<IBrush?> LinkForegroundProperty = AvaloniaProperty.Register<RenderedMarkdownView, IBrush?>(nameof(LinkForeground));
   [PublicAPI]
   public static readonly StyledProperty<IBrush> CodeBackgroundProperty = AvaloniaProperty.Register<RenderedMarkdownView, IBrush>(nameof(CodeBackground), new ImmutableSolidColorBrush(Colors.Gray, 0.15));
   [PublicAPI]
   public static readonly StyledProperty<IBrush> LineBrushProperty = AvaloniaProperty.Register<RenderedMarkdownView, IBrush>(nameof(LineBrush), new ImmutableSolidColorBrush(Colors.Gray, 0.5));
   [PublicAPI]
   public static readonly StyledProperty<IBrush> SelectionBrushProperty = AvaloniaProperty.Register<RenderedMarkdownView, IBrush>(nameof(SelectionBrush), new ImmutableSolidColorBrush(Colors.DodgerBlue, 0.4));
   [PublicAPI]
   public static readonly StyledProperty<bool> ColoursCodeProperty = AvaloniaProperty.Register<RenderedMarkdownView, bool>(nameof(ColoursCode), true);
   public static readonly StyledProperty<ICodeFiles?> CodeFilesProperty = AvaloniaProperty.Register<RenderedMarkdownView, ICodeFiles?>(nameof(CodeFiles));
   public static readonly StyledProperty<Func<string, Task<IImage?>>?> LoadImageProperty = AvaloniaProperty.Register<RenderedMarkdownView, Func<string, Task<IImage?>>?>(nameof(LoadImage));
   public static readonly StyledProperty<Func<LinkToDraw, LinkDrawing?>?> DrawLinkProperty = AvaloniaProperty.Register<RenderedMarkdownView, Func<LinkToDraw, LinkDrawing?>?>(nameof(DrawLink));
   public static readonly StyledProperty<DiffLayout> DiffLayoutProperty = AvaloniaProperty.Register<RenderedMarkdownView, DiffLayout>(nameof(DiffLayout), DiffLayout.SideBySide);
   public static readonly StyledProperty<int?> MaxDiffLinesProperty = AvaloniaProperty.Register<RenderedMarkdownView, int?>(nameof(MaxDiffLines), 25, validate: it => it is null or > 0);
   public static readonly StyledProperty<Func<Window, Task>?> ShowCodeWindowProperty = AvaloniaProperty.Register<RenderedMarkdownView, Func<Window, Task>?>(nameof(ShowCodeWindow));
   public static readonly StyledProperty<Func<CodeBlock, CodeWindow>?> CreateCodeWindowProperty = AvaloniaProperty.Register<RenderedMarkdownView, Func<CodeBlock, CodeWindow>?>(nameof(CreateCodeWindow));
   public static readonly StyledProperty<Thickness> PaddingProperty = Decorator.PaddingProperty.AddOwner<RenderedMarkdownView>();

   static readonly AvaloniaProperty[] PropertiesThatTheLayoutDependsOn = [FontFamilyProperty, FontSizeProperty, ForegroundProperty, MonospaceFontFamilyProperty, HeadingFontSizesProperty, MaxLineLengthProperty, FaintForegroundProperty, LinkForegroundProperty, CodeBackgroundProperty, LineBrushProperty, SelectionBrushProperty, PaddingProperty];

   ///<summary>Those that a <see cref="LinkToDraw"/> depends on.</summary>
   static readonly AvaloniaProperty[] PropertiesThatLinksAreDrawnBy = [FontSizeProperty, HeadingFontSizesProperty];

   [PublicAPI]
   public FontFamily FontFamily { get => GetValue(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }
   public double FontSize { get => GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
   [PublicAPI]
   public IBrush? Foreground { get => GetValue(ForegroundProperty); set => SetValue(ForegroundProperty, value); }

   ///<summary>The font of code.</summary>
   public FontFamily MonospaceFontFamily { get => GetValue(MonospaceFontFamilyProperty); set => SetValue(MonospaceFontFamilyProperty, value); }

   ///<summary>The font sizes of headings, from the first level on. Levels that it has none for get the last. Null for sizes in proportion to <see cref="FontSize"/>.</summary>
   [PublicAPI]
   public IReadOnlyList<double>? HeadingFontSizes { get => GetValue(HeadingFontSizesProperty); set => SetValue(HeadingFontSizesProperty, value); }

   ///<summary>
   /// About how many characters long a line of text may be, however wide the control is: long lines are hard to read, since the eye loses its way back to where the next one starts.<br/>
   /// 50 to 80 is what is usually advised. Null, as it is unless it's set, for lines as long as the control is wide.
   ///</summary>
   ///<remarks>
   /// The lines are as wide as that many characters of typical text in <see cref="FontFamily"/> and <see cref="FontSize"/>, those of headings too.<br/>
   /// So are those in lists and quotes, however deep: they end as much further to the right as they start, but never past where the control ends.<br/>
   /// In a table, each column may be as wide as that. Code, images, and tables as a whole may be as wide as the control.
   ///</remarks>
   public int? MaxLineLength { get => GetValue(MaxLineLengthProperty); set => SetValue(MaxLineLengthProperty, value); }

   ///<summary>What bullets, numbers and markdown shown as source are drawn with. Null for what the theme has.</summary>
   public IBrush? FaintForeground { get => GetValue(FaintForegroundProperty); set => SetValue(FaintForegroundProperty, value); }

   ///<summary>What links are drawn with. Null for what the theme has.</summary>
   public IBrush? LinkForeground { get => GetValue(LinkForegroundProperty); set => SetValue(LinkForegroundProperty, value); }

   public IBrush CodeBackground { get => GetValue(CodeBackgroundProperty); set => SetValue(CodeBackgroundProperty, value); }

   ///<summary>What the lines of tables, the bars of quotes and thematic breaks are drawn with.</summary>
   public IBrush LineBrush { get => GetValue(LineBrushProperty); set => SetValue(LineBrushProperty, value); }

   public IBrush SelectionBrush { get => GetValue(SelectionBrushProperty); set => SetValue(SelectionBrushProperty, value); }

   ///<summary>Whether code in a language that is known is drawn in the colours that it has in VS Code.</summary>
   public bool ColoursCode { get => GetValue(ColoursCodeProperty); set => SetValue(ColoursCodeProperty, value); }

   ///<summary>
   /// The files that a line such as <c>[!code-csharp[](file.cs#region)]</c> includes code from, as in documentation written for docfx: a <see cref="LocalCodeFiles"/> for the markdown in a file.<br/>
   /// Null, as it is unless it's set, for none, so that such a line is text as any other.
   ///</summary>
   ///<remarks>
   /// The code is shown in a box as code in the markdown is, as soon as it's loaded, and anew when the files change. Where there is no such file, or it has no such region, the box says so.<br/>
   /// Ctrl and a click on the code raise <see cref="MarkdownView.LinkClickedEvent"/>, with the file and the lines in it as the target, such as <c>file.cs#L12-L16</c>.
   ///</remarks>
   public ICodeFiles? CodeFiles { get => GetValue(CodeFilesProperty); set => SetValue(CodeFilesProperty, value); }

   ///<summary>Loads the image that the markdown says is at a place, or returns null when there is none to show. Null, as it is unless it's set, to load none.</summary>
   ///<remarks>
   /// Until an image is loaded, and when there is none to show, a <see cref="MarkdownView"/> shows its description, and a <see cref="MarkdownEditor"/> its markup: see <see cref="MarkdownEditor.LoadImage"/>.<br/>
   /// What an AI writes can hold an image whose address carries what it knows to somebody else, who gets it as soon as the image is loaded. So load only what can't do that, such as files, or images from places that are known.<br/>
   /// An exception in it surfaces on the dispatcher.<br/>
   /// The view never disposes an image it loads: each stays its loader's to dispose, once no view shows it any more.
   /// </remarks>
   public Func<string, Task<IImage?>>? LoadImage { get => GetValue(LoadImageProperty); set => SetValue(LoadImageProperty, value); }

   ///<summary>Gives what is drawn in place of the text of a link that is written in the markdown, such as a chip, or null for a link that is shown as its text. Null, as it is unless it's set, to draw none.</summary>
   ///<remarks>
   /// The markdown stays as it is, as do <see cref="MarkdownView.PlainText"/> and what is copied. A click on what is drawn is a click on the link: see <see cref="MarkdownView.LinkClicked"/>.<br/>
   /// It's asked once for each <see cref="LinkToDraw"/>, and again after <see cref="RedrawLinks"/>, when the theme changes, and when it's set to another. It's asked while the view is in a window, on the UI thread, before the view is laid out.<br/>
   /// Whether a link is drawn may depend on nothing but where it leads: when it returns null for one link, no link in the text with the same <see cref="LinkToDraw.Target"/> is drawn.<br/>
   /// A link with an image or another link in its text is never drawn, nor is one without text.
   ///</remarks>
   public Func<LinkToDraw, LinkDrawing?>? DrawLink { get => GetValue(DrawLinkProperty); set => SetValue(DrawLinkProperty, value); }

   ///<summary>How code in the language <c>diff</c> is shown, when it says that something was removed or added.</summary>
   ///<remarks>A person changes it with a switch at a diff: in a <see cref="MarkdownView"/> this property, and in a <see cref="MarkdownEditor"/> only the layout of that diff.</remarks>
   public DiffLayout DiffLayout { get => GetValue(DiffLayoutProperty); set => SetValue(DiffLayoutProperty, value); }

   ///<summary>As many lines as a diff that is shown side by side is high at most. One with more is scrolled. Null for all of its lines, however many they are.</summary>
   public int? MaxDiffLines { get => GetValue(MaxDiffLinesProperty); set => SetValue(MaxDiffLinesProperty, value); }

   ///<summary>
   /// Shows the window that a person reads code in by itself, which the Open button at the code opens, and a click on a diagram that is drawn smaller than it is. What it returns ends once the window is closed.<br/>
   /// Null, as it is unless it's set, to show it as a window that a person can put behind the one that the view is in, and that is closed with that.<br/>
   /// In something else than a <see cref="Window"/>, such as a window of another program, code can't be opened then, and has no Open button.
   ///</summary>
   ///<remarks>
   /// It's for the application to have the window as large as a person left the last one: set its <see cref="Layoutable.Width"/> and <see cref="Layoutable.Height"/> before showing it, and store them as it's closed.<br/>
   /// The window has the icon of the one that the view is in, and the theme of the view.
   ///</remarks>
   public Func<Window, Task>? ShowCodeWindow { get => GetValue(ShowCodeWindowProperty); set => SetValue(ShowCodeWindowProperty, value); }

   ///<summary>
   /// Creates the window that a person reads a block of code in by itself: such as one of the application's own, which has more than the code in it, or shows that in a view of the application's.<br/>
   /// Null, as it is unless it's set, for a <see cref="CodeWindow"/> that shows the code as this view does, with the links that the application has over it here.
   ///</summary>
   ///<remarks>It's given the block as the markdown has it, before any link labels. A click on a link in the window is one in this view, unless the window handles it: see <see cref="MarkdownView.LinkClicked"/>.</remarks>
   public Func<CodeBlock, CodeWindow>? CreateCodeWindow { get => GetValue(CreateCodeWindowProperty); set => SetValue(CreateCodeWindowProperty, value); }

   ///<summary>Whether the view shows the code of a <see cref="CodeWindow"/>. There, no line of it wraps, a diff that is side by side is as high as there's room for, and the code can't be opened once more.</summary>
   internal bool IsInCodeWindow { get; set; }

   ///<summary>Whether the view is in a window, whose theme gives it its looks. It's in none while the tab of an IDE that it's in is hidden, though a window that is opened from it may still be there.</summary>
   ///<remarks>As it's taken out of one, it has no variant of the theme first, and is still in the tree then. As it's put in one, it has the variant first, and none of the theme's resources before it's in the tree.</remarks>
   // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract : Avalonia doesn't say that it can be null.
   internal bool HasTheme => ((ILogical)this).IsAttachedToLogicalTree && ActualThemeVariant is not null;

   public Thickness Padding { get => GetValue(PaddingProperty); set => SetValue(PaddingProperty, value); }

   ///<summary>What links are drawn with: <see cref="LinkForeground"/>, or else what the theme has.</summary>
   internal IBrush EffectiveLinkForeground => LinkForeground ?? FromTheTheme(IsDark ? "SystemAccentColorLight2" : "SystemAccentColor", Brushes.RoyalBlue);

   ///<summary>Has <paramref name="react"/> done each time <see cref="EffectiveLinkForeground"/> may be another than it was: when <see cref="LinkForeground"/>, the theme or a resource is another.</summary>
   internal void WhenEffectiveLinkForegroundMayHaveChanged(Action react)
   {
      PropertyChanged += (_, change) =>
      {
         if(change.Property == LinkForegroundProperty) react();
      };
      ActualThemeVariantChanged += (_, _) => react();
      ResourcesChanged += (_, _) => react();
   }

   ///<summary>Made anew each time, of what the view and the theme have now.</summary>
   internal MarkdownAppearance Appearance =>
      new(FontFamily,
          MonospaceFontFamily,
          FontSize,
          HeadingFontSizes,
          MaxLineLength,
          Foreground ?? FromTheTheme("TextControlForeground", Brushes.Black),
          FaintForeground ?? FromTheTheme("TextControlPlaceholderForeground", Brushes.Gray),
          EffectiveLinkForeground,
          CodeBackground,
          LineBrush,
          SelectionBrush,
          IsDark,
          CanEditDiagrams,
          CanOpenDiagramsFromCaptions,
          RecognizesDiffs,
          CodeSheet,
          SpaceForCodeBlockButtons,
          WidthOfTheButtonsOf,
          ColoursOf,
          ImageOf,
          DrawingOf,
          DrawnDiagrams.OfTheApplication.Of,
          ShowOtherDiagrams,
          _diffViews.MeasureRoom,
          ShownBelow);

   ColouredCode? ColoursOf(CodeBlock block) => ColoursCode ? ColoursOfCode.OfTheApplication.Of(block, IsDark, whenKnown: InvalidateVisual) : null;

   ///<summary>Null when there is none to show, or not yet.</summary>
   IImage? ImageOf(InlineImage image) => _images?.Of(image);

   ///<summary>Null when the application doesn't draw it.</summary>
   LinkDrawing? DrawingOf(LinkToDraw link) => _linkDrawings?.Of(link);

   ///<summary>What to show below <paramref name="block"/> that isn't of the markdown, the uppermost last: see <see cref="Layouts.BlockLayout.Below"/>.</summary>
   private protected abstract IReadOnlyList<RenderedBlock> ShownBelow(RenderedBlock block);

   ///<summary>Whether a person can edit a diagram in a window of its own, by a link in the caption of the diagram.</summary>
   private protected virtual bool CanEditDiagrams => false;

   ///<summary>Whether a person can open a diagram in a window of its own by a link in the caption of the diagram, rather than by a button.</summary>
   private protected virtual bool CanOpenDiagramsFromCaptions => false;

   ///<summary>Whether diffs are shown in the <see cref="DiffLayout"/>, which a person can switch, with their changed lines in red and green. Otherwise, they're shown as any other code is.</summary>
   private protected virtual bool RecognizesDiffs => true;

   ///<summary>How the markdown is laid out when it's a sheet of code. Null when it's any other.</summary>
   private protected virtual CodeSheetLayout? CodeSheet => null;

   ///<summary>The room that the buttons of code need above it. 0 in a view that has none.</summary>
   private protected virtual double SpaceForCodeBlockButtons => 0;

   ///<summary>The width that the buttons of <paramref name="block"/> need. 0 in a view that has none.</summary>
   private protected virtual double WidthOfTheButtonsOf(CodeBlock block) => 0;

   private protected bool IsDark => ActualThemeVariant.IsDark;

   IBrush FromTheTheme(string key, IBrush otherwise) => this.TryFindResource(key, ActualThemeVariant, out var found)
                                                           ? found switch
                                                           {
                                                              IBrush brush => brush,
                                                              Color color => new ImmutableSolidColorBrush(color),
                                                              _ => otherwise
                                                           }
                                                           : otherwise;
}
