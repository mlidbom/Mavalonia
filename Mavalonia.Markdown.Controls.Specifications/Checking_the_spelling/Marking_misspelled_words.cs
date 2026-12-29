using Avalonia.Input;
using Avalonia.Styling;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

public abstract class Marking_misspelled_words
{
   static SpellCheckingEditor Editor(string markdown, bool inTheSource = false) => new(markdown, inTheSource);

   static void Look(ThemeVariant theme, bool inTheSource)
   {
      var editor = Editor("# A teh in a heading\n\nA paragraph with teh, **recieve** and [a link to teh page](a.md), and `teh` in code.\n\n- An item with wrod\n\n> A quote with aigent\n\n‸", inTheSource);
      editor.Window.Theme = theme;
      editor.Window.RenderFrame().SaveForInspectionAs($"Misspelled words in the {(inTheSource ? "source" : "rendered")} view, {theme}");
   }

   public class in_the_rendered_view : Marking_misspelled_words
   {
      [XFOnUIThread] public void marks_them() => Editor("one teh two recieve three‸").Marked("one", "teh", "two", "recieve", "three").Must().SequenceEqual(["teh", "recieve"]);
      [XFOnUIThread] public void marks_one_that_is_partly_bold() => Editor("one t**e**h two‸").Marked("t**e**h", "two").Must().SequenceEqual(["t**e**h"]);
      [XFOnUIThread] public void looks_like_this() => Look(ThemeVariant.Light, inTheSource: false);
      [XFOnUIThread] public void looks_like_this_in_the_dark() => Look(ThemeVariant.Dark, inTheSource: false);
   }

   public class in_the_source_view : Marking_misspelled_words
   {
      static SpellCheckingEditor Source(string markdown) => Editor(markdown, inTheSource: true);

      [XFOnUIThread] public void marks_them() => Source("one teh two recieve three‸").Marked("one", "teh", "two", "recieve", "three").Must().SequenceEqual(["teh", "recieve"]);
      [XFOnUIThread] public void does_not_mark_one_while_it_is_typed() => Source("one ‸").Type("teh").Marked("teh").Must().BeEmpty();
      [XFOnUIThread] public void marks_one_that_is_typed_once_the_caret_leaves_it() => Source("one ‸").Type("teh ").Marked("teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void marks_one_that_is_typed_once_the_caret_is_moved_out_of_it() => Source("one ‸").Type("teh").Press(PhysicalKey.Home).Marked("one", "teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void marks_one_in_a_cell_of_a_table_once_a_space_is_typed_after_it() => Source("| ‸ | two |\n|---|---|").Type("teh ").Marked("teh", "two").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void still_marks_one_that_the_caret_is_put_in() => Source("one teh two‸").GoTo("one t‸eh two").Marked("teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void looks_like_this() => Look(ThemeVariant.Light, inTheSource: true);
      [XFOnUIThread] public void looks_like_this_in_the_dark() => Look(ThemeVariant.Dark, inTheSource: true);
   }

   public class while_a_person_types : Marking_misspelled_words
   {
      [XFOnUIThread] public void does_not_mark_the_word_that_they_type() => Editor("one ‸").Type("teh").Marked("teh").Must().BeEmpty();
      [XFOnUIThread] public void does_not_ask_about_the_word_that_they_type() => Editor("one ‸").Type("teh").SpellChecker.Asked.Must().SequenceEqual(["one"]);
      [XFOnUIThread] public void marks_it_once_the_caret_leaves_it() => Editor("one ‸").Type("teh ").Marked("teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void marks_it_once_the_caret_is_moved_out_of_it() => Editor("one ‸").Type("teh").Press(PhysicalKey.Home).Marked("one", "teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void still_marks_it_when_the_caret_comes_back_to_it() => Editor("one ‸").Type("teh").Press(PhysicalKey.Home).Press(PhysicalKey.End).Marked("teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void still_marks_one_that_the_caret_is_put_in() => Editor("one teh two‸").GoTo("one t‸eh two").Marked("teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void no_longer_marks_one_that_they_change() => Editor("one teh two‸").GoTo("one teh‸ two").Type("n").Marked("tehn").Must().BeEmpty();
      [XFOnUIThread] public void still_marks_one_after_what_they_type() => Editor("‸ one teh").Type("two").Marked("two", "one", "teh").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void still_does_not_mark_the_word_that_they_type_when_somebody_else_edits_the_text_before_it()
      {
         var editor = Editor("one two ‸").Type("teh");
         editor.Do(() => editor.Editor.Document.Insert(0, "three ")).Marked("teh").Must().BeEmpty();
      }

      [XFOnUIThread] public void marks_one_in_a_cell_of_a_table_once_a_space_is_typed_after_it() => Editor("| ‸ | two |\n|---|---|").Type("teh ").Marked("teh", "two").Must().SequenceEqual(["teh"]);
      [XFOnUIThread] public void does_not_mark_the_word_that_they_type_in_bold() => Editor("one ‸").Press(PhysicalKey.B, RawInputModifiers.Control).Type("teh").Marked("teh").Must().BeEmpty();
      [XFOnUIThread] public void marks_one_that_they_delete_a_part_of_once_the_caret_leaves_it() => Editor("one tehn‸ two").Press(PhysicalKey.Backspace).Press(PhysicalKey.Home).Marked("teh").Must().SequenceEqual(["teh"]);
   }

   public class before_the_spell_checker_has_answered : Marking_misspelled_words
   {
      [XFOnUIThread] public void still_marks_those_that_it_was_asked_about_before_where_they_are_now()
      {
         var editor = Editor("‸one teh two");
         editor.SpellChecker.HoldAnswers();
         editor.Type("three ").Marked("three", "one", "teh", "two").Must().SequenceEqual(["teh"]);
      }

      [XFOnUIThread] public void still_marks_those_that_it_is_asked_about_anew_while_a_person_types()
      {
         var editor = Editor("teh recieve one‸");
         editor.SpellChecker.HoldAnswers();
         editor.Do(() => editor.SpellChecker.AddToDictionary("recieve")).Type("s").Marked("teh", "recieve", "ones").Must().SequenceEqual(["teh", "recieve"]);
      }

      [XFOnUIThread] public void marks_the_others_once_it_has()
      {
         var editor = Editor("one‸");
         editor.SpellChecker.HoldAnswers();
         editor.Type(" teh two").Do(editor.SpellChecker.ReleaseAnswers).Marked("one", "teh").Must().SequenceEqual(["teh"]);
      }
   }

   public class Stops : Marking_misspelled_words
   {
      [XFOnUIThread] public void when_the_word_is_added_to_the_dictionary() => MarkedAfter(it => it.SpellChecker.AddToDictionary("teh")).Must().SequenceEqual(["recieve"]);
      [XFOnUIThread] public void when_the_editor_has_no_spell_checker_any_more() => MarkedAfter(it => it.Editor.SpellChecker = null).Must().BeEmpty();

      IReadOnlyList<string> MarkedAfter(Action<SpellCheckingEditor> action)
      {
         var editor = Editor("teh recieve one‸");
         return editor.Do(() => action(editor)).Marked("teh", "recieve");
      }
   }

   public class goes_on : Marking_misspelled_words
   {
      [XFOnUIThread] public void in_another_document()
      {
         var editor = Editor("one‸");
         editor.Do(() => editor.Editor.Document = new TextDocument("teh two")).Marked("teh", "two").Must().SequenceEqual(["teh"]);
      }

      [XFOnUIThread] public void in_the_other_view()
      {
         var editor = Editor("teh one‸");
         editor.Do(() => editor.Editor.ShowsSource = true).Marked("teh", "one").Must().SequenceEqual(["teh"]);
      }

      [XFOnUIThread] public void after_the_editor_was_out_of_the_window_for_a_while()
      {
         var editor = Editor("teh one‸");
         editor.Do(() => editor.Window.Content = new Avalonia.Controls.Panel()).Do(() => editor.Window.Content = editor.Editor).Marked("teh", "one").Must().SequenceEqual(["teh"]);
      }

      [XFOnUIThread] public void where_somebody_else_changes_the_document()
      {
         var editor = Editor("one‸");
         editor.Do(() => editor.Editor.Document.Insert(0, "teh ")).Marked("teh", "one").Must().SequenceEqual(["teh"]);
      }
   }
}
