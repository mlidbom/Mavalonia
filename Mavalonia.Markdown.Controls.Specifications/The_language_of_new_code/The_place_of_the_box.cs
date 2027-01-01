using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>The box is a window of its own, which can go beyond that of the editor, but not beyond the screen. An application can have it drawn inside its window instead: <see cref="In_an_application_that_draws_popups_inside_its_windows"/>.</summary>
public class The_place_of_the_box
{
   [XFOnUIThread] public void is_right_below_the_line_that_the_code_starts_on() => AfterAFence("a\n\n‸b c").Placement.Must().Satisfy(it => it.IsRightBelowTheLine && it.IsWindowOfItsOwn);
   [XFOnUIThread] public void is_right_below_the_line_also_where_that_is_outside_the_window() => AfterAFenceAtTheBottomOfTheWindow().Placement.Must().Satisfy(it => it.IsRightBelowTheLine && it.GoesBelowTheWindow);

   public class at_the_bottom_of_the_screen : The_place_of_the_box
   {
      static readonly PixelPoint NearTheBottomOfTheScreen = new(100, 1100);

      readonly EditorThatAsksForALanguage _editor = new("a\n\n‸");

      public at_the_bottom_of_the_screen()
      {
         _editor.Window.MoveTo(NearTheBottomOfTheScreen);
         _editor.Type("```");
      }

      [XFOnUIThread] public void is_right_above_the_line() => _editor.Placement.Must().Satisfy(it => it.IsRightAboveTheLine && it.HasTheListAboveWhatIsTypedIn);
      [XFOnUIThread] public void is_right_above_the_line_also_when_fewer_languages_are_listed() => _editor.Type("c#").Placement.Must().Satisfy(it => it.IsRightAboveTheLine);
   }
}
