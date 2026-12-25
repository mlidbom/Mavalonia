using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

public class Opening_it
{
   static EditorWithAFindBar After_Ctrl_F_in(string markdown, bool showsSource = false) => new EditorWithAFindBar(markdown, showsSource).PressCtrlF();

   [XFOnUIThread] public void with_a_word_selected_finds_it_and_leaves_it_selected()
   {
      var editor = After_Ctrl_F_in("two one\n\n⟦two⟧ three");
      (editor.State, editor.Markdown).Must().Be((new FindBarAsSeen("two", "2 of 2", PartWithTheFocus.Box), "two one\n\n⟦two⟧ three"));
   }

   [XFOnUIThread] public void with_text_selected_that_has_markup_in_it_finds_the_text_that_is_seen() => After_Ctrl_F_in("a ⟦**two** b⟧").State.Must().Be(new FindBarAsSeen("two b", "1 of 1", PartWithTheFocus.Box));
   [XFOnUIThread] public void with_text_selected_that_has_markup_in_it_finds_the_markdown_in_the_source_view() => After_Ctrl_F_in("a ⟦**two** b⟧", showsSource: true).State.Must().Be(new FindBarAsSeen("**two** b", "1 of 1", PartWithTheFocus.Box));
   [XFOnUIThread] public void with_several_items_of_a_list_selected_finds_the_text_of_them() => After_Ctrl_F_in("1. ⟦one\n2. two⟧").State.Must().Be(new FindBarAsSeen("one two", "1 of 1", PartWithTheFocus.Box));
   [XFOnUIThread] public void with_the_spaces_around_a_word_selected_finds_the_word() => After_Ctrl_F_in("two one⟦ two ⟧three").State.Must().Be(new FindBarAsSeen("two", "2 of 2", PartWithTheFocus.Box));
   [XFOnUIThread] public void with_a_long_text_selected_finds_nothing_yet() => After_Ctrl_F_in($"⟦{new string('a', 201)}⟧").State.Must().Be(new FindBarAsSeen("", "", PartWithTheFocus.Box));

   public class after_a_word_was_looked_for : Opening_it
   {
      readonly EditorWithAFindBar _editor = new("‸one two\n\none two");

      public after_a_word_was_looked_for() => _editor.Find("two").Press(PhysicalKey.Escape).Press(PhysicalKey.Home, RawInputModifiers.Control);

      [XFOnUIThread] public void finds_it_again_and_leaves_the_caret_where_it_is()
      {
         _editor.PressCtrlF();
         (_editor.State, _editor.Markdown).Must().Be((new FindBarAsSeen("two", "2 matches", PartWithTheFocus.Box), "‸one two\n\none two"));
      }

      [XFOnUIThread] public void with_it_and_the_spaces_around_it_selected_selects_the_word()
      {
         _editor.Editor.Document = new TextDocument("one two one two");
         _editor.Editor.Selection = new(3, 8);
         _editor.PressCtrlF();
         (_editor.State, _editor.Markdown).Must().Be((new FindBarAsSeen("two", "1 of 2", PartWithTheFocus.Box), "one ⟦two⟧ one two"));
      }

      [XFOnUIThread] public void lets_another_be_typed_over_it() => _editor.Find("one").State.Must().Be(new FindBarAsSeen("one", "1 of 2", PartWithTheFocus.Box));
      [XFOnUIThread] public void with_another_selected_finds_that() => _editor.Press(PhysicalKey.ArrowRight, RawInputModifiers.Shift, times: 3).PressCtrlF().State.Must().Be(new FindBarAsSeen("one", "1 of 2", PartWithTheFocus.Box));
   }

   [XFOnUIThread] public void with_F3_when_nothing_was_looked_for_is_as_with_Ctrl_F() => new EditorWithAFindBar("two one\n\n⟦two⟧ three").Press(PhysicalKey.F3).State.Must().Be(new FindBarAsSeen("two", "2 of 2", PartWithTheFocus.Box));
   [XFOnUIThread] public void with_Shift_F3_when_nothing_was_looked_for_is_as_with_Ctrl_F() => new EditorWithAFindBar("‸two").Press(PhysicalKey.F3, RawInputModifiers.Shift).State.Must().Be(new FindBarAsSeen("", "", PartWithTheFocus.Box));

   [XFOnUIThread] public void from_the_application_is_as_with_Ctrl_F()
   {
      var editor = new EditorWithAFindBar("two one\n\n⟦two⟧ three");
      editor.FindBar.Open();
      (editor.State, editor.FindBar.IsOpen).Must().Be((new FindBarAsSeen("two", "2 of 2", PartWithTheFocus.Box), true));
   }

   [XFOnUIThread] public void with_no_editor_throws() => InvokingOpenOf(new FindBar()).Must().Throw<InvalidOperationException>();

   static Action InvokingOpenOf(FindBar bar)
   {
      _ = new HeadlessWindow(bar);
      return bar.Open;
   }
}
