using Avalonia;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Compze.Must;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Laying_out_what_is_read;

///<summary>In a <see cref="MarkdownView"/> or <see cref="MarkdownEditor"/> that is much wider than that, about 110 characters: see <see cref="RenderedMarkdownView.MaxLineLength"/>.</summary>
public class When_a_line_of_text_may_be_40_characters_long
{
   const int MaxLineLength = 40;
   const double RightOfTheView = 790;

   ///<summary>Has 45 characters.</summary>
   const string Sentence = "He went up to the old house and rang its bell. ";
   static readonly string LongText = string.Concat(Enumerable.Repeat(Sentence, 8)).TrimEnd();

   static ViewInAWindow Show(string markdown, int? maxLineLength = MaxLineLength)
   {
      var view = new ViewInAWindow(markdown) { View = { MaxLineLength = maxLineLength } };
      view.Window.RenderFrame();
      return view;
   }

   ///<summary>Of <see cref="LongText"/> in <paramref name="markdown"/>, in a view so narrow that its lines are shorter than they may be.</summary>
   static IReadOnlyList<Rect> LinesInANarrowViewOf(string markdown, int? maxLineLength)
   {
      var view = new ViewInAWindow(markdown) { View = { MaxLineLength = maxLineLength, Width = 200 } };
      view.Window.RenderFrame();
      return LinesOf(view, LongText);
   }

   static IReadOnlyList<Rect> LinesOf(ViewInAWindow view, string text) => view.View.BoundsOf(view.RangeOf(text));

   static double RightOf(string markdown) => LinesOf(Show(markdown), LongText).Max(it => it.Right);

   static readonly Func<int, bool> IsAsManyAsItTakesOfLinesOfUpTo40Characters = it => it >= LongText.Length / 42 && it <= LongText.Length / 33;

   public class a_paragraph : When_a_line_of_text_may_be_40_characters_long
   {
      [XFOnUIThread] public void has_lines_of_up_to_about_40_characters() => LinesOf(Show(LongText), LongText).Count.Must().Satisfy(IsAsManyAsItTakesOfLinesOfUpTo40Characters);

      [XFOnUIThread] public void has_lines_of_as_many_characters_in_a_larger_font()
      {
         var view = Show(LongText);
         view.View.FontSize *= 1.5;
         view.Window.RenderFrame();
         LinesOf(view, LongText).Count.Must().Satisfy(IsAsManyAsItTakesOfLinesOfUpTo40Characters);
      }

      [XFOnUIThread] public void has_lines_as_long_as_the_view_is_wide_once_any_length_is_allowed()
      {
         var view = Show(LongText);
         view.View.MaxLineLength = null;
         view.Window.RenderFrame();
         LinesOf(view, LongText).Must().SequenceEqual(LinesOf(Show(LongText, maxLineLength: null), LongText));
      }

      [XFOnUIThread] public void has_lines_as_long_as_a_view_is_wide_that_is_narrower_than_that() => LinesInANarrowViewOf(LongText, MaxLineLength).Must().SequenceEqual(LinesInANarrowViewOf(LongText, null));

      [XFOnUIThread] public void ends_its_lines_in_the_same_places_in_a_view_aligned_to_a_side()
      {
         var view = Show(LongText);
         var stretched = LinesOf(view, LongText);
         view.View.HorizontalAlignment = HorizontalAlignment.Right;
         view.Window.RenderFrame();
         LinesOf(view, LongText).Must().SequenceEqual(stretched);
      }
   }

   [XFOnUIThread] public void a_heading_has_lines_that_end_no_further_to_the_right_than_those_of_a_paragraph()
   {
      const double aWord = 45; // Lines end at the last word that fits, so they may end a word earlier or later than those of another text.
      RightOf($"# {LongText}").Must().Satisfy(it => it <= RightOf(LongText) + aWord);
   }

   public class the_lines_are_as_long_as_those_of_a_paragraph : When_a_line_of_text_may_be_40_characters_long
   {
      static IReadOnlyList<double> LengthsOfTheLinesIn(string markdown) => [..LinesOf(Show(markdown), LongText).Select(it => Math.Round(it.Width, 3))];

      static readonly IReadOnlyList<double> ThoseOfAParagraph = LengthsOfTheLinesIn(LongText);

      [XFOnUIThread] public void in_a_list() => LengthsOfTheLinesIn($"- {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
      [XFOnUIThread] public void in_a_list_inside_three_others() => LengthsOfTheLinesIn($"- a\n  - b\n    - c\n      - {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
      [XFOnUIThread] public void in_a_numbered_list() => LengthsOfTheLinesIn($"1000. {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
      [XFOnUIThread] public void in_a_task() => LengthsOfTheLinesIn($"- [ ] {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
      [XFOnUIThread] public void in_a_quote() => LengthsOfTheLinesIn($"> {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
      [XFOnUIThread] public void in_a_quote_inside_three_others() => LengthsOfTheLinesIn($"> > > > {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
      [XFOnUIThread] public void in_a_list_inside_a_quote() => LengthsOfTheLinesIn($"> - {LongText}").Must().SequenceEqual(ThoseOfAParagraph);
   }

   public class a_list_inside_three_others : When_a_line_of_text_may_be_40_characters_long
   {
      const string Lists = "- a\n  - b\n    - c\n      - ";

      [XFOnUIThread] public void has_lines_that_end_where_the_view_does_when_that_is_too_narrow_for_them() => LinesInANarrowViewOf($"{Lists}{LongText}", MaxLineLength).Must().SequenceEqual(LinesInANarrowViewOf($"{Lists}{LongText}", null));

      [XFOnUIThread] public void ends_its_lines_in_the_same_places_in_a_view_aligned_to_a_side()
      {
         var view = Show($"{Lists}{LongText}");
         var stretched = LinesOf(view, LongText);
         view.View.HorizontalAlignment = HorizontalAlignment.Right;
         view.Window.RenderFrame();
         LinesOf(view, LongText).Must().SequenceEqual(stretched);
      }
   }

   [XFOnUIThread] public void code_has_lines_as_long_as_the_view_is_wide()
   {
      var line = LongText[..80];
      LinesOf(Show($"```\n{line}\n```"), line).Count.Must().Be(1);
   }

   public class a_table : When_a_line_of_text_may_be_40_characters_long
   {
      readonly ViewInAWindow _view = Show($"| a | b |\n|---|---|\n| {LongText} | end |");

      [XFOnUIThread] public void has_a_column_with_lines_of_up_to_about_40_characters() => LinesOf(_view, LongText).Count.Must().Satisfy(IsAsManyAsItTakesOfLinesOfUpTo40Characters);
      [XFOnUIThread] public void has_the_next_column_right_after_that() => _view.BoundsOf("end").Left.Must().Satisfy(it => it > LinesOf(_view, LongText).Max(line => line.Right) && it < 400);

      [XFOnUIThread] public void of_several_such_columns_is_as_wide_as_the_view() =>
         LinesOf(Show($"| a | b | c |\n|---|---|---|\n| {Sentence}{Sentence} | {Sentence}{Sentence} | {LongText} |"), LongText).Max(it => it.Right).Must().BeGreaterThan(700);
   }

   public class an_image : When_a_line_of_text_may_be_40_characters_long, IDisposable
   {
      readonly RenderTargetBitmap _picture = new(new PixelSize(5000, 60));

      public void Dispose() => _picture.Dispose();

      async Task<ViewInAWindow> ShowWithThePicture(string markdown)
      {
         var view = new ViewInAWindow(markdown) { View = { MaxLineLength = MaxLineLength, LoadImage = _ => Task.FromResult<IImage?>(_picture) } };
         await Task.Delay(50);
         view.Window.RenderFrame();
         return view;
      }

      [XFOnUIThread] public async Task is_as_wide_as_the_view() => (await ShowWithThePicture("![picture](c.png)")).BoundsOf("picture").Right.Must().Satisfy(it => Math.Abs(it - RightOfTheView) < 2);
      [XFOnUIThread] public async Task can_be_clicked_where_it_is_wider_than_text()
      {
         var view = await ShowWithThePicture("![picture](c.png)");
         view.Window.Click(view.EndOf("picture"));
         view.ClickedLinks.Must().SequenceEqual(["c.png"]);
      }

      [XFOnUIThread] public async Task is_on_a_line_of_its_own_between_text()
      {
         var view = await ShowWithThePicture("before ![picture](c.png) after");
         view.BoundsOf("before").Bottom.Must().Satisfy(it => it <= view.BoundsOf("picture").Top + 1);
         view.BoundsOf("after").Top.Must().Satisfy(it => it >= view.BoundsOf("picture").Bottom - 1);
      }
   }

   public class an_editor : When_a_line_of_text_may_be_40_characters_long
   {
      readonly EditorInAWindow _editor = new($"‸{LongText}") { Editor = { MaxLineLength = MaxLineLength } };

      [XFOnUIThread] public void has_the_caret_at_the_end_of_a_line_of_up_to_about_40_characters()
      {
         _editor.Press(PhysicalKey.End);
         _editor.Editor.Selection.Caret.Must().Satisfy(it => it is >= 30 and <= 45);
      }

      [XFOnUIThread] public void puts_the_caret_at_the_end_of_the_line_that_is_clicked_to_the_right_of()
      {
         _editor.Press(PhysicalKey.End);
         var endOfTheLine = _editor.Editor.Selection.Caret;
         _editor.Press(PhysicalKey.Home);
         _editor.Window.Click(_editor.PointInTheText(700));
         _editor.Editor.Selection.Caret.Must().Be(endOfTheLine);
      }
   }

   [XFOnUIThread] public void a_length_of_none_is_refused() => ((Action)(() => Show("a", maxLineLength: 0))).Must().Throw<ArgumentException>();
}
