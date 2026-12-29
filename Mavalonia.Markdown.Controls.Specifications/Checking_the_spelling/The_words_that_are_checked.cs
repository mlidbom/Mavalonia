using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

public abstract class The_words_that_are_checked
{
   ///<summary>The words that the spell checker is asked about when an editor of <paramref name="markdown"/> is shown, with the caret at its end.</summary>
   static IReadOnlyList<string> In(string markdown, bool inTheSource = false) => new SpellCheckingEditor($"{markdown}‸", inTheSource).SpellChecker.Asked;

   public class are_those_of : The_words_that_are_checked
   {
      [XFOnUIThread] public void paragraphs_headings_and_the_items_of_lists() => In("# one\n\ntwo three\n\n- four\n- [ ] five").Must().SequenceEqual(["one", "two", "three", "four", "five"]);
      [XFOnUIThread] public void tables() => In("| one | two |\n|---|---|\n| three | four |").Must().SequenceEqual(["one", "two", "three", "four"]);
      [XFOnUIThread] public void links() => In("[one two](https://a.b)").Must().SequenceEqual(["one", "two"]);
      [XFOnUIThread] public void the_source_view_too_without_its_markup() => In("# one\n\n**two** `three` [four](five.md)", inTheSource: true).Must().SequenceEqual(["one", "two", "four"]);
   }

   public class are_without : The_words_that_are_checked
   {
      [XFOnUIThread] public void the_markup_inside_them() => In("re**cie**ve").Must().SequenceEqual(["recieve"]);
      [XFOnUIThread] public void punctuation_around_them() => In("(one), \"two\"; 'three'! four-five—six…").Must().SequenceEqual(["one", "two", "three", "four", "five", "six"]);
      [XFOnUIThread] public void those_that_were_asked_about_already() => In("one two one").Must().SequenceEqual(["one", "two"]);
   }

   public class are_with : The_words_that_are_checked
   {
      [XFOnUIThread] public void either_kind_of_apostrophe_inside_them() => In("don't isn’t").Must().SequenceEqual(["don't", "isn’t"]);
      [XFOnUIThread] public void their_first_capital() => In("One two").Must().SequenceEqual(["One", "two"]);
      [XFOnUIThread] public void the_letters_of_other_languages_that_are_written_in_Latin_ones() => In("användargränssnitt café").Must().SequenceEqual(["användargränssnitt", "café"]);
   }

   public class are_not : The_words_that_are_checked
   {
      [XFOnUIThread] public void code_in_text() => In("one `two three` four").Must().SequenceEqual(["one", "four"]);
      [XFOnUIThread] public void letters_right_beside_code() => In("`one`ing two").Must().SequenceEqual(["two"]);
      [XFOnUIThread] public void blocks_of_code() => In("one\n\n```\ntwo\n```\n\nthree").Must().SequenceEqual(["one", "three"]);
      [XFOnUIThread] public void HTML() => In("one <b>two</b>\n\n<div>three</div>\n\nfour").Must().SequenceEqual(["one", "two", "four"]);
      [XFOnUIThread] public void the_markup_of_images() => In("one ![two](three.png) four").Must().SequenceEqual(["one", "four"]);
      [XFOnUIThread] public void addresses() => In("one https://example.com/two someone@example.com three").Must().SequenceEqual(["one", "three"]);
      [XFOnUIThread] public void paths_and_files() => In(@"one docs/two C:\Dev\three four.md Five.cs:12 six").Must().SequenceEqual(["one", "six"]);
      [XFOnUIThread] public void mentions_options_and_variables() => In("one @two --three four_five $six seven").Must().SequenceEqual(["one", "seven"]);
      [XFOnUIThread] public void options_in_parentheses_or_quotes() => In("one (--two) \"-three\" four").Must().SequenceEqual(["one", "four"]);
      [XFOnUIThread] public void words_with_a_capital_inside() => In("one GitHub HTML MarkdownEditor two").Must().SequenceEqual(["one", "two"]);
      [XFOnUIThread] public void words_with_a_digit() => In("one x64 2nd two").Must().SequenceEqual(["one", "two"]);
      [XFOnUIThread] public void single_letters() => In("I am a").Must().SequenceEqual(["am"]);
      [XFOnUIThread] public void text_that_is_not_in_Latin_letters() => In("one 日本語 привет two").Must().SequenceEqual(["one", "two"]);
      [XFOnUIThread] public void front_matter() => new SpellCheckingEditor("---\nname: one\n---\n\ntwo‸", readsFrontMatter: true).SpellChecker.Asked.Must().SequenceEqual(["two"]);

      [XFOnUIThread] public void what_the_application_shows_as_links()
      {
         var editor = new SpellCheckingEditor("one teh recieve two‸");
         editor.Do(() => editor.Editor.Links = [new SourceLink(new SourceRange(4, 7), "a target")]);
         editor.Marked("teh", "recieve").Must().SequenceEqual(["recieve"]);
      }
   }
}
