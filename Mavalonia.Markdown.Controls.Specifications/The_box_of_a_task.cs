using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public static class The_box_of_a_task
{
   ///<summary>In a <see cref="MarkdownEditor"/>, with the text of the task <c>b</c> or <c>c</c> after it.</summary>
   public class In_the_rendered_view
   {
      readonly EditorInAWindow _editor = new("a‸\n\n- [ ] b\n- [x] c");

      ///<summary>In the middle of the box before <paramref name="text"/>.</summary>
      Point BoxBefore(string text) => _editor.BoundsOf(text)[0] is var bounds ? new Point(bounds.Left - 10, bounds.Center.Y) : default;

      [XFOnUIThread] public void ticks_it_when_it_is_clicked()
      {
         _editor.Window.Click(BoxBefore("b"));
         _editor.Markdown.Must().Be("a‸\n\n- [x] b\n- [x] c");
      }

      [XFOnUIThread] public void takes_the_tick_away_when_it_is_clicked_and_ticked()
      {
         _editor.Window.Click(BoxBefore("c"));
         _editor.Markdown.Must().Be("a‸\n\n- [ ] b\n- [ ] c");
      }

      [XFOnUIThread] public void is_as_before_when_it_is_clicked_twice()
      {
         _editor.Window.Click(BoxBefore("b"));
         _editor.Window.Click(BoxBefore("b"));
         _editor.Markdown.Must().Be("a‸\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void is_as_before_when_a_click_is_undone()
      {
         _editor.Window.Click(BoxBefore("b"));
         _editor.Press(PhysicalKey.Z, RawInputModifiers.Control);
         _editor.Editor.Document.Text.Must().Be("a\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void leaves_what_is_selected_selected_when_it_is_clicked()
      {
         _editor.Editor.Selection = new(0, 1);
         _editor.Window.Click(BoxBefore("b"));
         _editor.Markdown.Must().Be("⟦a⟧\n\n- [x] b\n- [x] c");
      }

      [XFOnUIThread] public void has_the_keyboard_write_in_the_editor_after_a_click()
      {
         var other = new TextBox();
         var window = new HeadlessWindow(new StackPanel { Children = { new MarkdownEditor { Document = new("- [ ] a"), Padding = new Thickness(10) }, other } });
         other.Focus();
         window.Click(new Point(10 + 24 + 6, 10 + 8));
         new { other.IsFocused, ((MarkdownEditor)((StackPanel)other.Parent!).Children[0]).Document.Text }.Must().Be(new { IsFocused = false, Text = "- [x] a" });
      }

      [XFOnUIThread] public void stays_as_it_is_when_the_button_is_released_elsewhere()
      {
         _editor.Window.Drag(BoxBefore("b"), BoxBefore("b") + new Vector(100, 0));
         _editor.Markdown.Must().Be("a‸\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void stays_as_it_is_when_the_button_is_released_on_another()
      {
         _editor.Window.Drag(BoxBefore("b"), BoxBefore("c"));
         _editor.Markdown.Must().Be("a‸\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void stays_as_it_is_when_the_button_is_pressed_elsewhere_and_released_on_it()
      {
         _editor.Window.Drag(BoxBefore("b") + new Vector(100, 0), BoxBefore("b"));
         _editor.Editor.Document.Text.Must().Be("a\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void stays_as_it_is_when_it_is_clicked_with_the_right_button()
      {
         _editor.Window.RightClick(BoxBefore("b"));
         _editor.Editor.Document.Text.Must().Be("a\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void stays_as_it_is_when_the_bullet_before_it_is_clicked()
      {
         _editor.Window.Click(BoxBefore("b") - new Vector(16, 0));
         _editor.Editor.Document.Text.Must().Be("a\n\n- [ ] b\n- [x] c");
      }

      [XFOnUIThread] public void stays_as_it_is_when_its_text_is_clicked()
      {
         _editor.Window.Click(_editor.BoundsOf("b")[0].TopLeft + new Vector(1, 8));
         _editor.Markdown.Must().Be("a\n\n- [ ] ‸b\n- [x] c");
      }

      [XFOnUIThread] public void has_the_pointer_look_like_an_arrow()
      {
         _editor.Window.MoveThePointerTo(BoxBefore("b"));
         _editor.RenderedView.Cursor!.ToString().Must().Be("Arrow");
      }

      [XFOnUIThread] public void has_the_pointer_look_as_over_text_after_it()
      {
         _editor.Window.MoveThePointerTo(BoxBefore("b"));
         _editor.Window.MoveThePointerTo(BoxBefore("b") + new Vector(12, 0));
         _editor.RenderedView.Cursor!.ToString().Must().Be("Ibeam");
      }
   }

   public class In_the_rendered_view_and_in_a_view_that_is_only_read
   {
      static string EditorShowing(string markdown) => FrameOf(new MarkdownEditor { Document = new(markdown), Padding = new Thickness(10) });
      static string ViewShowing(string markdown) => FrameOf(new MarkdownView { Markdown = markdown, Padding = new Thickness(10) });
      static string FrameOf(Control control) => new HeadlessWindow(control).RenderFrame().Fingerprint;

      [XFOnUIThread] public void looks_the_same() => EditorShowing("- [ ] a **b**\n- [x] c\n\n1. [ ] d").Must().Be(ViewShowing("- [ ] a **b**\n- [x] c\n\n1. [ ] d"));
      [XFOnUIThread] public void looks_otherwise_when_it_is_ticked() => EditorShowing("- [ ] a").Must().NotBe(EditorShowing("- [x] a"));
   }

   public class In_a_view_that_is_only_read
   {
      [XFOnUIThread] public void stays_as_it_is_when_it_is_clicked()
      {
         var view = new ViewInAWindow("- [ ] a");
         view.Window.Click(view.CenterOf("☐"));
         view.View.PlainText.Value.Must().Be("☐ a");
      }
   }
}
