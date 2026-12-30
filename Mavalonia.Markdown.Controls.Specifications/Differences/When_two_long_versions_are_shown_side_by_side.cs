using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Differences;

public class When_two_long_versions_are_shown_side_by_side
{
   static readonly string Added = string.Join("\n\n", Enumerable.Range(1, 30).Select(it => $"Added paragraph {it}"));

   static string CreateText(string beginning, string end) => $"# Locking\n\n{beginning}\n\n{string.Join('\n', Enumerable.Range(1, 40).Select(it => $"- Item {it}."))}\n\n{end}";

   readonly SideBySideDifferenceView _view = new(CreateText("Lock what the names tell you to.", "- Otherwise, use `Monitor`.\n- Never call foreign code inside a lock.\n\n```cs\nlock(_lock) _count++;\n```"),
                                                 CreateText($"Lock only what the names tell you to.\n\n{Added}", "- Never call foreign code inside a lock.\n\n|What|How|\n|-|-|\n|State|`IThreadShared`|"),
                                                 "Before",
                                                 "After");

   readonly HeadlessWindow _window;
   readonly SidesOfADifference _sides;

   public When_two_long_versions_are_shown_side_by_side()
   {
      _window = new HeadlessWindow(_view);
      _sides = new SidesOfADifference(_view, _window);
   }

   VersionView Before => _view.BeforeView!;
   VersionView After => _view.AfterView!;

   bool AreBothAtTheEnd => new[] { Before, After }.All(it => Math.Abs(it.VerticalOffset - it.ScrollableHeight) < 1);

   void TurnTheWheel(int notches)
   {
      for(var notch = 0; notch < notches; notch++) _window.TurnTheWheel(new Point(200, 300), new Vector(0, -1));
   }

   [XFOnUIThread] public void both_are_at_the_start() => (Before.VerticalOffset, After.VerticalOffset).Must().Be((0d, 0d));

   [XFOnUIThread] public void the_former_version_waits_while_what_was_added_goes_by()
   {
      TurnTheWheel(10);
      (Before.VerticalOffset, After.VerticalOffset).Must().Be((0d, 500d));
   }

   [XFOnUIThread] public void the_same_lines_are_level_in_the_middle_after_what_was_added()
   {
      TurnTheWheel(22);
      _sides.HeightsOf("Item 20.").Must().Satisfy(it => Math.Abs(it.Before - it.After) < 1);
   }

   [XFOnUIThread] public void both_are_at_the_end_once_a_person_has_scrolled_that_far()
   {
      TurnTheWheel(100);
      AreBothAtTheEnd.Must().BeTrue();
   }

   [XFOnUIThread] public void both_are_at_the_end_once_the_scroll_bar_of_one_is()
   {
      Before.ScrollTo(Before.ScrollableHeight);
      _window.RenderFrame();
      AreBothAtTheEnd.Must().BeTrue();
   }
}
