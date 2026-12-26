using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class How_it_looks
{
   static EditorThatAsksForALanguage Show(ThemeVariant theme, string typed = "", double fontSize = 14)
   {
      var editor = AfterAFence("A line of text before the code.\n\n‸", "zig", "Nim");
      TopLevel.GetTopLevel(editor.Editor)!.RequestedThemeVariant = theme;
      editor.Editor.FontSize = fontSize;
      return editor.Type(typed);
   }

   [XFOnUIThread] public void in_the_light_theme() => Show(ThemeVariant.Light).Window.RenderFrame().SaveForInspectionAs("The language box, light");
   [XFOnUIThread] public void in_the_dark_theme() => Show(ThemeVariant.Dark).Window.RenderFrame().SaveForInspectionAs("The language box, dark");
   [XFOnUIThread] public void with_a_language_typed_in_the_light_theme() => Show(ThemeVariant.Light, "cs").Window.RenderFrame().SaveForInspectionAs("The language box with cs typed, light");
   [XFOnUIThread] public void with_a_language_typed_in_the_dark_theme() => Show(ThemeVariant.Dark, "cs").Window.RenderFrame().SaveForInspectionAs("The language box with cs typed, dark");
   [XFOnUIThread] public void with_an_added_language_in_the_light_theme() => Show(ThemeVariant.Light, "i").Window.RenderFrame().SaveForInspectionAs("The language box with an added language, light");
   [XFOnUIThread] public void with_a_question_in_the_light_theme() => Show(ThemeVariant.Light, "kotlin").PressEnter().Window.RenderFrame().SaveForInspectionAs("The language box with a question, light");
   [XFOnUIThread] public void with_a_question_in_the_dark_theme() => Show(ThemeVariant.Dark, "kotlin").PressEnter().Window.RenderFrame().SaveForInspectionAs("The language box with a question, dark");
   [XFOnUIThread] public void with_what_can_not_be_a_language() => Show(ThemeVariant.Light, "my lang").PressEnter().Window.RenderFrame().SaveForInspectionAs("The language box with what can't be a language, light");

   [XFOnUIThread] public void suits_the_theme() => BackgroundIn(ThemeVariant.Dark).Must().NotBe(BackgroundIn(ThemeVariant.Light));

   static string BackgroundIn(ThemeVariant theme) => ((ISolidColorBrush)((Border)Show(theme).Box.Content!).Background!).Color.ToString();

   [XFOnUIThread] public void is_as_large_as_the_font_of_the_editor_says()
   {
      var width = Show(ThemeVariant.Light, "c").Bounds.Width;
      var large = Show(ThemeVariant.Light, "c", fontSize: 28);
      large.Window.RenderFrame().SaveForInspectionAs("The language box in a large font, light");
      (large.TextBox.FontSize, large.Bounds.Width).Must().Be((28d, 2 * width));
   }
}
