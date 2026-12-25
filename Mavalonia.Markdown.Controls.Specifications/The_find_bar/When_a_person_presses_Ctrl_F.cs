using Avalonia.Input;
using Avalonia.Media;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

///<summary>In an editor with a <see cref="FindBar"/>, with nothing selected.</summary>
public class When_a_person_presses_Ctrl_F
{
   readonly EditorWithAFindBar _editor = new("alpha two\n\nbe‸ta two\n\ngamma **two**\n\ndelta");

   public When_a_person_presses_Ctrl_F() => _editor.PressCtrlF();

   [XFOnUIThread] public void the_bar_is_seen_with_the_focus_in_its_empty_box_and_says_nothing_yet() => _editor.State.Must().Be(new FindBarAsSeen("", "", PartWithTheFocus.Box));

   public class and_presses_Escape : When_a_person_presses_Ctrl_F
   {
      public and_presses_Escape() => _editor.Press(PhysicalKey.Escape);

      [XFOnUIThread] public void the_bar_is_not_seen_and_the_editor_has_the_focus() => _editor.State.Must().Be(FindBarAsSeen.Closed(PartWithTheFocus.Editor));
      [XFOnUIThread] public void the_caret_is_where_it_was() => _editor.Markdown.Must().Be("alpha two\n\nbe‸ta two\n\ngamma **two**\n\ndelta");
   }

   public class and_types_what_is_not_there : When_a_person_presses_Ctrl_F
   {
      public and_types_what_is_not_there() => _editor.Type("twofold");

      [XFOnUIThread] public void it_says_that_there_are_no_matches() => _editor.Says.Must().Be("No matches");

      [XFOnUIThread] public void F3_and_Shift_F3_leave_what_is_selected_as_it_is()
      {
         var before = _editor.Markdown;
         _editor.Press(PhysicalKey.F3).Press(PhysicalKey.F3, RawInputModifiers.Shift).Markdown.Must().Be(before);
      }
   }

   public class and_types_what_is_there_three_times : When_a_person_presses_Ctrl_F
   {
      public and_types_what_is_there_three_times() => _editor.Type("two");

      [XFOnUIThread] public void the_first_match_after_the_caret_is_selected() => _editor.Markdown.Must().Be("alpha two\n\nbeta ⟦two⟧\n\ngamma **two**\n\ndelta");
      [XFOnUIThread] public void it_says_which_match_that_is_and_how_many_there_are() => _editor.Says.Must().Be("2 of 3");
      [XFOnUIThread] public void the_focus_stays_in_the_box() => _editor.Focused.Must().Be(PartWithTheFocus.Box);
      [XFOnUIThread] public void the_others_are_highlighted() => _editor.Highlighted("alpha two", "beta two", "gamma **two**", "delta").Must().SequenceEqual(["alpha two", "gamma **two**"]);

      [XFOnUIThread] public void deleting_a_part_of_it_finds_what_is_left() => _editor.Press(PhysicalKey.Backspace, times: 2).State.Must().Be(new FindBarAsSeen("t", "3 of 5", PartWithTheFocus.Box));
      [XFOnUIThread] public void deleting_all_of_it_finds_nothing_and_says_nothing() => _editor.Press(PhysicalKey.Backspace, times: 3).State.Must().Be(new FindBarAsSeen("", "", PartWithTheFocus.Box));

      [XFOnUIThread] public void Enter_goes_to_the_next_and_from_the_last_to_the_first() => SaysAfterEach(PhysicalKey.Enter).Must().SequenceEqual(["3 of 3", "1 of 3", "2 of 3"]);
      [XFOnUIThread] public void Shift_Enter_goes_to_the_previous_and_from_the_first_to_the_last() => SaysAfterEach(PhysicalKey.Enter, RawInputModifiers.Shift).Must().SequenceEqual(["1 of 3", "3 of 3", "2 of 3"]);
      [XFOnUIThread] public void F3_goes_to_the_next_and_from_the_last_to_the_first() => SaysAfterEach(PhysicalKey.F3).Must().SequenceEqual(["3 of 3", "1 of 3", "2 of 3"]);
      [XFOnUIThread] public void Shift_F3_goes_to_the_previous_and_from_the_first_to_the_last() => SaysAfterEach(PhysicalKey.F3, RawInputModifiers.Shift).Must().SequenceEqual(["1 of 3", "3 of 3", "2 of 3"]);

      ///<summary>What the bar says after each of three presses.</summary>
      IReadOnlyList<string?> SaysAfterEach(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None) => [..Enumerable.Range(0, 3).Select(_ => _editor.Press(key, modifiers).Says)];

      [XFOnUIThread] public void Enter_leaves_the_focus_in_the_box() => _editor.Press(PhysicalKey.Enter).Focused.Must().Be(PartWithTheFocus.Box);
      [XFOnUIThread] public void Enter_selects_the_text_of_the_match_and_not_its_markup() => _editor.Press(PhysicalKey.Enter).Markdown.Must().Be("alpha two\n\nbeta two\n\ngamma **⟦two⟧**\n\ndelta");

      [XFOnUIThread] public void clicking_the_button_for_the_next_goes_there_and_leaves_the_focus_in_the_box() => _editor.ClickTheButton("Next match").State.Must().Be(new FindBarAsSeen("two", "3 of 3", PartWithTheFocus.Box));
      [XFOnUIThread] public void clicking_the_button_for_the_previous_goes_there_and_leaves_the_focus_in_the_box() => _editor.ClickTheButton("Previous match").State.Must().Be(new FindBarAsSeen("two", "1 of 3", PartWithTheFocus.Box));
      [XFOnUIThread] public void clicking_the_button_that_closes_closes_the_bar_and_returns_the_focus_to_the_editor() => _editor.ClickTheButton("Close").State.Must().Be(FindBarAsSeen.Closed(PartWithTheFocus.Editor));

      public class and_presses_Escape_after_that : and_types_what_is_there_three_times
      {
         public and_presses_Escape_after_that() => _editor.Press(PhysicalKey.Escape);

         [XFOnUIThread] public void the_bar_is_not_seen_and_the_editor_has_the_focus() => _editor.State.Must().Be(FindBarAsSeen.Closed(PartWithTheFocus.Editor));
         [XFOnUIThread] public void the_match_stays_selected() => _editor.Markdown.Must().Be("alpha two\n\nbeta ⟦two⟧\n\ngamma **two**\n\ndelta");
         [XFOnUIThread] public void nothing_is_highlighted() => _editor.Highlighted("alpha two", "beta two", "gamma **two**").Must().BeEmpty();
         [XFOnUIThread] public void F3_opens_it_again_and_goes_to_the_next_match_with_the_focus_in_the_editor() => _editor.Press(PhysicalKey.F3).State.Must().Be(new FindBarAsSeen("two", "3 of 3", PartWithTheFocus.Editor));
         [XFOnUIThread] public void Shift_F3_opens_it_again_and_goes_to_the_previous_match_with_the_focus_in_the_editor() => _editor.Press(PhysicalKey.F3, RawInputModifiers.Shift).State.Must().Be(new FindBarAsSeen("two", "1 of 3", PartWithTheFocus.Editor));
      }

      public class and_goes_to_the_start_of_the_editor : and_types_what_is_there_three_times
      {
         public and_goes_to_the_start_of_the_editor()
         {
            _editor.Editor.FocusTheView();
            _editor.Press(PhysicalKey.Home, RawInputModifiers.Control);
         }

         [XFOnUIThread] public void it_says_how_many_matches_there_are_with_none_selected() => _editor.State.Must().Be(new FindBarAsSeen("two", "3 matches", PartWithTheFocus.Editor));
         [XFOnUIThread] public void all_are_highlighted() => _editor.Highlighted("alpha two", "beta two", "gamma **two**", "delta").Must().SequenceEqual(["alpha two", "beta two", "gamma **two**"]);
         [XFOnUIThread] public void F3_goes_to_the_first_after_the_caret_and_leaves_the_focus_in_the_editor() => _editor.Press(PhysicalKey.F3).State.Must().Be(new FindBarAsSeen("two", "1 of 3", PartWithTheFocus.Editor));
         [XFOnUIThread] public void Shift_F3_goes_to_the_last_when_there_is_none_before_the_caret() => _editor.Press(PhysicalKey.F3, RawInputModifiers.Shift).State.Must().Be(new FindBarAsSeen("two", "3 of 3", PartWithTheFocus.Editor));
         [XFOnUIThread] public void Escape_closes_the_bar() => _editor.Press(PhysicalKey.Escape).State.Must().Be(FindBarAsSeen.Closed(PartWithTheFocus.Editor));
         [XFOnUIThread] public void Ctrl_F_goes_to_the_box_with_its_text_selected_to_be_typed_over() => _editor.Find("delta").State.Must().Be(new FindBarAsSeen("delta", "1 of 1", PartWithTheFocus.Box));

         [XFOnUIThread] public void a_match_that_is_typed_is_found_and_the_caret_stays_where_it_is()
         {
            _editor.Type("two ");
            (_editor.Says, _editor.Markdown).Must().Be(("4 matches", "two ‸alpha two\n\nbeta two\n\ngamma **two**\n\ndelta"));
         }

         [XFOnUIThread] public void a_match_that_is_typed_is_highlighted() => _editor.Type("two ").Highlighted("two alpha", "alpha two").Must().SequenceEqual(["two alpha", "alpha two"]);
      }

      [XFOnUIThread] public void what_another_editor_of_the_document_types_is_found_with_the_same_match_selected()
      {
         new EditorInAWindow(_editor.Editor.Document) { Editor = { Selection = new(0, 0) } }.Type("two ");
         _editor.Says.Must().Be("3 of 4");
      }

      [XFOnUIThread] public void it_finds_in_another_document_that_the_editor_is_given() => _editor.Edit(new TextDocument("two\n\none two")).Says.Must().Be("2 matches");
      [XFOnUIThread] public void it_finds_what_is_typed_in_another_document_that_the_editor_is_given()
      {
         var document = new TextDocument("one");
         _editor.Edit(document);
         document.Insert(0, "two ");
         _editor.Says.Must().Be("1 match");
      }

      [XFOnUIThread] public void it_leaves_the_highlights_of_the_application_as_they_are()
      {
         IReadOnlyList<SourceHighlight> ofTheApplication = [new(new(0, 5), Brushes.Aqua)];
         _editor.Editor.Highlights = ofTheApplication;
         _editor.Press(PhysicalKey.Enter).Press(PhysicalKey.Escape).Editor.Highlights.Must().SequenceEqual(ofTheApplication);
      }

      [XFOnUIThread] public void it_highlights_the_others_over_the_highlights_of_the_application()
      {
         _editor.Editor.Highlights = [new(new(0, _editor.Editor.Document.TextLength), Brushes.Aqua)];
         _editor.Highlighted("alpha two", "beta two", "gamma **two**", "delta").Must().SequenceEqual(["alpha two", "gamma **two**"]);
      }
   }
}
