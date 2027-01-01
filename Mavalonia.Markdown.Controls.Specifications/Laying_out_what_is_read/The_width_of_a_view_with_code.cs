using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Laying_out_what_is_read;

///<summary>
/// A <see cref="MarkdownView"/> with code that is narrower than Copy and Open, in a view that is as wide as it asks to be, such as in the bubble of a message in a chat.<br/>
/// The view keeps room for the buttons while they're hidden too, so that the bubble doesn't grow and shrink as the pointer comes and goes.
///</summary>
public class The_width_of_a_view_with_code
{
   const string Message = "Here it is:\n\n```csharp\nvar line = 5;\nreader.GoTo(line);\n```\n\nThat's all.";
   const string CodeWithoutALanguage = "```\nx\n```";
   const string CodeInAList = "- a\n  - b\n\n    ```csharp\n    x\n    ```";

   static ViewInAWindow Show(string markdown, bool canOpen = true)
   {
      var view = canOpen ? new ViewInAWindow(markdown) : ViewInAWindow.OfAnotherProgram(markdown);
      view.View.HorizontalAlignment = HorizontalAlignment.Left;
      view.Window.RenderFrame();
      return view;
   }

   static double WidthOf(ViewInAWindow view)
   {
      view.Window.RenderFrame();
      return view.View.Bounds.Width;
   }

   static double WidthWithThePointerOver(string code, ViewInAWindow view)
   {
      view.Window.MoveThePointerTo(view.CenterOf(code));
      return WidthOf(view);
   }

   static List<Button> ButtonsIn(ViewInAWindow view) => [..view.View.GetVisualDescendants().OfType<Button>().Where(it => it.IsEffectivelyVisible)];
   static double RightOf(Button button, ViewInAWindow view) => button.TranslatePoint(new Point(button.Bounds.Width, 0), view.View)!.Value.X;

   static void MustBeTheSameWithThePointerOver(string code, ViewInAWindow view)
   {
      var without = WidthOf(view);
      WidthWithThePointerOver(code, view).Must().Be(without);
      ButtonsIn(view).Must().Satisfy(it => it.Count > 0 && it.All(button => RightOf(button, view) <= without));
   }

   [XFOnUIThread] public void is_the_same_with_the_pointer_over_the_code_as_without() => MustBeTheSameWithThePointerOver("reader", Show(Message));
   [XFOnUIThread] public void is_the_same_with_the_pointer_over_code_in_a_list_as_without() => MustBeTheSameWithThePointerOver("x", Show(CodeInAList));
   [XFOnUIThread] public void is_the_same_with_the_pointer_over_the_code_as_without_where_no_window_can_be_shown() => MustBeTheSameWithThePointerOver("x", Show("```csharp\nx\n```", canOpen: false));
   [XFOnUIThread] public void is_the_same_with_the_pointer_over_the_code_as_without_when_it_has_no_language() => MustBeTheSameWithThePointerOver("x", Show(CodeWithoutALanguage));

   [XFOnUIThread] public void is_the_same_with_the_pointer_over_either_of_two_blocks_whose_languages_are_of_different_lengths()
   {
      var view = Show("```c\nfirst\n```\n\n```javascript\nother\n```");
      MustBeTheSameWithThePointerOver("first", view);
      MustBeTheSameWithThePointerOver("other", view);
   }

   [XFOnUIThread] public void is_the_same_again_once_the_pointer_is_elsewhere()
   {
      var view = Show(Message);
      var before = WidthOf(view);
      WidthWithThePointerOver("reader", view);
      view.Window.MoveThePointerTo(new Point(700, 500));
      ButtonsIn(view).Must().BeEmpty();
      WidthOf(view).Must().Be(before);
   }

   [XFOnUIThread] public void is_the_same_while_the_button_says_that_the_code_is_copied()
   {
      var view = Show(CodeWithoutALanguage, canOpen: false);
      var before = WidthOf(view);
      WidthWithThePointerOver("x", view);
      IDesktop.Current.Mouse.Click(ButtonsIn(view).Single());

      var after = WidthOf(view);
      ButtonsIn(view).Single().Must().Satisfy(it => it.Content as string == "Copied" && RightOf(it, view) <= after);
      after.Must().Be(before);
   }

   [XFOnUIThread] public void has_room_for_the_buttons_once_the_application_shows_windows()
   {
      var view = Show(CodeWithoutALanguage, canOpen: false);
      var before = WidthOf(view);
      view.View.ShowCodeWindow = _ => Task.CompletedTask;
      WidthOf(view).Must().BeGreaterThan(before);
      MustBeTheSameWithThePointerOver("x", view);
   }

   [XFOnUIThread] public void has_no_room_for_open_once_the_application_shows_no_windows_any_more()
   {
      var view = Show(CodeWithoutALanguage, canOpen: false);
      var before = WidthOf(view);
      view.View.ShowCodeWindow = _ => Task.CompletedTask;
      view.Window.RenderFrame();
      view.View.ShowCodeWindow = null;
      WidthOf(view).Must().Be(before);
   }

   [XFOnUIThread] public void has_room_for_the_language_that_the_code_has_once_that_is_another()
   {
      var view = Show("```c\nx\n```");
      view.View.Markdown = "```javascript\nx\n```";
      WidthOf(view).Must().Be(WidthOf(Show("```javascript\nx\n```")));
   }

   [XFOnUIThread] public void has_room_for_larger_buttons_once_the_text_is_larger()
   {
      var view = Show("```csharp\nx\n```");
      view.View.FontSize = 28;
      MustBeTheSameWithThePointerOver("x", view);
   }

   [XFOnUIThread] public void has_room_for_larger_buttons_once_a_style_makes_them_so()
   {
      var view = Show("```csharp\nx\n```");
      view.View.Styles.Add(new Style(it => it.OfType<Button>()) { Setters = { new Setter(Layoutable.MinWidthProperty, 150d) } });
      WidthOf(view).Must().BeGreaterThan(300);
      MustBeTheSameWithThePointerOver("x", view);
   }

   [XFOnUIThread] public void is_no_more_than_the_view_is_offered()
   {
      var view = Show(Message);
      view.ScrollViewer.Width = 100;
      WidthOf(view).Must().Be(100.0);
      WidthWithThePointerOver("reader", view).Must().Be(100.0);
   }

   [XFOnUIThread] public void has_no_room_for_buttons_once_the_code_is_gone()
   {
      var view = Show(Message);
      view.View.Markdown = "a";
      WidthOf(view).Must().Be(WidthOf(Show("a")));
   }

   ///<summary>The room for the buttons above the code is kept as that to the right of it is.</summary>
   [XFOnUIThread] public void is_kept_without_the_code_moving_as_the_pointer_comes_once_the_text_is_larger()
   {
      var view = Show("```csharp\nx\n```");
      view.View.FontSize = 28;
      WidthOf(view);
      var before = view.BoundsOf("x");
      MustBeTheSameWithThePointerOver("x", view);
      view.BoundsOf("x").Must().Be(before);
   }
}
