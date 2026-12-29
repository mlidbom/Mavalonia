using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_the_IDE_checks_the_spelling : EditorsOfASimulatedIde
{
   public When_the_IDE_checks_the_spelling() : base("one teh two", checksSpelling: true) {}

   [XFOnUIThread] public void it_is_asked_about_the_words_of_the_document() => Ide.WordsAskedAbout.Must().SequenceEqual(["one", "teh", "two"]);

   [XFOnUIThread] public void it_is_asked_about_a_word_that_is_typed_once_the_caret_leaves_it()
   {
      PutTheCaretAt("one teh two".Length);
      Type(" three");
      var whileItIsTyped = Ide.WordsAskedAbout.Contains("three");
      Type(" ");
      new { whileItIsTyped, afterwards = Ide.WordsAskedAbout.Contains("three") }.Must().Satisfy(it => !it.whileItIsTyped && it.afterwards);
   }

   public class and_a_person_presses_Alt_Enter_in_a_misspelled_word : When_the_IDE_checks_the_spelling
   {
      public and_a_person_presses_Alt_Enter_in_a_misspelled_word()
      {
         PutTheCaretAt("one t".Length);
         Press(PhysicalKey.Enter, RawInputModifiers.Alt);
      }

      [XFOnUIThread] public void the_IDE_is_not_given_the_keys() => Ide.Heard.Must().BeEmpty();

      [XFOnUIThread] public void and_the_number_of_a_suggestion_the_document_of_the_IDE_has_that_instead()
      {
         Press(PhysicalKey.Digit2);
         Ide.Text.Must().Be("one ten two");
      }

      public class and_adds_it_to_the_dictionary : and_a_person_presses_Alt_Enter_in_a_misspelled_word
      {
         public and_adds_it_to_the_dictionary() => Press(PhysicalKey.A);

         [XFOnUIThread] public void the_IDE_has_it_there() => Ide.Misspelled.Must().BeEmpty();
         [XFOnUIThread] public void the_IDE_is_asked_about_all_the_words_anew() => Ide.WordsAskedAbout.Must().SequenceEqual(["one", "teh", "two", "one", "teh", "two"]);
      }
   }

   public class and_a_person_presses_Alt_Enter_in_a_word_that_is_right : When_the_IDE_checks_the_spelling
   {
      [XFOnUIThread] public void the_IDE_is_given_the_keys()
      {
         PutTheCaretAt(1);
         Press(PhysicalKey.Enter, RawInputModifiers.Alt);
         KeysGivenToTheIde.Must().Contain("+Return");
      }
   }
}

public class When_the_IDE_does_not_check_the_spelling() : EditorsOfASimulatedIde("one teh two")
{
   [XFOnUIThread] public void it_is_not_asked_about_any_words()
   {
      ExchangeMessages();
      Ide.WordsAskedAbout.Must().BeEmpty();
   }
}
