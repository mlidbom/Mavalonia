using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

public class How_it_looks
{
   const string Markdown = "# Two of them\n\nThe text has one **two** in bold, `two` in code, and [two](https://example.org) in a link.\n\n> And two in a quote.";

   static (FindBar Bar, HeadlessWindow Window) Open(ThemeVariant theme, bool showsSource = false, double width = double.NaN, Styles? styles = null)
   {
      var editor = new MarkdownEditor { Document = new TextDocument(Markdown), Padding = new(12, 10), ShowsSource = showsSource };
      var bar = new FindBar { Editor = editor, [DockPanel.DockProperty] = Dock.Top };
      var all = new DockPanel { Width = width, Children = { bar, editor } };
      if(styles is not null) all.Styles.Add(styles);
      var window = new HeadlessWindow(all, theme);
      editor.Selection = new(0, 0);
      bar.Open();
      window.Type("two");
      return (bar, window);
   }

   static RenderedFrame Show(ThemeVariant theme, bool showsSource = false, double width = double.NaN) => Open(theme, showsSource, width).Window.RenderFrame();

   [XFOnUIThread] public void in_the_light_theme() => Show(ThemeVariant.Light).SaveForInspectionAs("The find bar, light");
   [XFOnUIThread] public void in_the_dark_theme() => Show(ThemeVariant.Dark).SaveForInspectionAs("The find bar, dark");
   [XFOnUIThread] public void in_the_light_theme_with_the_source() => Show(ThemeVariant.Light, showsSource: true).SaveForInspectionAs("The find bar with the source, light");
   [XFOnUIThread] public void in_the_dark_theme_with_the_source() => Show(ThemeVariant.Dark, showsSource: true).SaveForInspectionAs("The find bar with the source, dark");
   [XFOnUIThread] public void in_a_narrow_window() => Show(ThemeVariant.Light, width: 230).SaveForInspectionAs("The find bar, narrow");

   [XFOnUIThread] public void suits_the_theme() => LooksIn(ThemeVariant.Dark).Must().NotBe(LooksIn(ThemeVariant.Light));

   [XFOnUIThread] public void suits_the_theme_when_that_changes_while_it_is_open()
   {
      var (bar, window) = Open(ThemeVariant.Light);
      TopLevel.GetTopLevel(bar)!.RequestedThemeVariant = ThemeVariant.Dark;
      HeadlessWindow.DoWhatIsPending();
      LooksOf(bar).Must().Be(LooksIn(ThemeVariant.Dark));
      window.RenderFrame().PixelsThatDifferFrom(Show(ThemeVariant.Dark), AreaBelow(bar)).Must().Satisfy(it => it.All(pixels => pixels == 0));
   }

   ///<summary>Where a frame shows the editor.</summary>
   static PixelRect AreaBelow(FindBar bar) => new(0, (int)Math.Ceiling(bar.Bounds.Bottom), 800, 300);

   [XFOnUIThread] public void is_as_the_styles_of_the_application_say()
   {
      var style = new Style(it => it.OfType<FindBar>()) { Setters = { new Setter(FindBar.MatchBrushProperty, Brushes.Aqua), new Setter(TemplatedControl.BackgroundProperty, Brushes.Pink) } };
      var bar = Open(ThemeVariant.Light, styles: [style]).Bar;
      new[] { bar.MatchBrush, bar.Background }.Must().SequenceEqual([Brushes.Aqua, Brushes.Pink]);
   }

   static string LooksIn(ThemeVariant theme) => LooksOf(Open(theme).Bar);
   static string LooksOf(FindBar bar) => $"{bar.Background} {bar.BorderBrush} {bar.MatchBrush}";
}
