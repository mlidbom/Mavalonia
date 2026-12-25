using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Included_code;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

public class What_it_finds
{
   ///<summary>What is selected as <paramref name="text"/> is typed in the bar, with the caret at the start before.</summary>
   static string Finding(string text, string markdown, bool showsSource = false) => new EditorWithAFindBar("‸" + markdown, showsSource).Find(text).Markdown;

   [XFOnUIThread] public void is_text_with_other_letters_upper_or_lower_case() => Finding("TWO", "one Two").Must().Be("one ⟦Two⟧");
   [XFOnUIThread] public void is_a_part_of_a_word() => Finding("w", "one two").Must().Be("one t⟦w⟧o");
   [XFOnUIThread] public void is_text_that_would_be_a_pattern_elsewhere() => Finding("a.*(b", "axx(b a.*(b").Must().Be("axx(b ⟦a.*(b⟧");
   [XFOnUIThread] public void is_text_that_goes_on_to_the_next_line() => Finding("one two", "a one\ntwo b").Must().Be("a ⟦one\ntwo⟧ b");
   [XFOnUIThread] public void is_text_with_markup_inside_it_that_is_not_seen() => Finding("two b", "a **two** b").Must().Be("a **⟦two** b⟧");
   [XFOnUIThread] public void is_not_the_markup_in_the_rendered_view() => Finding("**", "a **two** b").Must().Be("‸a **two** b");
   [XFOnUIThread] public void is_the_markup_in_the_source_view() => Finding("**", "a **two** b", showsSource: true).Must().Be("a ⟦**⟧two** b");
   [XFOnUIThread] public void is_no_line_break_between_two_paragraphs_that_nothing_is_selected_of() => new EditorWithAFindBar("‸one\n\ntwo three").Find(" ").Says.Must().Be("1 of 1");
   [XFOnUIThread] public void is_a_space_in_a_cell_of_a_table() => Finding("b c", "| a | b c |\n|---|---|").Must().Be("| a | ⟦b c⟧ |\n|---|---|");

   [XFOnUIThread] public void is_found_anew_when_the_application_has_lines_include_code_which_are_shown_as_they_are_written()
   {
      var editor = new EditorWithAFindBar("‸[!code[Main](shop.cs)]").Find("shop");
      var before = editor.Says;
      editor.Editor.CodeFiles = ACodeFile.InMemory;
      HeadlessWindow.DoWhatIsPending();
      (before, editor.Says).Must().Be(("No matches", "1 match"));
   }

   public class as_the_view_is_switched
   {
      readonly EditorWithAFindBar _editor = new EditorWithAFindBar("‸one **two**\n\n**tw**o").Find("two");

      [XFOnUIThread] public void is_what_the_rendered_view_shows_at_first() => _editor.Says.Must().Be("1 of 2");

      public class to_the_source : as_the_view_is_switched
      {
         public to_the_source()
         {
            _editor.Editor.ShowsSource = true;
            HeadlessWindow.DoWhatIsPending();
         }

         [XFOnUIThread] public void is_what_the_source_has_with_the_same_match_selected() => _editor.Says.Must().Be("1 of 1");
         [XFOnUIThread] public void is_highlighted_there_once_it_is_no_longer_selected()
         {
            _editor.Editor.Selection = new(0, 0);
            _editor.Highlighted("**two**", "**tw**o").Must().SequenceEqual(["**two**"]);
         }

         [XFOnUIThread] public void is_what_the_rendered_view_shows_as_that_is_shown_again()
         {
            _editor.Editor.ShowsSource = false;
            _editor.Says.Must().Be("1 of 2");
         }

         [XFOnUIThread] public void is_what_is_typed_there_too()
         {
            _editor.Editor.FocusTheView();
            _editor.Press(PhysicalKey.End, RawInputModifiers.Control).Type("two").Says.Must().Be("2 matches");
         }

         [XFOnUIThread] public void is_highlighted_no_more_once_Escape_is_pressed_in_the_editor()
         {
            _editor.Editor.FocusTheView();
            _editor.Press(PhysicalKey.Escape).State.Must().Be(FindBarAsSeen.Closed(PartWithTheFocus.Editor));
         }

         [XFOnUIThread] public void is_gone_to_with_F3_from_the_editor_too()
         {
            _editor.Editor.FocusTheView();
            _editor.Press(PhysicalKey.Home, RawInputModifiers.Control).Press(PhysicalKey.F3).State.Must().Be(new FindBarAsSeen("two", "1 of 1", PartWithTheFocus.Editor));
         }
      }
   }

   ///<summary>The bar is above the editor, which gets lower as it opens.</summary>
   public class far_down_a_long_document
   {
      [XFOnUIThread] public void is_scrolled_to_in_the_rendered_view() => IsTheMatchSeen(showsSource: false).Must().BeTrue();
      [XFOnUIThread] public void is_scrolled_to_in_the_source_view() => IsTheMatchSeen(showsSource: true).Must().BeTrue();

      static bool IsTheMatchSeen(bool showsSource)
      {
         var editor = new EditorWithAFindBar("‸" + string.Join("\n\n", Enumerable.Range(0, 100).Select(it => $"paragraph {it}")), showsSource).Find("paragraph 90");
         HeadlessWindow.DoWhatIsPending();
         return new Rect(editor.Editor.Bounds.Size).Contains(editor.Editor.CaretRectangle);
      }
   }
}
