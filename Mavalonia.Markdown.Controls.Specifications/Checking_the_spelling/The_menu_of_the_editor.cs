using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.TestaloniaBX;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

///<summary>The menu that the right button and the menu key open.</summary>
public class The_menu_of_the_editor
{
   static IReadOnlyList<string> SectionsIn(string markdown, bool inTheSource = false) => new SpellCheckingEditor(markdown, inTheSource).OpenTheWholeMenu().Sections;

   [XFOnUIThread] public void starts_with_the_suggestions_and_Add_to_dictionary_in_a_misspelled_word() => SectionsIn("t‸eh").Take(3).ToList().Must().SequenceEqual(["the, ten", "Add to dictionary", "Cut, Copy, Copy as markdown, Paste, Paste as text, Paste as quote"]);
   [XFOnUIThread] public void starts_with_them_in_the_source_view_too() => SectionsIn("t‸eh", inTheSource: true).Take(2).ToList().Must().SequenceEqual(["the, ten", "Add to dictionary"]);
   [XFOnUIThread] public void has_none_in_a_word_that_is_right() => SectionsIn("o‸ne teh")[0].Must().Be("Cut, Copy, Copy as markdown, Paste, Paste as text, Paste as quote");
   [XFOnUIThread] public void has_none_in_the_address_of_a_link_in_the_source_view() => SectionsIn("[teh](a.‸md)", inTheSource: true)[0].Must().Be("Cut, Copy, Paste, Paste as text, Paste as quote");
   [XFOnUIThread] public void looks_like_this() => new SpellCheckingEditor("w‸rod").OpenTheWholeMenu().RenderFrame().SaveForInspectionAs("The menu of an editor at a misspelled word");

   [XFOnUIThread] public void starts_with_the_suggestions_for_the_word_that_the_right_button_is_pressed_on()
   {
      var editor = new SpellCheckingEditor("teh one‸");
      editor.Do(() => editor.Window.RightClick(new Avalonia.Point(20, 18))).Menu.Sections[0].Must().Be("the, ten");
   }

   [XFOnUIThread] public void corrects_the_word()
   {
      var editor = new SpellCheckingEditor("one t‸eh two");
      editor.OpenTheWholeMenu().Choose("ten");
      editor.Markdown.Must().Be("one ten‸ two");
   }

   [XFOnUIThread] public void corrects_the_word_by_its_number()
   {
      var editor = new SpellCheckingEditor("one t‸eh two");
      editor.OpenTheWholeMenu();
      editor.Press(PhysicalKey.Digit2);
      new { editor.Markdown, editor.IsMenuOpen }.Must().Satisfy(it => it is { Markdown: "one ten‸ two", IsMenuOpen: false });
   }

   [XFOnUIThread] public void adds_the_word_to_the_dictionary()
   {
      var editor = new SpellCheckingEditor("one t‸eh two");
      editor.OpenTheWholeMenu().Choose("Add to dictionary");
      editor.Marked("teh").Must().BeEmpty();
   }

   [XFOnUIThread] public void shows_the_suggestions_of_a_slow_spell_checker_once_it_has_answered()
   {
      var editor = new SpellCheckingEditor("t‸eh");
      editor.SpellChecker.HoldAnswers();
      var menu = editor.OpenTheWholeMenu();
      var before = menu.Sections[0];
      editor.Do(editor.SpellChecker.ReleaseAnswers);
      new { before, after = menu.Sections[0] }.Must().Satisfy(it => it is { before: "Looking for suggestions…", after: "the, ten" });
   }

   [XFOnUIThread] public void lets_the_application_add_an_item_to_the_section()
   {
      var editor = new SpellCheckingEditor("t‸eh");
      editor.Editor.MenuOpening += (_, menu) => menu.Spelling!.Add(new MenuItem { Header = "Ignore" });
      editor.OpenTheWholeMenu().Sections.Take(2).ToList().Must().SequenceEqual(["the, ten", "Add to dictionary, Ignore"]);
   }
}
