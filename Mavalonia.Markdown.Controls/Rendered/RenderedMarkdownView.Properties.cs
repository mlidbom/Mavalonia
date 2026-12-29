using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using JetBrains.Annotations;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Rendered.CodeColours;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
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
   public static readonly StyledProperty<Thickness> PaddingProperty = Decorator.PaddingProperty.AddOwner<RenderedMarkdownView>();

   static readonly AvaloniaProperty[] PropertiesThatTheLayoutDependsOn = [FontFamilyProperty, FontSizeProperty, ForegroundProperty, MonospaceFontFamilyProperty, HeadingFontSizesProperty, MaxLineLengthProperty, FaintForegroundProperty, LinkForegroundProperty, CodeBackgroundProperty, LineBrushProperty, SelectionBrushProperty, PaddingProperty];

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
          SpaceForCodeBlockButtons,
          WidthOfTheButtonsOf,
          ColoursOf,
          ImageOf,
          DrawnDiagrams.OfTheApplication.Of,
          ShowOtherDiagrams,
          ShownBelow);

   ColouredCode? ColoursOf(CodeBlock block) => ColoursCode ? ColoursOfCode.OfTheApplication.Of(block, IsDark, whenKnown: InvalidateVisual) : null;

   ///<summary>Null when there is none to show, or not yet.</summary>
   IImage? ImageOf(InlineImage image) => _images?.Of(image);

   ///<summary>What to show below <paramref name="block"/> that isn't of the markdown, the uppermost last: see <see cref="Layouts.BlockLayout.Below"/>.</summary>
   private protected abstract IReadOnlyList<RenderedBlock> ShownBelow(RenderedBlock block);

   ///<summary>Whether a person can edit a diagram in a window of its own, by a link in the caption of the diagram.</summary>
   private protected virtual bool CanEditDiagrams => false;

   ///<summary>The room that the buttons of code need above it. 0 in a view that has none.</summary>
   private protected virtual double SpaceForCodeBlockButtons => 0;

   ///<summary>The width that the buttons of <paramref name="block"/> need. 0 in a view that has none.</summary>
   private protected virtual double WidthOfTheButtonsOf(CodeBlock block) => 0;

   private protected bool IsDark => IsMadeFromTheDark(ActualThemeVariant);

   ///<summary>There is no theme while the view isn't in a window.</summary>
   static bool IsMadeFromTheDark(ThemeVariant? theme) => theme is not null && (theme == ThemeVariant.Dark || IsMadeFromTheDark(theme.InheritVariant));

   IBrush FromTheTheme(string key, IBrush otherwise) => this.TryFindResource(key, ActualThemeVariant, out var found)
                                                           ? found switch
                                                           {
                                                              IBrush brush => brush,
                                                              Color color => new ImmutableSolidColorBrush(color),
                                                              _ => otherwise
                                                           }
                                                           : otherwise;
}
