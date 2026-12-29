using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Laying_out_what_is_read;

///<summary>The background that the code of a block is on. It goes no further to the right than what is shown needs, however wide the view is.</summary>
public class The_box_of_code
{
   const double Padding = 10;
   const double RightOfTheView = 790;
   const string Code = "```\nshort\nthe longest line\n```";

   ///<summary>Wider than <see cref="Code"/>, and narrower than the view.</summary>
   const string WideText = "Text that is a good deal wider than the code is";

   static readonly string TextThatWraps = string.Concat(Enumerable.Repeat("Some words of a paragraph that wraps, ", 10));
   static readonly string CodeThatWraps = string.Concat(Enumerable.Repeat("some = words + of; ", 10));

   static ViewInAWindow Show(string markdown, int? maxLineLength = null)
   {
      var view = new ViewInAWindow(markdown) { View = { MaxLineLength = maxLineLength } };
      view.Window.RenderFrame();
      return view;
   }

   ///<summary>Where the box that <paramref name="code"/> is in ends: the last pixel on its line that changes with the colour of the box.</summary>
   static double RightOfTheBoxOf(string code, ViewInAWindow view)
   {
      var line = view.PixelsOf(code);
      var orange = FrameWithBoxesIn(Brushes.Orange);
      var blue = FrameWithBoxesIn(Brushes.Blue);
      return orange.DifferencesFrom(blue, new PixelRect(0, line.Center.Y, 800, 1)).Single().Index().Last(it => it.Item > 0).Index + 1;

      RenderedFrame FrameWithBoxesIn(IBrush colour)
      {
         view.View.CodeBackground = colour;
         return view.Window.RenderFrame();
      }
   }

   ///<summary>Where the box of <see cref="Code"/> ends when it's only as wide as the code: as far after the longest line as the box starts before each line.</summary>
   static double RightOfTheCodeWithTheSpaceAroundIt(ViewInAWindow view) => view.BoundsOf("the longest line").Right + view.BoundsOf("short").Left - Padding;

   static Func<double, bool> IsWithinAPixelOf(double expected) => it => Math.Abs(it - expected) <= 1;

   [XFOnUIThread] public void ends_after_the_longest_line_of_the_code_when_there_is_nothing_else()
   {
      var view = Show(Code);
      RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(RightOfTheCodeWithTheSpaceAroundIt(view)));
   }

   [XFOnUIThread] public void ends_after_the_longest_line_of_the_code_when_the_text_is_narrower()
   {
      var view = Show($"Text\n\n{Code}");
      RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(RightOfTheCodeWithTheSpaceAroundIt(view)));
   }

   [XFOnUIThread] public void ends_after_the_longest_line_of_the_code_whatever_the_width_of_other_code()
   {
      var view = Show($"{Code}\n\n```\nother code that is a good deal wider\n```");
      RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(RightOfTheCodeWithTheSpaceAroundIt(view)));
   }

   [XFOnUIThread] public void ends_where_the_widest_line_of_text_does_when_that_is_wider_than_the_code()
   {
      var view = Show($"Text\n{WideText}\nText\n\n{Code}\n\nText");
      RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(view.BoundsOf(WideText).Right));
   }

   [XFOnUIThread] public void ends_where_the_widest_line_of_text_does_when_that_is_after_the_code()
   {
      var view = Show($"{Code}\n\n{WideText}");
      RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(view.BoundsOf(WideText).Right));
   }

   [XFOnUIThread] public void ends_where_the_widest_line_of_text_does_when_the_code_is_in_a_list()
   {
      var view = Show($"{WideText}\n\n- item\n\n  ```\n  short\n  the longest line\n  ```");
      RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(view.BoundsOf(WideText).Right));
   }

   [XFOnUIThread] public void ends_at_the_right_of_the_view_when_text_wraps_there() => RightOfTheBoxOf("short", Show($"{TextThatWraps}\n\n{Code}")).Must().Satisfy(IsWithinAPixelOf(RightOfTheView));
   [XFOnUIThread] public void ends_at_the_right_of_the_view_when_the_code_wraps_there() => RightOfTheBoxOf("short", Show($"```\nshort\n{CodeThatWraps}\n```")).Must().Satisfy(IsWithinAPixelOf(RightOfTheView));

   [XFOnUIThread] public void ends_after_the_longest_line_of_the_code_in_an_editor_too()
   {
      var editor = new EditorInAWindow($"{Code}‸");
      editor.RenderedView.CodeBackground = Brushes.Orange;
      var orange = editor.Window.RenderFrame();
      editor.RenderedView.CodeBackground = Brushes.Blue;
      var columnsOfTheBox = orange.DifferencesFrom(editor.Window.RenderFrame(), new PixelRect(0, 0, 800, 200)).SelectMany(row => row.Index().Where(it => it.Item > 0).Select(it => it.Index));
      columnsOfTheBox.Max().Must().Satisfy(it => it is > 100 and < 300);
   }

   ///<summary>In a view that is as wide as a large screen, of which the window shows the right end.</summary>
   [XFOnUIThread] public void is_what_is_selected_by_dragging_far_to_the_right_of_it_though_a_list_item_is_right_below()
   {
      var view = new ViewInAWindow("- ```\n  one\n  two\n  ```\n- item") { View = { Width = 5000, Margin = new Thickness(-4300, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Left } };
      view.Window.RenderFrame();

      const double farToTheRight = 4900;
      var justInsideTheBottomOfTheBox = view.BoundsOf("two").Bottom + 7;
      view.Window.Drag(view.Window.PointOf(view.View, new Point(farToTheRight, justInsideTheBottomOfTheBox)), view.Window.PointOf(view.View, new Point(farToTheRight, view.BoundsOf("one").Center.Y)));
      view.View.SelectedMarkdown.Must().Satisfy(it => it.Contains("two", StringComparison.Ordinal) && !it.Contains("item", StringComparison.Ordinal));
   }

   public class when_a_line_of_text_may_be_40_characters_long : The_box_of_code
   {
      static ViewInAWindow ShowWithShortLines(string markdown) => Show(markdown, maxLineLength: 40);

      [XFOnUIThread] public void ends_after_the_longest_line_of_the_code_when_both_that_and_the_text_are_shorter_than_that()
      {
         var view = ShowWithShortLines($"Text\n\n{Code}");
         RightOfTheBoxOf("short", view).Must().Satisfy(IsWithinAPixelOf(RightOfTheCodeWithTheSpaceAroundIt(view)));
      }

      [XFOnUIThread] public void ends_where_lines_of_text_wrap_when_text_does()
      {
         var view = ShowWithShortLines($"{TextThatWraps}\n\n{Code}");
         var rightOfTheText = view.View.BoundsOf(view.RangeOf(TextThatWraps.TrimEnd())).Max(it => it.Right);
         RightOfTheBoxOf("short", view).Must().Satisfy(it => it >= rightOfTheText - 5 && it < rightOfTheText + 50);
      }

      [XFOnUIThread] public void ends_where_lines_of_text_in_a_list_inside_others_wrap_when_those_are_the_furthest_to_the_right()
      {
         var view = ShowWithShortLines($"Text\n\n- a\n  - b\n    - {TextThatWraps}\n\n{Code}");
         var rightOfTheText = view.View.BoundsOf(view.RangeOf(TextThatWraps.TrimEnd())).Max(it => it.Right);
         RightOfTheBoxOf("short", view).Must().Satisfy(it => it >= rightOfTheText - 5 && it < rightOfTheText + 50);
      }

      [XFOnUIThread] public void ends_at_the_right_of_the_view_when_the_code_is_that_wide() => RightOfTheBoxOf("short", ShowWithShortLines($"{TextThatWraps}\n\n```\nshort\n{CodeThatWraps}\n```")).Must().Satisfy(IsWithinAPixelOf(RightOfTheView));
   }
}
