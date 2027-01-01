using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>The box is a window of its own, which can go beyond that of the editor, but not beyond the screen. An application can have it drawn inside its window instead.</summary>
public class The_place_of_the_box
{
   const double MostFromTheLine = 8;

   static readonly string AtTheBottomOfTheWindow = string.Join("\n\n", Enumerable.Repeat("a", 17)) + "\n\n‸";

   static Rect LineIn(EditorThatAsksForALanguage editor) => editor.Editor.CaretRectangle.Translate(editor.Window.PointOf(editor.Editor, default));

   static bool IsRightBelowTheLine(EditorThatAsksForALanguage editor) => editor.Bounds.Top - LineIn(editor).Bottom is >= 0 and < MostFromTheLine && Math.Abs(editor.Bounds.Left - LineIn(editor).Left) < 2;
   static bool IsRightAboveTheLine(EditorThatAsksForALanguage editor) => LineIn(editor).Top - editor.Bounds.Bottom is >= 0 and < MostFromTheLine && Math.Abs(editor.Bounds.Left - LineIn(editor).Left) < 2;

   ///<summary>So that what is typed in is beside the code.</summary>
   static bool HasTheListAboveWhatIsTypedIn(EditorThatAsksForALanguage editor) => editor.BoundsOf(editor.List).Bottom <= editor.BoundsOf(editor.TextBox).Top + 1;

   static bool IsInTheWindowOfTheEditor(EditorThatAsksForALanguage editor) => ReferenceEquals(TopLevel.GetTopLevel(editor.Box), TopLevel.GetTopLevel(editor.Editor));

   [XFOnUIThread] public void is_right_below_the_line_that_the_code_starts_on() => EditorThatAsksForALanguage.AfterAFence("a\n\n‸b c").Must().Satisfy(it => IsRightBelowTheLine(it) && !IsInTheWindowOfTheEditor(it));

   [XFOnUIThread] public void is_right_below_the_line_also_where_that_is_outside_the_window() =>
      EditorThatAsksForALanguage.AfterAFence(AtTheBottomOfTheWindow).Must().Satisfy(it => IsRightBelowTheLine(it) && it.Bounds.Bottom > it.Window.Size.Height);

   public class at_the_bottom_of_the_screen
   {
      static readonly PixelPoint NearTheBottomOfTheScreen = new(100, 1100);

      readonly EditorThatAsksForALanguage _editor = new("a\n\n‸");

      public at_the_bottom_of_the_screen()
      {
         _editor.Window.MoveTo(NearTheBottomOfTheScreen);
         _editor.Type("```");
      }

      [XFOnUIThread] public void is_right_above_the_line() => _editor.Must().Satisfy(it => IsRightAboveTheLine(it) && HasTheListAboveWhatIsTypedIn(it));
      [XFOnUIThread] public void is_right_above_the_line_also_when_fewer_languages_are_listed() => _editor.Type("c#").Must().Satisfy(it => IsRightAboveTheLine(it));
   }

   ///<summary>As one does with <see cref="Popup.ShouldUseOverlayLayer"/>, or with the option <c>OverlayPopups</c> of its platform.</summary>
   public class in_an_application_that_draws_popups_inside_its_windows
   {
      public in_an_application_that_draws_popups_inside_its_windows() =>
         Application.Current!.Styles.Add(new Style(it => it.OfType<Popup>()) { Setters = { new Setter(Popup.ShouldUseOverlayLayerProperty, true) } });

      [XFOnUIThread] public void is_right_below_the_line_that_the_code_starts_on() => EditorThatAsksForALanguage.AfterAFence("a\n\n‸b c").Must().Satisfy(it => IsRightBelowTheLine(it) && IsInTheWindowOfTheEditor(it));

      [XFOnUIThread] public void is_right_above_the_line_at_the_bottom_of_the_window() =>
         EditorThatAsksForALanguage.AfterAFence(AtTheBottomOfTheWindow).Must().Satisfy(it => IsRightAboveTheLine(it) && HasTheListAboveWhatIsTypedIn(it) && IsInTheWindowOfTheEditor(it));

      [XFOnUIThread] public void is_right_above_the_line_at_the_bottom_of_the_window_also_when_fewer_languages_are_listed() =>
         EditorThatAsksForALanguage.AfterAFence(AtTheBottomOfTheWindow).Type("c#").Must().Satisfy(it => IsRightAboveTheLine(it));

      [XFOnUIThread] public void gives_the_keyboard_back_to_the_code_as_it_closes() => EditorThatAsksForALanguage.AfterAFence().Type("cs").PressEnter().Type("x").Markdown.Must().Be("```csharp\nx‸\n```");

      [XFOnUIThread] public void gives_the_keyboard_back_to_the_code_as_something_is_clicked_that_does_not_take_it()
      {
         var editor = new EditorThatAsksForALanguage();
         var withoutTheKeyboard = new Border { Height = 30, Background = Brushes.Gray, [DockPanel.DockProperty] = Dock.Top };
         editor.Window.Content = new Panel(); // The editor can't be put in another panel before it's out of the window.
         editor.Window.Content = new DockPanel { Children = { withoutTheKeyboard, editor.Editor } };
         editor.Editor.FocusTheView();
         editor.Type("```").Window.ClickTheCenterOf(withoutTheKeyboard);
         (editor.IsAsking, editor.Type("x").Markdown).Must().Be((false, "```\nx‸\n```"));
      }
   }
}
