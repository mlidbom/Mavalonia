using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_the_IDE_has_told_what_it_looks_like : EditorsOfASimulatedIde
{
   public When_the_IDE_has_told_what_it_looks_like() : base("one two") => Tell(new MessageFromIde.Appearance(IsDark: true, "#1E1F22", "#BCBEC4", 17));

   static Color ColourOf(IBrush? brush) => ((ISolidColorBrush)brush!).Color;

   [XFOnUIThread] public void the_editor_has_its_background() => ColourOf(((Panel)Editor.GetVisualParent()!).Background).Must().Be(Color.Parse("#1E1F22"));
   [XFOnUIThread] public void the_theme_is_as_dark() => Application.Current!.ActualThemeVariant.Must().Be(ThemeVariant.Dark);
   [XFOnUIThread] public void text_is_as_large() => Editor.FontSize.Must().Be(17.0);

   [XFOnUIThread] public void the_editor_goes_on_to_look_like_it_when_it_changes()
   {
      Tell(new MessageFromIde.Appearance(IsDark: false, "#FFFFFF", "#000000", 13));
      ColourOf(((Panel)Editor.GetVisualParent()!).Background).Must().Be(Colors.White);
      Editor.FontSize.Must().Be(13.0);
   }

   [XFOnUIThread] public void a_picture_of_it_is_there_to_look_at() => Window.RenderFrame().SaveForInspectionAs("editor-in-a-dark-ide");
}
