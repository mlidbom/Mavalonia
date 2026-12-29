using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

public class Correcting_a_misspelled_word
{
   ///<summary>What is written once the first suggestion is chosen, with Alt+Enter and Enter.</summary>
   static string Corrected(string markdown, bool inTheSource = false) => new EditorThatChecksTheSpelling(markdown, inTheSource).PressAltEnter().Press(PhysicalKey.Enter).Markdown;

   public class Puts : Correcting_a_misspelled_word
   {
      [XFOnUIThread] public void the_suggestion_in_place_of_it_and_the_caret_after_it() => Corrected("one t‸eh two").Must().Be("one the‸ two");
      [XFOnUIThread] public void the_suggestion_in_place_of_it_and_the_caret_after_it_in_the_source_view() => Corrected("one t‸eh two", inTheSource: true).Must().Be("one the‸ two");
      [XFOnUIThread] public void the_suggestion_in_place_of_it_when_it_is_selected() => Corrected("one ⟦teh⟧ two").Must().Be("one the‸ two");
      [XFOnUIThread] public void a_suggestion_of_two_words() => Corrected("alot‸ of").Must().Be("a lot‸ of");
      [XFOnUIThread] public void letters_that_are_missing() => Corrected("‸ello").Must().Be("hello‸");
      [XFOnUIThread] public void nothing_in_place_of_letters_that_are_too_many() => Corrected("bookk‸ one").Must().Be("book‸ one");
      [XFOnUIThread] public void the_suggestion_in_a_cell_of_a_table() => Corrected("| one | teh‸ |\n|---|---|").Must().Be("| one | the‸ |\n|---|---|");
   }

   public class Keeps : Correcting_a_misspelled_word
   {
      [XFOnUIThread] public void it_bold() => Corrected("one **t‸eh** two").Must().Be("one **the‸** two");
      [XFOnUIThread] public void it_bold_when_its_first_letter_is_another() => Corrected("one **k‸at** two").Must().Be("one **cat‸** two");
      [XFOnUIThread] public void it_bold_when_its_first_letter_is_missing() => Corrected("one **e‸llo** two").Must().Be("one **hello‸** two");
      [XFOnUIThread] public void it_bold_in_the_source_view() => Corrected("one **k‸at** two", inTheSource: true).Must().Be("one **cat‸** two");
      [XFOnUIThread] public void what_is_bold_of_it_bold() => Corrected("rec**ieve‸** one").Must().Be("rec**eive‸** one");
      [XFOnUIThread] public void the_link_that_it_is_in() => Corrected("[to t‸eh page](a.md)").Must().Be("[to the‸ page](a.md)");
   }

   public class is_undone : Correcting_a_misspelled_word
   {
      static string Undone(string typed, bool inTheSource) =>
         new EditorThatChecksTheSpelling("‸", inTheSource).Type(typed).PressAltEnter().Press(PhysicalKey.Enter).Press(PhysicalKey.Z, RawInputModifiers.Control).Editor.Document.Text;

      [XFOnUIThread] public void as_one_step_apart_from_the_typing_before_it() => Undone("one teh", inTheSource: false).Must().Be("one teh");
      [XFOnUIThread] public void as_one_step_apart_from_the_typing_before_it_in_the_source_view() => Undone("one teh", inTheSource: true).Must().Be("one teh");
   }

   public class lets_the_person_go_on : Correcting_a_misspelled_word
   {
      [XFOnUIThread] public void typing() => new EditorThatChecksTheSpelling("teh‸").PressAltEnter().Press(PhysicalKey.Enter).Type(" one").Markdown.Must().Be("the one‸");
      [XFOnUIThread] public void typing_in_the_source_view() => new EditorThatChecksTheSpelling("teh‸", inTheSource: true).PressAltEnter().Press(PhysicalKey.Enter).Type(" one").Markdown.Must().Be("the one‸");
      [XFOnUIThread] public void typing_when_they_leave_the_menu_with_Escape() => new EditorThatChecksTheSpelling("teh‸").PressAltEnter().Press(PhysicalKey.Escape).Type(" one").Markdown.Must().Be("teh one‸");
   }

   [XFOnUIThread] public void does_nothing_when_somebody_else_has_changed_the_word_meanwhile()
   {
      var editor = new EditorThatChecksTheSpelling("one t‸eh two").PressAltEnter();
      editor.Do(() => editor.Editor.Document.Replace(4, 3, "tech")).Press(PhysicalKey.Enter).Editor.Document.Text.Must().Be("one tech two");
   }
}
