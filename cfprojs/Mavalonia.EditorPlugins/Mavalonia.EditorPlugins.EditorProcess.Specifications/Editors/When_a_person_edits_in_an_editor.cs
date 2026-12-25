using Avalonia.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Texts;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_person_edits_in_an_editor : EditorsOfASimulatedIde
{
   public When_a_person_edits_in_an_editor() : base("one two\n\nthree") {}

   [XFOnUIThread] public void the_caret_is_at_the_start_at_first() => TextWithTheCaret.Must().Be("‸one two\n\nthree");
   [XFOnUIThread] public void opening_and_showing_it_edits_nothing() => Ide.UndoSteps.Must().BeEmpty();

   public class by_typing_a_word : When_a_person_edits_in_an_editor
   {
      public by_typing_a_word()
      {
         PutTheCaretAt(3);
         Type(" and");
      }

      [XFOnUIThread] public void the_document_of_the_IDE_has_it() => Ide.Text.Must().Be("one and two\n\nthree");
      [XFOnUIThread] public void one_undo_undoes_all_of_it() => Ide.UndoSteps.Distinct().Must().HaveCount(1);

      [XFOnUIThread] public void what_is_typed_elsewhere_is_undone_apart_from_it()
      {
         PutTheCaretAt(0);
         Type("x");
         Ide.UndoSteps.Distinct().Must().HaveCount(2);
      }

      [XFOnUIThread] public void making_it_bold_is_undone_apart_from_it()
      {
         Editor.Selection = new Markdown.Editing.TextSelection(4, 7);
         Press(PhysicalKey.B, RawInputModifiers.Control);
         Ide.Text.Must().Be("one **and** two\n\nthree");
         Ide.UndoSteps.Distinct().Must().HaveCount(2);
      }
   }

   public class by_starting_a_paragraph : When_a_person_edits_in_an_editor
   {
      public by_starting_a_paragraph()
      {
         PutTheCaretAt(3);
         Press(PhysicalKey.Enter);
      }

      ///<summary>The IDE's document has no others, whatever its file has.</summary>
      [XFOnUIThread] public void the_line_breaks_are_line_feeds() => Ide.Text.Must().Be("one\n\ntwo\n\nthree");
   }

   public class by_pressing_Ctrl_and_Z : When_a_person_edits_in_an_editor
   {
      public by_pressing_Ctrl_and_Z()
      {
         PutTheCaretAt(3);
         Type("x");
         Press(PhysicalKey.Z, RawInputModifiers.Control);
      }

      [XFOnUIThread] public void the_editor_itself_undoes_nothing() => Editor.Document.Text.Must().Be("onex two\n\nthree");
      [XFOnUIThread] public void the_IDE_is_given_the_key() => KeysGivenToTheIde.Must().Be("+Z -Z");
   }

   public class while_the_document_changes_elsewhere : When_a_person_edits_in_an_editor
   {
      public while_the_document_changes_elsewhere()
      {
         PutTheCaretAt(7);
         TypeUnnoticedByTheIde(" and");
         Ide.Change(new Replacement(0, 3, "1"));
         ExchangeMessages();
      }

      [XFOnUIThread] public void the_document_of_the_IDE_has_both() => Ide.Text.Must().Be("1 two and\n\nthree");
      [XFOnUIThread] public void the_editor_has_both_and_the_caret_is_after_what_was_typed() => TextWithTheCaret.Must().Be("1 two and‸\n\nthree");
   }

   public class that_the_IDE_refuses_an_edit_of : When_a_person_edits_in_an_editor
   {
      public that_the_IDE_refuses_an_edit_of()
      {
         TypeUnnoticedByTheIde("x");
         Ide.RefuseTheNextEdit();
         ExchangeMessages();
      }

      [XFOnUIThread] public void the_text_is_that_of_the_document_of_the_IDE() => Editor.Document.Text.Must().Be("one two\n\nthree");

      [XFOnUIThread] public void what_is_typed_once_it_no_longer_refuses_is_in_both()
      {
         Type("y");
         new[] { Editor.Document.Text, Ide.Text }.Must().SequenceEqual(["yone two\n\nthree", "yone two\n\nthree"]);
      }
   }
}
