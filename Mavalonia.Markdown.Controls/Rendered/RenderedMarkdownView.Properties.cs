using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Rendered.CodeColours;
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
   public static readonly StyledProperty<Thickness> PaddingProperty = Decorator.PaddingProperty.AddOwner<RenderedMarkdownView>();

   static readonly AvaloniaProperty[] PropertiesThatTheLayoutDependsOn = [FontFamilyProperty, FontSizeProperty, ForegroundProperty, MonospaceFontFamilyProperty, HeadingFontSizesProperty, FaintForegroundProperty, LinkForegroundProperty, CodeBackgroundProperty, LineBrushProperty, SelectionBrushProperty, PaddingProperty];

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

   private protected MarkdownAppearance Appearance =>
      new(FontFamily,
          MonospaceFontFamily,
          FontSize,
          HeadingFontSizes,
          Foreground ?? FromTheTheme("TextControlForeground", Brushes.Black),
          FaintForeground ?? FromTheTheme("TextControlPlaceholderForeground", Brushes.Gray),
          EffectiveLinkForeground,
          CodeBackground,
          LineBrush,
          SelectionBrush,
          IsDark,
          SpaceForCodeBlockButtons,
          ColoursOf,
          ImageOf);

   ColouredCode? ColoursOf(CodeBlock block) => ColoursCode ? ColoursOfCode.OfTheApplication.Of(block, IsDark, whenKnown: InvalidateVisual) : null;

   ///<summary>Null when there is none to show, or not yet.</summary>
   private protected virtual IImage? ImageOf(InlineImage image) => null;

   private protected virtual double SpaceForCodeBlockButtons => 0;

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
