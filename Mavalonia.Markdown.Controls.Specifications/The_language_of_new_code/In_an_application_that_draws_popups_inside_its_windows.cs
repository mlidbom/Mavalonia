using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Testalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>As one does with <see cref="Popup.ShouldUseOverlayLayer"/>, or with the option <c>OverlayPopups</c> of its platform.</summary>
public class In_an_application_that_draws_popups_inside_its_windows
{
   public In_an_application_that_draws_popups_inside_its_windows() =>
      Application.Current!.Styles.Add(new Style(it => it.OfType<Popup>()) { Setters = { new Setter(Popup.ShouldUseOverlayLayerProperty, true) } });

   [XFOnUIThread] public void the_box_is_right_below_the_line_that_the_code_starts_on() => AfterAFence("a\n\n‸b c").Placement.Must().Satisfy(it => it.IsRightBelowTheLine && !it.IsWindowOfItsOwn);

   [XFOnUIThread] public void the_box_is_right_above_the_line_at_the_bottom_of_the_window() =>
      AfterAFenceAtTheBottomOfTheWindow().Placement.Must().Satisfy(it => it.IsRightAboveTheLine && it.HasTheListAboveWhatIsTypedIn && !it.IsWindowOfItsOwn);

   [XFOnUIThread] public void the_box_is_right_above_the_line_at_the_bottom_of_the_window_also_when_fewer_languages_are_listed() =>
      AfterAFenceAtTheBottomOfTheWindow().Type("c#").Placement.Must().Satisfy(it => it.IsRightAboveTheLine);

   [XFOnUIThread] public void the_box_gives_the_keyboard_back_to_the_code_as_it_closes() => AfterAFence().Type("cs").PressEnter().Type("x").Markdown.Must().Be("```csharp\nx‸\n```");

   [XFOnUIThread] public void the_box_gives_the_keyboard_back_to_the_code_as_something_is_clicked_that_does_not_take_it()
   {
      var withoutTheKeyboard = new Border { Height = 30, Background = Brushes.Gray, [DockPanel.DockProperty] = Dock.Top };
      var editor = new EditorThatAsksForALanguage().PutIn(new DockPanel { Children = { withoutTheKeyboard } }).Type("```");
      IDesktop.Current.Mouse.Click(withoutTheKeyboard);
      (editor.IsAsking, editor.Type("x").Markdown).Must().Be((false, "```\nx‸\n```"));
   }
}
