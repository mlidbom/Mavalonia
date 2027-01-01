using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Going_from_reading_to_writing;

public static class Clicking_in_a_text
{
   public class in_a_paragraph
   {
      readonly ViewToWriteIn _view = new("one two\nthree\n\nfour");

      [XFOnUIThread] public void on_the_left_half_of_a_letter_is_before_it() => _view.AtTheStartOf("w").Must().Be("one t‸wo\nthree\n\nfour");
      [XFOnUIThread] public void on_the_right_half_of_a_letter_is_after_it() => _view.AtTheEndOf("w").Must().Be("one tw‸o\nthree\n\nfour");
      [XFOnUIThread] public void to_the_left_of_a_line_is_at_its_start() => _view.LeftOf("three").Must().Be("one two\n‸three\n\nfour");
      [XFOnUIThread] public void to_the_right_of_a_line_is_at_its_end() => _view.RightOf("one").Must().Be("one two‸\nthree\n\nfour");
      [XFOnUIThread] public void above_the_text_is_in_its_first_line() => _view.AboveTheText.Must().Be("one two‸\nthree\n\nfour");
      [XFOnUIThread] public void below_the_text_is_in_its_last_line() => _view.BelowTheText.Must().Be("one two\nthree\n\nfour‸");
      [XFOnUIThread] public void below_a_letter_of_the_last_line_is_at_that_letter() => _view.At(new Point(_view.PointOn("ur", part: 0).X, _view.View.Bounds.Height)).Must().Be("one two\nthree\n\nfo‸ur");
   }

   public class with_formatted_words
   {
      [XFOnUIThread] public void at_the_end_of_a_bold_word_is_before_its_markup_so_that_what_is_typed_there_is_bold() => new ViewToWriteIn("a **b** c").AtTheEndOf("b").Must().Be("a **b‸** c");
      [XFOnUIThread] public void at_the_start_of_a_bold_word_is_before_its_markup_so_that_what_is_typed_there_is_not_bold() => new ViewToWriteIn("a **b** c").AtTheStartOf("b").Must().Be("a ‸**b** c");
      [XFOnUIThread] public void at_the_end_of_code_is_in_the_code() => new ViewToWriteIn("a `b` c").AtTheEndOf("b").Must().Be("a `b‸` c");
      [XFOnUIThread] public void at_the_end_of_a_link_is_in_its_text() => new ViewToWriteIn("a [b](c) d").AtTheEndOf("b").Must().Be("a [b‸](c) d");
      [XFOnUIThread] public void after_an_entity_is_after_all_of_it() => new ViewToWriteIn("a &amp; b").AtTheEndOf("&").Must().Be("a &amp;‸ b");
   }

   public class in_a_list
   {
      readonly ViewToWriteIn _view = new("- a\n- b\n  1. c");

      [XFOnUIThread] public void on_the_marker_of_an_item_is_at_the_start_of_its_text() => _view.LeftOf("b").Must().Be("- a\n- ‸b\n  1. c");
      [XFOnUIThread] public void in_an_item_of_a_list_in_it_is_there() => _view.AtTheEndOf("c").Must().Be("- a\n- b\n  1. c‸");
   }

   public class in_a_table
   {
      readonly ViewToWriteIn _view = new("| A | B |\n|---|---|\n| c | **d** |\n|  | e |");

      [XFOnUIThread] public void at_the_end_of_a_cell_is_in_that_cell() => _view.AtTheEndOf("c").Must().Be("| A | B |\n|---|---|\n| c‸ | **d** |\n|  | e |");
      [XFOnUIThread] public void at_the_end_of_bold_text_in_a_cell_is_before_its_markup() => _view.AtTheEndOf("d").Must().Be("| A | B |\n|---|---|\n| c | **d‸** |\n|  | e |");
      [XFOnUIThread] public void in_a_cell_without_text_is_in_that_cell() => _view.LeftOf("e").Must().Be("| A | B |\n|---|---|\n| c | **d** |\n| ‸ | e |");
   }

   public class in_code
   {
      readonly ViewToWriteIn _view = new("```csharp\none\n\n  two\n```");

      [XFOnUIThread] public void on_a_letter_is_there() => _view.AtTheStartOf("wo").Must().Be("```csharp\none\n\n  t‸wo\n```");
      [XFOnUIThread] public void to_the_left_of_a_line_is_before_its_indentation() => _view.LeftOf("two").Must().Be("```csharp\none\n\n‸  two\n```");
      [XFOnUIThread] public void on_a_line_without_text_is_on_that_line() => _view.At(new Point(50, (_view.BoundsOf("one").Bottom + _view.BoundsOf("two").Top) / 2)).Must().Be("```csharp\none\n‸\n  two\n```");
      [XFOnUIThread] public void below_it_is_at_the_end_of_its_last_line() => _view.BelowTheText.Must().Be("```csharp\none\n\n  two‸\n```");
   }

   public class in_a_view_that_is_not_laid_out
   {
      [XFOnUIThread] public void is_somewhere_in_the_text() => new MarkdownView { Markdown = "a **b** c" }.GetOffsetAt(new Point(5, 5)).Must().Satisfy(it => it is >= 0 and <= 9);

      [XFOnUIThread] public void since_its_text_was_set_is_in_that_text() => new ViewToWriteIn("a") { View = { Markdown = "a b\n\nc" } }.RightOf("a").Must().Be("a b‸\n\nc");
   }
}
