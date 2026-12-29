using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

public abstract class The_menu_that_Alt_Enter_opens
{
   static EditorThatChecksTheSpelling AltEnterIn(string markdown, bool inTheSource = false) => new EditorThatChecksTheSpelling(markdown, inTheSource).PressAltEnter();

   public class is_opened : The_menu_that_Alt_Enter_opens
   {
      static bool With(string markdown, bool inTheSource = false) => AltEnterIn(markdown, inTheSource).Menu is not null;

      [XFOnUIThread] public void in_a_misspelled_word() => With("one t‸eh two").Must().BeTrue();
      [XFOnUIThread] public void at_the_start_of_a_misspelled_word() => With("one ‸teh two").Must().BeTrue();
      [XFOnUIThread] public void at_the_end_of_a_misspelled_word() => With("one teh‸ two").Must().BeTrue();
      [XFOnUIThread] public void at_the_start_of_a_bold_misspelled_word() => With("one ‸**teh** two").Must().BeTrue();
      [XFOnUIThread] public void with_a_misspelled_word_selected() => With("one ⟦teh⟧ two").Must().BeTrue();
      [XFOnUIThread] public void in_a_misspelled_word_in_the_source_view() => With("one t‸eh two", inTheSource: true).Must().BeTrue();
      [XFOnUIThread] public void not_in_a_word_that_is_right() => With("o‸ne teh").Must().BeFalse();
      [XFOnUIThread] public void not_with_more_than_the_misspelled_word_selected() => With("⟦one teh⟧").Must().BeFalse();
      [XFOnUIThread] public void not_between_words() => With("teh ‸ teh").Must().BeFalse();
      [XFOnUIThread] public void at_a_word_that_was_just_typed() => new EditorThatChecksTheSpelling("‸").Type("one teh").PressAltEnter().Menu.Must().NotBeNull();
      [XFOnUIThread] public void not_at_a_word_that_was_just_typed_and_is_right() => new EditorThatChecksTheSpelling("‸").Type("teh one").PressAltEnter().Menu.Must().BeNull();
      [XFOnUIThread] public void not_in_an_editor_without_a_spell_checker()
      {
         var editor = new EditorThatChecksTheSpelling("t‸eh");
         editor.Editor.SpellChecker = null;
         editor.PressAltEnter().Menu.Must().BeNull();
      }

      [XFOnUIThread] public void by_the_keys_that_the_application_has_chosen_instead()
      {
         var editor = new EditorThatChecksTheSpelling("t‸eh") { Editor = { FixSpellingGesture = new KeyGesture(Key.F2) } };
         var openedByAltEnter = editor.PressAltEnter().Menu is not null;
         new { openedByAltEnter, openedByF2 = editor.Press(PhysicalKey.F2).Menu is not null }.Must().Satisfy(it => !it.openedByAltEnter && it.openedByF2);
      }

      [XFOnUIThread] public void once_a_slow_spell_checker_has_answered()
      {
         var editor = new EditorThatChecksTheSpelling("t‸eh");
         editor.SpellChecker.HoldTheAnswers();
         var openedBefore = editor.PressAltEnter().Menu is not null;
         new { openedBefore, openedAfter = editor.Do(editor.SpellChecker.GiveTheAnswers).Menu is not null }.Must().Satisfy(it => !it.openedBefore && it.openedAfter);
      }

      [XFOnUIThread] public void not_when_the_person_has_gone_on_before_a_slow_spell_checker_answers()
      {
         var editor = new EditorThatChecksTheSpelling("t‸eh one");
         editor.SpellChecker.HoldTheAnswers();
         editor.PressAltEnter().Press(PhysicalKey.End).Do(editor.SpellChecker.GiveTheAnswers).Menu.Must().BeNull();
      }
   }

   public class Has : The_menu_that_Alt_Enter_opens
   {
      static IReadOnlyList<string> Sections(string markdown) => AltEnterIn(markdown).Menu!.Sections;

      [XFOnUIThread] public void the_suggestions_and_Add_to_dictionary() => Sections("t‸eh").Must().SequenceEqual(["the, ten", "Add to dictionary"]);
      [XFOnUIThread] public void no_more_than_ten_suggestions() => Sections("w‸rod")[0].Split(", ").Must().HaveCount(10);
      [XFOnUIThread] public void a_line_that_says_that_there_are_no_suggestions() => Sections("a‸igent").Must().SequenceEqual(["No suggestions", "Add to dictionary"]);
      [XFOnUIThread] public void looks_like_this() => AltEnterIn("w‸rod").Menu!.RenderFrame().SaveForInspectionAs("The menu that Alt+Enter opens");
   }

   public class lets_a_person_choose : The_menu_that_Alt_Enter_opens
   {
      static string Pressing(params PhysicalKey[] keys) => keys.Aggregate(AltEnterIn("w‸rod"), (editor, key) => editor.Press(key)).Markdown;

      [XFOnUIThread] public void the_first_with_Enter() => Pressing(PhysicalKey.Enter).Must().Be("word‸");
      [XFOnUIThread] public void the_second_with_an_arrow_and_Enter() => Pressing(PhysicalKey.ArrowDown, PhysicalKey.Enter).Must().Be("rod‸");
      [XFOnUIThread] public void the_first_with_1() => Pressing(PhysicalKey.Digit1).Must().Be("word‸");
      [XFOnUIThread] public void the_third_with_3() => Pressing(PhysicalKey.Digit3).Must().Be("wood‸");
      [XFOnUIThread] public void the_third_with_3_on_the_numeric_keypad() => Pressing(PhysicalKey.NumPad3).Must().Be("wood‸");
      [XFOnUIThread] public void the_tenth_with_0() => Pressing(PhysicalKey.Digit0).Must().Be("ward‸");
      [XFOnUIThread] public void none_with_the_number_of_none() => AltEnterIn("t‸eh").Press(PhysicalKey.Digit3).Must().Satisfy(it => it.Markdown == "t‸eh" && it.Menu != null);

      [XFOnUIThread] public void Add_to_dictionary_with_A()
      {
         var editor = AltEnterIn("t‸eh one").Press(PhysicalKey.A);
         new { editor.Menu, editor.Markdown, Marked = editor.Marked("teh") }.Must().Satisfy(it => it.Menu == null && it.Markdown == "t‸eh one" && it.Marked.Count == 0);
      }
   }

   public class leaves_the_keys_to_the_application : The_menu_that_Alt_Enter_opens
   {
      static bool GetsTheKeys(string markdown)
      {
         var editor = new EditorThatChecksTheSpelling(markdown);
         var getsThem = false;
         ((Avalonia.Controls.Control)editor.Editor.Parent!).KeyDown += (_, press) => getsThem |= press is { Key: Key.Enter, KeyModifiers: KeyModifiers.Alt };
         editor.PressAltEnter();
         return getsThem;
      }

      [XFOnUIThread] public void in_a_word_that_is_right() => GetsTheKeys("o‸ne").Must().BeTrue();
      [XFOnUIThread] public void between_words() => GetsTheKeys("one ‸ two").Must().BeTrue();
      [XFOnUIThread] public void but_not_in_a_misspelled_word() => GetsTheKeys("t‸eh").Must().BeFalse();
   }
}
