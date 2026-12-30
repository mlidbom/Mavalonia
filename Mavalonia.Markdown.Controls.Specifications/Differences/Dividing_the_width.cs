using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Differences.SideBySide;
using Mavalonia.Markdown.Controls.Specifications.Diffs;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Differences;

///<summary>How much of the width each of two versions beside each other has.</summary>
public abstract class Dividing_the_width
{
   ///<summary>That of what is between the versions.</summary>
   const double StripWidth = 28;

   readonly HeadlessWindow _window;
   readonly SideBySideDifferenceView _view;

   Dividing_the_width(DiffInAView diff) : this(diff.Window, diff.DifferenceView) {}
   Dividing_the_width(HeadlessWindow window, SideBySideDifferenceView view) => (_window, _view) = (window, view);

   VersionView Before => _view.BeforeView!;
   VersionView After => _view.AfterView!;
   double BeforeWidth => Before.Bounds.Width;

   ///<summary>That of both versions, without what is between them.</summary>
   double SharedWidth => _view.Bounds.Width - StripWidth;

   Point CenterOfStrip => _window.PointOf(_view, new Point(BeforeWidth + StripWidth / 2, 60));

   void TurnWheel(Vector delta, int notches = 1)
   {
      for(var notch = 0; notch < notches; notch++) _window.TurnTheWheel(_window.PointOf(Before, new Point(20, 10)), delta);
   }

   void WaitUntilNothingMoves()
   {
      _window.RenderFramesUntil(() =>
      {
         var width = BeforeWidth;
         Thread.Sleep(20);
         _window.RenderFrame();
         return BeforeWidth.Equals(width);
      });
   }

   void DragStrip(double by)
   {
      var from = CenterOfStrip;
      _window.Drag(from, from + new Point(by, 0));
      _window.RenderFrame();
   }

   void ClickStrip(double whileMovingBy)
   {
      DragStrip(whileMovingBy);
      WaitUntilNothingMoves();
   }

   void DoubleClickStrip()
   {
      var strip = CenterOfStrip;
      _window.Click(strip);
      _window.Click(strip);
      WaitUntilNothingMoves();
   }

   ///<summary>How wide <paramref name="version"/> has to be for <paramref name="text"/>, with as much space after it as there is before it.</summary>
   static double GetWidthUpTo(VersionView version, string text) =>
      version.Markdown.BoundsOf(new(version.Markdown.PlainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length))[0].Right + version.Markdown.Padding.Right;

   static Func<double, bool> IsWithinPixelOf(double expected) => it => Math.Abs(it - expected) < 1;

   ///<summary>A diff of 40 lines of code, of which a person sees 10, with a long one on the left far down.</summary>
   public class of_a_diff_that_is_scrolled() : Dividing_the_width(new DiffInAView(ADiff.InMarkdown($"{CreateLines('-', "old", it => it == 35 ? $" {LongLine}" : "")}\n{CreateLines('+', "new", _ => " and then some")}"), maxLines: 10))
   {
      const string LongLine = "a line in the middle that is a good deal longer than the others are";

      static string CreateLines(char sign, string what, Func<int, string> getEnd) => string.Join('\n', Enumerable.Range(11, 40).Select(it => $"{sign}{what} {it}{getEnd(it)}")); // Each as long as the others, but for its end.

      void ScrollToLongLine()
      {
         TurnWheel(new Vector(0, -1), notches: 7);
         WaitUntilNothingMoves();
      }

      [XFOnUIThread] public void the_former_version_is_as_wide_as_the_lines_of_it_that_are_seen() => BeforeWidth.Must().Satisfy(IsWithinPixelOf(GetWidthUpTo(Before, "old 11")));
      [XFOnUIThread] public void the_other_has_the_rest() => After.Bounds.Width.Must().Be(SharedWidth - BeforeWidth);
      [XFOnUIThread] public void neither_can_be_scrolled_sideways() => new[] { Before, After }.Select(it => it.HorizontalScrollBarVisibility).Must().SequenceEqual([ScrollBarVisibility.Hidden, ScrollBarVisibility.Hidden]);

      [XFOnUIThread] public void the_lines_that_come_into_sight_as_the_diff_gets_higher_count_too()
      {
         _view.FindAncestorOfType<MarkdownView>()!.MaxDiffLines = 30;
         _window.RenderFrame();
         BeforeWidth.Must().Satisfy(IsWithinPixelOf(GetWidthUpTo(Before, LongLine)));
      }

      public class to_a_longer_line : of_a_diff_that_is_scrolled
      {
         readonly double _widthAtFirst;

         ///<summary>All that the former version has had since the person began to scroll.</summary>
         readonly List<double> _widths = [];

         public to_a_longer_line()
         {
            _widthAtFirst = BeforeWidth;
            Before.PropertyChanged += (_, change) =>
            {
               if(change.Property == Visual.BoundsProperty) _widths.Add(BeforeWidth);
            };
            ScrollToLongLine();
         }

         [XFOnUIThread] public void the_former_version_is_as_wide_as_that() => BeforeWidth.Must().Satisfy(IsWithinPixelOf(GetWidthUpTo(Before, LongLine)));
         [XFOnUIThread] public void it_glides_there_rather_than_jumps() => _widths.Must().Satisfy(it => it.Any(width => width > _widthAtFirst + 20 && width < BeforeWidth - 20));

         [XFOnUIThread] public void it_is_seen() => _window.RenderFrame().SaveForInspectionAs("A diff that is scrolled to a longer line");

         [XFOnUIThread] public void it_is_as_narrow_as_before_once_that_is_out_of_sight()
         {
            TurnWheel(new Vector(0, 1), notches: 20);
            WaitUntilNothingMoves();
            BeforeWidth.Must().Be(_widthAtFirst);
         }
      }

      public class after_the_strip_is_dragged : of_a_diff_that_is_scrolled
      {
         readonly double _widthAtFirst;

         public after_the_strip_is_dragged()
         {
            _widthAtFirst = BeforeWidth;
            DragStrip(by: 100);
         }

         [XFOnUIThread] public void it_is_there() => BeforeWidth.Must().Satisfy(IsWithinPixelOf(_widthAtFirst + 100));

         public class and_the_diff_is_scrolled_to_a_longer_line : after_the_strip_is_dragged
         {
            public and_the_diff_is_scrolled_to_a_longer_line() => ScrollToLongLine();

            [XFOnUIThread] public void it_stays_there() => BeforeWidth.Must().Satisfy(IsWithinPixelOf(_widthAtFirst + 100));
            [XFOnUIThread] public void a_version_whose_lines_go_on_can_be_scrolled_sideways() => (Before.HorizontalScrollBarVisibility, After.HorizontalScrollBarVisibility).Must().Be((ScrollBarVisibility.Auto, ScrollBarVisibility.Hidden));
         }

         public class and_double_clicked : after_the_strip_is_dragged
         {
            public and_double_clicked() => DoubleClickStrip();

            [XFOnUIThread] public void it_is_where_it_was() => BeforeWidth.Must().Be(_widthAtFirst);

            [XFOnUIThread] public void it_moves_again_as_the_diff_is_scrolled()
            {
               ScrollToLongLine();
               BeforeWidth.Must().Satisfy(IsWithinPixelOf(GetWidthUpTo(Before, LongLine)));
            }
         }
      }

      public class after_a_click_on_the_strip_while_the_pointer_moves_by_two_pixels : of_a_diff_that_is_scrolled
      {
         readonly double _widthAtFirst;

         public after_a_click_on_the_strip_while_the_pointer_moves_by_two_pixels()
         {
            _widthAtFirst = BeforeWidth;
            ClickStrip(whileMovingBy: 2);
         }

         [XFOnUIThread] public void it_is_where_it_was() => BeforeWidth.Must().Be(_widthAtFirst);

         [XFOnUIThread] public void it_still_moves_as_the_diff_is_scrolled()
         {
            ScrollToLongLine();
            BeforeWidth.Must().Satisfy(IsWithinPixelOf(GetWidthUpTo(Before, LongLine)));
         }
      }

      [XFOnUIThread] public void it_can_be_dragged_no_further_than_where_something_is_seen_of_both()
      {
         DragStrip(by: 2000);
         var afterWidth = After.Bounds.Width;
         DragStrip(by: -2000);
         (afterWidth, BeforeWidth).Must().Be((40d, 40d));
      }

      [XFOnUIThread] public void the_pointer_shows_that_the_strip_can_be_dragged() => _view.GetVisualDescendants().OfType<VersionDivider>().Single().Cursor!.ToString().Must().Be(nameof(StandardCursorType.SizeWestEast));
   }

   ///<summary>Of one line that replaces another.</summary>
   public abstract class of_a_diff_with_lines_that_are_as_long_as : Dividing_the_width
   {
      of_a_diff_with_lines_that_are_as_long_as(int before, int after) : base(new DiffInAView(ADiff.InMarkdown($"-{new string('b', before)}\n+{new string('a', after)}"))) {}

      double NeededBefore => GetWidthUpTo(Before, Before.Markdown.PlainText.Value);
      double NeededAfter => GetWidthUpTo(After, After.Markdown.PlainText.Value);

      public class more_than_half_on_either_side() : of_a_diff_with_lines_that_are_as_long_as(before: 80, after: 80)
      {
         [XFOnUIThread] public void each_side_has_half() => BeforeWidth.Must().Be(SharedWidth / 2);

         [XFOnUIThread] public void both_are_scrolled_sideways_together()
         {
            TurnWheel(new Vector(-1, 0));
            (Before.Offset.X, After.Offset.X).Must().Be((50d, 50d));
         }
      }

      public class more_than_half_on_the_left_and_little_on_the_right() : of_a_diff_with_lines_that_are_as_long_as(before: 80, after: 10)
      {
         [XFOnUIThread] public void the_former_version_has_all_that_it_needs() => new { BeforeWidth, NeededBefore, SharedWidth }.Must().Satisfy(it => Math.Abs(it.BeforeWidth - it.NeededBefore) < 1 && it.BeforeWidth > it.SharedWidth / 2);
      }

      public class more_than_there_is_room_for_on_the_left_and_little_on_the_right() : of_a_diff_with_lines_that_are_as_long_as(before: 200, after: 10)
      {
         [XFOnUIThread] public void the_other_version_has_all_that_it_needs() => After.Bounds.Width.Must().Satisfy(IsWithinPixelOf(NeededAfter));
      }

      public class more_than_there_is_room_for_on_the_right_and_little_on_the_left() : of_a_diff_with_lines_that_are_as_long_as(before: 10, after: 200)
      {
         [XFOnUIThread] public void the_former_version_has_all_that_it_needs() => BeforeWidth.Must().Satisfy(IsWithinPixelOf(NeededBefore));

         [XFOnUIThread] public void only_the_other_is_scrolled_sideways_also_while_the_pointer_is_over_the_former()
         {
            TurnWheel(new Vector(-1, 0));
            (Before.Offset.X, After.Offset.X).Must().Be((0d, 50d));
         }
      }
   }

   public class of_a_diff_with_many_lines_that_are_long_on_the_right() : Dividing_the_width(new DiffInAView(ADiff.InMarkdown($"{CreateLines('-', "old")}\n{CreateLines('+', new string('n', 200))}"), maxLines: 10))
   {
      static string CreateLines(char sign, string text) => string.Join('\n', Enumerable.Repeat($"{sign}{text}", 40));

      [XFOnUIThread] public void the_right_stays_where_it_is_scrolled_sideways_as_the_scroll_bar_of_the_left_is_used()
      {
         TurnWheel(new Vector(-1, 0));
         Before.ScrollTo(100d);
         WaitUntilNothingMoves();
         (After.Offset.X, After.Offset.Y > 0).Must().Be((50d, true));
      }
   }

   ///<summary>As at a proposal to change a text, whose lines wrap.</summary>
   public abstract class of_two_texts : Dividing_the_width
   {
      static readonly string Paragraph = string.Concat(Enumerable.Repeat("Lock what the names tell you to. ", 12)).Trim();

      of_two_texts(string text, int? maxLineLength) : this(text, $"{text}\n\nAnd more.", maxLineLength) {}
      of_two_texts(string before, string after, int? maxLineLength = null) : this(CreateView(before, after, maxLineLength)) {}
      of_two_texts(SideBySideDifferenceView view) : base(new HeadlessWindow(view), view) => _window.RenderFrame();

      static SideBySideDifferenceView CreateView(string before, string after, int? maxLineLength)
      {
         var view = new SideBySideDifferenceView(before, after, "The current one", "The proposed one");
         foreach(var version in new[] { view.Before!, view.After! }) version.MaxLineLength = maxLineLength;
         return view;
      }

      public class with_long_paragraphs() : of_two_texts(Paragraph, maxLineLength: null)
      {
         [XFOnUIThread] public void each_has_half() => BeforeWidth.Must().Be(SharedWidth / 2);

         [XFOnUIThread] public void the_lines_wrap_elsewhere_once_the_strip_is_dragged()
         {
            var height = Before.Markdown.Bounds.Height;
            DragStrip(by: -150);
            Before.Markdown.Bounds.Height.Must().BeGreaterThan(height);
         }

         [XFOnUIThread] public void each_has_half_again_after_a_double_click()
         {
            DragStrip(by: -150);
            DoubleClickStrip();
            BeforeWidth.Must().Be(SharedWidth / 2);
         }
      }

      public class with_lines_that_may_be_only_so_long() : of_two_texts(Paragraph, maxLineLength: 30)
      {
         [XFOnUIThread] public void the_former_version_is_as_wide_as_those() => BeforeWidth.Must().Satisfy(it => it > 150 && it < 300);
         [XFOnUIThread] public void they_are_seen() => _window.RenderFrame().SaveForInspectionAs("Two versions of a text whose lines may be only so long");
         [XFOnUIThread] public void they_wrap_where_they_do_with_more_room() => Before.Markdown.BoundsOf(new(0, Paragraph.Length)).Must().SequenceEqual(After.Markdown.BoundsOf(new(0, Paragraph.Length)));
      }

      public class with_short_lines() : of_two_texts("# Locking\n\nLock it.", maxLineLength: null)
      {
         [XFOnUIThread] public void the_former_version_is_as_wide_as_those() => BeforeWidth.Must().BeLessThan(200);
      }

      public class of_which_the_former_is_shorter_than_its_name() : of_two_texts("Hi", "Hi And more.")
      {
         [XFOnUIThread] public void both_names_are_seen_whole() => Names.Must().Satisfy(AreBothSeenWhole);
         [XFOnUIThread] public void they_are_seen() => _window.RenderFrame().SaveForInspectionAs("Two versions of a text that is shorter than their names");
      }

      public class of_which_the_other_is_shorter_than_its_name() : of_two_texts(Paragraph, "Hi")
      {
         [XFOnUIThread] public void both_names_are_seen_whole() => Names.Must().Satisfy(AreBothSeenWhole);
      }

      IReadOnlyList<ShownName> Names => [.._view.GetVisualDescendants().OfType<NamedVersion>().SelectMany(it => it.Children.OfType<TextBlock>()).Select(it => new ShownName(it.Text!, it.Bounds.Width, it.TextLayout.Width))];

      static bool AreBothSeenWhole(IReadOnlyList<ShownName> names) => names.Count == 2 && names.All(it => it.Width >= it.WidthOfText);

      sealed record ShownName(string Text, double Width, double WidthOfText);
   }
}
