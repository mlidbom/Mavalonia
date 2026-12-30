using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Differences;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

public abstract class In_a_view
{
   static string BetweenParagraphs(string markdown) => $"before\n\n{markdown}\n\nafter";

   ///<summary>A diff of so many lines, all of which are replaced.</summary>
   static string Replacing(int lines) => $"{string.Join('\n', Enumerable.Range(1, lines).Select(it => $"-old {it}"))}\n{string.Join('\n', Enumerable.Range(1, lines).Select(it => $"+new {it}"))}";

   public class between_paragraphs : In_a_view
   {
      readonly DiffInAView _view = new(BetweenParagraphs(ADiff.Markdown));

      SidesOfADifference Sides => _view.Sides;

      [XFOnUIThread] public void the_text_after_it_is_below_it() => _view.BoundsOf("after").Top.Must().BeGreaterThan(Sides.InTheWindow(Sides.After, "Console").Bottom);
      [XFOnUIThread] public void each_hunk_starts_at_the_same_height_on_both_sides() => new[] { Sides.HeightsOf("Lines 12"), Sides.HeightsOf("static void Print") }.Must().Satisfy(all => all.All(it => Math.Abs(it.Before - it.After) < 1));
      [XFOnUIThread] public void the_plain_text_has_the_code() => _view.View.PlainText.Value.Must().Be($"before\n{ADiff.Code}\nafter");

      [XFOnUIThread] public void selected_with_the_text_around_it_it_is_copied_as_it_is_written()
      {
         _view.View.SelectAll();
         _view.View.SelectedMarkdown.Must().Be(_view.View.Markdown);
      }

      [XFOnUIThread] public async Task its_copy_button_copies_it_as_it_is_written()
      {
         _view.Window.MoveThePointerTo(_view.CenterOf(ADiff.Code));
         _view.Window.RenderFrame();
         _view.Window.ClickTheCenterOf(ButtonSaying("diff · Copy"));
         (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be(ADiff.Code);
      }

      [XFOnUIThread] public async Task lines_that_are_selected_on_one_side_are_copied_as_the_code_of_that_side()
      {
         _view.Window.Drag(Sides.InTheWindow(Sides.After, "_lines.Add").TopLeft + new Point(0.5, 5), Sides.InTheWindow(Sides.After, "public decimal").BottomLeft + new Point(0.5, -5));
         _view.Press(PhysicalKey.C, RawInputModifiers.Control);
         (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be("_lines.Add(line.Checked());\n   }\n\n   ");
      }

      [XFOnUIThread] public void selecting_on_a_side_selects_nothing_elsewhere()
      {
         _view.View.SelectAll();
         _view.Window.Click(Sides.InTheWindow(Sides.Before, "decimal _total").Center);
         _view.Window.Click(Sides.InTheWindow(Sides.Before, "decimal _total").Center);
         (_view.View.IsAnythingSelected, Sides.Before.IsAnythingSelected).Must().Be((false, true));
      }

      [XFOnUIThread] public void what_a_search_finds_in_it_is_highlighted_on_the_sides_that_have_it()
      {
         _view.View.Highlights = [new TextHighlight(_view.RangeOf("it.Quantity"), Brushes.Orange), new TextHighlight(_view.RangeOf("lines"), Brushes.Orange)];
         (Found(Sides.Before), Found(Sides.After)).Must().Be(("lines", "it.Quantity, lines"));
      }

      [XFOnUIThread] public void what_a_search_finds_in_the_name_of_a_file_is_highlighted_above_the_code()
      {
         _view.View.Highlights = [new TextHighlight(_view.RangeOf("Order.cs\n+++ b/Shop"), Brushes.Orange)];
         (Found(Sides.Before), Found(Sides.After)).Must().Be(("Order.cs", "Shop"));
      }

      static string Found(MarkdownView side) => string.Join(", ", side.Highlights.Where(it => ReferenceEquals(it.Background, Brushes.Orange)).Select(it => side.PlainText.Value.Substring(it.Range.Start, it.Range.Length)));

      public class with_links_of_the_application_over_its_code : between_paragraphs
      {
         public with_links_of_the_application_over_its_code()
         {
            _view.View.Links = [LinkOver("List<OrderLine>"), LinkOver("it.Quantity"), new TextLink(_view.RangeOf("Shop/Order.cs\n@@") with { Length = "Shop/Order.cs".Length }, "the file")];
            _view.Window.RenderFrame();
         }

         TextLink LinkOver(string text) => new(_view.RangeOf(text), $"to: {text}");

         [XFOnUIThread] public void each_is_on_the_sides_that_have_that()
         {
            (Linked(Sides.Before), Linked(Sides.After)).Must().Be(("List<OrderLine>", "List<OrderLine>, it.Quantity, Shop/Order.cs"));

            static string Linked(MarkdownView side) => string.Join(", ", side.Links.Select(it => side.PlainText.Value.Substring(it.Range.Start, it.Range.Length)));
         }

         [XFOnUIThread] public void they_have_the_colour_of_links_in_the_view()
         {
            _view.View.LinkForeground = Brushes.Red;
            new[] { Sides.Before.LinkForeground, Sides.After.LinkForeground }.Must().Satisfy(it => it.All(foreground => ReferenceEquals(foreground, Brushes.Red)));
         }

         [XFOnUIThread] public void a_click_on_one_follows_it()
         {
            _view.Window.Click(Sides.InTheWindow(Sides.Before, "List<OrderLine>").Center);
            _view.Window.Click(Sides.InTheWindow(Sides.After, "Shop/Order.cs").Center);
            _view.Window.Click(Sides.InTheWindow(Sides.Before, "Shop/Order.cs").Center);
            _view.ClickedLinks.Must().SequenceEqual(["to: List<OrderLine>", "the file"]);
         }

         [XFOnUIThread] public void the_view_says_where_the_one_at_a_point_leads()
         {
            (TargetAt(Sides.Before, "List<OrderLine>"), TargetAt(Sides.After, "List<OrderLine>"), TargetAt(Sides.After, "readonly")).Must().Be(("to: List<OrderLine>", "to: List<OrderLine>", (string?)null));

            string? TargetAt(MarkdownView side, string text) => _view.View.TargetOfTheLinkAt(Sides.InTheWindow(side, text).Center - _view.Window.PointOf(_view.View, default));
         }

         [XFOnUIThread] public void the_pointer_looks_as_over_a_link()
         {
            _view.Window.MoveThePointerTo(Sides.InTheWindow(Sides.Before, "List<OrderLine>").Center);
            Sides.Before.Cursor!.ToString().Must().Be("Hand");
         }
      }

      public class once_the_switch_says_unified : between_paragraphs
      {
         public once_the_switch_says_unified() => ClickTheSwitch("Unified");

         [XFOnUIThread] public void it_is_shown_as_it_is_written() => (_view.AllSides.Count, _view.View.DiffLayout, _view.View.BoundsOf(_view.RangeOf(ADiff.Code)).Count).Must().Be((0, DiffLayout.Unified, ADiff.Code.Split('\n').Length));

         [XFOnUIThread] public void the_lines_that_were_removed_are_on_red_and_those_that_were_added_on_green()
         {
            var frame = _view.Window.RenderFrame();
            (ColorBeside("-   decimal"), ColorBeside("+   public decimal")).Must().Be((Color.Parse("#FBE6E4"), Color.Parse("#E3F4E6")));

            Color ColorBeside(string line) => frame.ColorAt(PixelPoint.FromPoint(_view.StartOf(line) - new Point(4, 0), scale: 1));
         }

         public class and_then_side_by_side : once_the_switch_says_unified
         {
            public and_then_side_by_side() => ClickTheSwitch("Side by side");

            [XFOnUIThread] public void both_sides_are_shown_again() => (_view.AllSides.Count, _view.View.DiffLayout).Must().Be((1, DiffLayout.SideBySide));
         }
      }

      void ClickTheSwitch(string to)
      {
         _view.Window.MoveThePointerTo(_view.CenterOf("Shop"));
         _view.Window.RenderFrame();
         _view.Window.ClickTheCenterOf(ButtonSaying(to));
         _view.Window.RenderFrame();
      }

      Button ButtonSaying(string text) => _view.Window.Seen<Button>().Single(it => it.Content as string == text);
   }

   public class of_a_file_whose_name_git_writes_in_quotes : In_a_view
   {
      const string Name = @"Caf\303\251.md";
      readonly DiffInAView _view = new(ADiff.InMarkdown($"--- \"a/{Name}\"\n+++ \"b/{Name}\"\n@@ -1 +1 @@\n-one\n+two"));

      SidesOfADifference Sides => _view.Sides;

      static string TextOf(MarkdownView side, PlainTextRange range) => side.PlainText.Value.Substring(range.Start, range.Length);

      [XFOnUIThread] public void a_link_over_all_of_that_is_over_all_that_is_shown_of_it()
      {
         _view.View.Links = [new TextLink(_view.RangeOf(Name), "the file")];
         Sides.Before.Links.Select(it => TextOf(Sides.Before, it.Range)).Must().SequenceEqual(["Café.md"]);
      }

      [XFOnUIThread] public void a_highlight_over_some_of_what_a_letter_is_written_with_is_over_the_letter()
      {
         _view.View.Highlights = [new TextHighlight(_view.RangeOf("251.m"), Brushes.Orange)];
         Sides.Before.Highlights.Where(it => ReferenceEquals(it.Background, Brushes.Orange)).Select(it => TextOf(Sides.Before, it.Range)).Must().SequenceEqual(["é.m"]);
      }
   }

   public class with_more_lines_than_are_shown_at_most : In_a_view
   {
      readonly DiffInAView _view = new(BetweenParagraphs(ADiff.InMarkdown(Replacing(lines: 40))) + string.Concat(Enumerable.Repeat("\n\nmore", 40)), maxLines: 10);

      SidesOfADifference Sides => _view.Sides;
      double HeightOfTheDiff => _view.BoundsOf(Replacing(lines: 40)).Height;

      void TurnTheWheelOverIt(int notches)
      {
         for(var notch = 0; notch < notches; notch++) _view.Window.TurnTheWheel(_view.CenterOf("old 20"), new Vector(0, -1));
      }

      ///<summary>That of the first lines, <paramref name="count"/> of them.</summary>
      double GetHeightOfLines(int count) => Sides.InTheWindow(Sides.Before, $"old {count}").Bottom - Sides.InTheWindow(Sides.Before, "old 1").Top;

      [XFOnUIThread] public void it_is_as_high_as_those() => HeightOfTheDiff.Must().Satisfy(it => it > GetHeightOfLines(10) && it < GetHeightOfLines(11));

      [XFOnUIThread] public void it_gets_higher_as_more_are_to_be_shown()
      {
         var before = HeightOfTheDiff;
         _view.View.MaxDiffLines = 20;
         _view.Window.RenderFrame();
         (HeightOfTheDiff / before).Must().Satisfy(it => it > 1.9 && it <= 2);
      }

      [XFOnUIThread] public void it_gets_higher_with_the_font()
      {
         var before = HeightOfTheDiff;
         _view.View.FontSize *= 2;
         _view.Window.RenderFrame();
         (HeightOfTheDiff / before).Must().Satisfy(it => it > 1.9 && it < 2.1);
      }

      [XFOnUIThread] public void the_wheel_scrolls_both_sides_and_not_the_text_around_it()
      {
         TurnTheWheelOverIt(3);
         (Sides.HeightsOf("old 1").Before < Sides.InTheWindow(Sides.Before, "old 1").Bottom, _view.ScrollViewer.Offset.Y).Must().Be((true, 0d));
         Sides.InTheWindow(Sides.Before, "old 10").Top.Must().Be(Sides.InTheWindow(Sides.After, "new 10").Top);
      }

      [XFOnUIThread] public void at_its_end_the_wheel_scrolls_the_text_around_it()
      {
         TurnTheWheelOverIt(10);
         _view.ScrollViewer.Offset.Y.Must().Be(0d);
         TurnTheWheelOverIt(3);
         _view.ScrollViewer.Offset.Y.Must().BeGreaterThan(0);
      }

      [XFOnUIThread] public void a_line_in_it_that_is_not_seen_is_where_all_of_it_is() => _view.BoundsOf("new 30").Must().Be(_view.BoundsOf(Replacing(lines: 40)));

      public class once_it_is_scrolled_to_a_line : with_more_lines_than_are_shown_at_most
      {
         public once_it_is_scrolled_to_a_line() => _view.View.ScrollDiffsTo(_view.RangeOf("new 30"));

         [XFOnUIThread] public void that_is_in_the_middle_of_it() => _view.BoundsOf("new 30").Center.Y.Must().Satisfy(it => Math.Abs(it - _view.BoundsOf(Replacing(lines: 40)).Center.Y) < 10);

         [XFOnUIThread] public void both_sides_are() => (Sides.HeightsOf("old 30").Before - Sides.HeightsOf("new 30").After).Must().Satisfy(it => Math.Abs(it) < 1);

         [XFOnUIThread] public void the_text_around_it_is_not_scrolled() => _view.ScrollViewer.Offset.Y.Must().Be(0d);

         [XFOnUIThread] public void one_that_is_seen_already_moves_nothing()
         {
            var bounds = _view.BoundsOf("new 30");
            _view.View.ScrollDiffsTo(_view.RangeOf("new 28"));
            _view.BoundsOf("new 30").Must().Be(bounds);
         }
      }

      [XFOnUIThread] public void it_stays_where_it_is_scrolled_as_text_is_written_after_it()
      {
         TurnTheWheelOverIt(3);
         var top = Sides.HeightsOf("old 10").Before;
         _view.View.Markdown += " and more";
         _view.Window.RenderFrame();
         (top < Sides.InTheWindow(Sides.Before, "old 13").Top, Sides.HeightsOf("old 10").Before).Must().Be((true, top));
      }
   }

   public class with_as_many_lines_as_are_shown_at_most : In_a_view
   {
      [XFOnUIThread] public void it_is_not_scrolled() => new DiffInAView(ADiff.InMarkdown(Replacing(lines: 10)), maxLines: 10).DifferenceView.BeforeView!.ScrollableHeight.Must().Be(0d);
   }

   public class with_a_line_that_is_longer_than_a_side_is_wide : In_a_view
   {
      readonly DiffInAView _view = new(ADiff.InMarkdown($"-short\n+{string.Concat(Enumerable.Repeat("long ", 100))}end\n same"));

      SidesOfADifference Sides => _view.Sides;

      [XFOnUIThread] public void it_does_not_wrap() => (Sides.InTheWindow(Sides.After, "end").Top - Sides.InTheWindow(Sides.After, "long").Top).Must().Be(0d);

      [XFOnUIThread] public void it_is_scrolled_sideways_and_the_other_side_with_it_as_far_as_that_goes()
      {
         _view.Window.TurnTheWheel(Sides.InTheWindow(Sides.After, "same").Center, new Vector(-100, 0));
         _view.Window.RenderFrame();
         Sides.InTheWindow(Sides.After, "end").Right.Must().BeLessThan(_view.Window.Size.Width);
      }

      [XFOnUIThread] public void it_is_scrolled_sideways_to_what_is_searched_for()
      {
         _view.View.ScrollDiffsTo(_view.RangeOf("end"));
         _view.Window.RenderFrame();
         Sides.InTheWindow(Sides.After, "end").Must().Satisfy(it => it.Left > _view.Window.Size.Width / 2 && it.Right < _view.Window.Size.Width);
      }
   }

   public class that_is_there_twice : In_a_view
   {
      readonly DiffInAView _view = new($"{ADiff.Markdown}\n\nbetween\n\n{ADiff.Markdown}", maxLines: 5);

      [XFOnUIThread] public void each_is_shown_at_its_own_place() => _view.AllSides.Select(it => it.HeightsOf("Shop").Before).Must().Satisfy(it => it.Count() == 2 && it.First() < _view.BoundsOf("between").Top && it.Last() > _view.BoundsOf("between").Top);
   }

   public class that_is_moved_into_a_list : In_a_view
   {
      [XFOnUIThread] public void it_is_shown_there()
      {
         var view = new DiffInAView("a\n\n```diff\n-b\n+c\n```");
         view.View.Markdown = "- a\n\n  ```diff\n  -b\n  +c\n  ```";
         view.Sides.LinesAfter.Must().SequenceEqual(["+ c"]);
      }
   }

   public class where_the_width_is_unlimited : In_a_view
   {
      readonly WideView _view = new() { Markdown = ADiff.Markdown };

      public where_the_width_is_unlimited()
      {
         var window = new HeadlessWindow(new ScrollViewer { Content = _view, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto });
         window.RenderFrame();
         window.RenderFrame();
      }

      [XFOnUIThread] public void it_is_as_wide_as_its_lines() => _view.Bounds.Width.Must().Satisfy(it => it > 800 && it < 1500);

      [XFOnUIThread] public void neither_side_can_be_scrolled_sideways()
      {
         var sides = _view.GetVisualDescendants().OfType<SideBySideDifferenceView>().Single();
         new[] { sides.BeforeView!, sides.AfterView! }.Select(it => it.ScrollBarMaximum.X).Must().SequenceEqual([0d, 0d]);
      }

      class WideView : MarkdownView
      {
         protected override double WidthWhenAnyIsAvailable => double.PositiveInfinity;
      }
   }
}
