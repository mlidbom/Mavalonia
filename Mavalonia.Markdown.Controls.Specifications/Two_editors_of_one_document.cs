using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class Two_editors_of_one_document
{
   readonly EditorInAWindow _one = new("one‸ two");
   readonly EditorInAWindow _other;

   public Two_editors_of_one_document() => _other = new EditorInAWindow(_one.Editor.Document);

   ///<summary>The keyboard is in one editor at a time, as it is in one window at a time: the other's window took it when it was made.</summary>
   void TypeInOne(string text)
   {
      _one.Editor.FocusTheView();
      _one.Type(text);
   }

   ///<summary>The other editor, with the keyboard in it.</summary>
   EditorInAWindow InTheOther()
   {
      _other.Editor.FocusTheView();
      return _other;
   }

   [XFOnUIThread] public void have_a_caret_each() => new[] { _one.Markdown, _other.Markdown }.Must().SequenceEqual(["one‸ two", "one two‸"]);

   public class when_a_person_types_in_one : Two_editors_of_one_document
   {
      public when_a_person_types_in_one() => TypeInOne(" and a half");

      [XFOnUIThread] public void the_other_shows_what_they_typed() => _other.Shown.Must().Be("one and a half two");
      [XFOnUIThread] public void the_caret_of_the_other_moves_along_with_the_text_it_is_in() => _other.Markdown.Must().Be("one and a half two‸");
      [XFOnUIThread] public void undoing_in_the_other_undoes_what_they_typed() => InTheOther().Press(PhysicalKey.Z, RawInputModifiers.Control).Editor.Document.Text.Must().Be("one two");
   }

   public class when_a_person_types_in_one_while_the_other_is_hidden : Two_editors_of_one_document
   {
      public when_a_person_types_in_one_while_the_other_is_hidden()
      {
         _other.Editor.IsVisible = false;
         TypeInOne(" and a half");
         _other.Editor.IsVisible = true;
      }

      [XFOnUIThread] public void the_other_shows_what_they_typed_when_it_is_shown_again() => _other.Shown.Must().Be("one and a half two");
      [XFOnUIThread] public void the_caret_of_the_other_moves_along_with_the_text_it_is_in() => _other.Markdown.Must().Be("one and a half two‸");
   }

   public class when_a_person_types_in_one_while_the_other_is_out_of_its_window : Two_editors_of_one_document
   {
      public when_a_person_types_in_one_while_the_other_is_out_of_its_window()
      {
         _other.Window.Content = new Panel();
         TypeInOne(" and a half");
         _other.Window.Content = _other.Editor;
      }

      [XFOnUIThread] public void the_other_shows_what_they_typed_when_it_is_back() => _other.Shown.Must().Be("one and a half two");
      [XFOnUIThread] public void the_caret_of_the_other_moves_along_with_the_text_it_is_in() => _other.Markdown.Must().Be("one and a half two‸");
   }
}
