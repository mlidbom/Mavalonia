using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diffs;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

public abstract class A_diff
{
   static readonly string Long = $"--- a/a.cs\n+++ b/a.cs\n@@ -1,100 +1,100 @@\n{string.Join('\n', Enumerable.Range(1, 100).Select(it => $"-old {it}\n+new {it}"))}";

   static OpenedCodeWindow Open(string code, ThemeVariant? theme = null)
   {
      var view = new ViewInAWindow(ADiff.InMarkdown(code), theme) { View = { MaxDiffLines = 5 } };
      view.Window.RenderFrame();
      view.Window.MoveThePointerTo(view.CenterOf(code));
      return OpenedCodeWindow.ClickOpen(view.Window);
   }

   static Rect BoundsOfTheDiff(OpenedCodeWindow opened) => new(opened.Window.PointOf(opened.Diff, default), opened.Diff.Bounds.Size);

   public class with_more_lines_than_the_window_has_room_for : A_diff
   {
      readonly OpenedCodeWindow _opened = Open(Long);

      [XFOnUIThread] public void it_is_all_over_the_window_however_few_lines_the_view_shows()
      {
         var diff = BoundsOfTheDiff(_opened);
         diff.Must().Satisfy(it => it.Left < 20 && it.Top < 60 && it.Right > 980 && it.Bottom > 600 && it.Bottom < 620);
      }

      [XFOnUIThread] public void it_is_scrolled_and_not_the_window()
      {
         _opened.Window.TurnTheWheel(BoundsOfTheDiff(_opened).Center, new Vector(0, -5));
         _opened.Window.RenderFrame();
         (_opened.ScrollViewer.Offset.Y, _opened.Sides.HeightsOf("old 1\n").Before < 0).Must().Be((0d, true));
      }

      [XFOnUIThread] public void it_is_as_high_as_the_window_once_that_is_lower()
      {
         _opened.Window.Size = new Size(1000, 300);
         BoundsOfTheDiff(_opened).Bottom.Must().Satisfy(it => it > 280 && it < 300);
         _opened.Window.Size = new Size(1000, 700);
         BoundsOfTheDiff(_opened).Bottom.Must().Satisfy(it => it > 680 && it < 700);
      }

      [XFOnUIThread] public void its_code_can_be_copied_and_it_can_be_shown_as_it_is_written() => _opened.ButtonLabels.Must().SequenceEqual(["Unified", "Side by side", "diff · Copy"]);

      public class once_its_switch_says_unified : with_more_lines_than_the_window_has_room_for
      {
         public once_its_switch_says_unified() => Click("Unified");

         void Click(string layout)
         {
            _opened.PointAtCode();
            _opened.Window.ClickButton(layout);
            _opened.Window.RenderFrame();
         }

         [XFOnUIThread] public void the_window_scrolls_all_its_lines() => _opened.ScrollViewer.ScrollBarMaximum.Y.Must().BeGreaterThan(2000);

         [XFOnUIThread] public void it_is_all_over_the_window_again_once_that_says_side_by_side()
         {
            Click("Side by side");
            (BoundsOfTheDiff(_opened).Bottom > 600, _opened.ScrollViewer.ScrollBarMaximum.Y).Must().Be((true, 0d));
         }
      }
   }

   public class with_few_lines : A_diff
   {
      [XFOnUIThread] public void it_is_as_high_as_those()
      {
         var opened = Open("-one\n+two");
         BoundsOfTheDiff(opened).Must().Satisfy(it => it.Height > 20 && it.Height < 60 && it.Right > 980);
      }
   }

   public class in_either_theme : A_diff
   {
      [XFOnUIThread] public void it_is_seen()
      {
         foreach(var (theme, name) in new[] { (ThemeVariant.Light, "light"), (ThemeVariant.Dark, "dark") })
         {
            var opened = Open(ADiff.Code, theme);
            opened.PointAtCode();
            opened.Window.RenderFrame().SaveForInspectionAs($"A diff in a window of its own, {name}");
         }
      }
   }
}
