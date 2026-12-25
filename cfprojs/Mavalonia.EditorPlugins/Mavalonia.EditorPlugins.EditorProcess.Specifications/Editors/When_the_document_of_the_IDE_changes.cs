using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Texts;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_the_document_of_the_IDE_changes : EditorsOfASimulatedIde
{
   public When_the_document_of_the_IDE_changes() : base("one two three") => PutTheCaretAt(8);

   void Change(Replacement replacement, bool isUndo = false)
   {
      Ide.Change(replacement, isUndo);
      ExchangeMessages();
   }

   [XFOnUIThread] public void the_editor_shows_the_change_and_the_caret_stays_in_the_text_that_it_is_in()
   {
      Change(new Replacement(0, 3, "1"));
      TextWithTheCaret.Must().Be("1 two ‸three");
   }

   [XFOnUIThread] public void as_a_whole_with_little_that_differs_the_caret_stays_in_the_text_that_it_is_in()
   {
      Change(new Replacement(0, 13, "1 two three"));
      TextWithTheCaret.Must().Be("1 two ‸three");
   }

   [XFOnUIThread] public void in_the_lines_before_and_after_the_caret_at_once_the_caret_stays_in_the_text_that_it_is_in()
   {
      Change(new Replacement(0, 13, "zero\none two three\nfour"));
      PutTheCaretAt(9);
      Change(new Replacement(0, 23, "0\none two three\n4"));
      TextWithTheCaret.Must().Be("0\none ‸two three\n4");
   }

   [XFOnUIThread] public void by_undoing_the_caret_goes_to_what_is_undone()
   {
      Change(new Replacement(0, 3, "1"), isUndo: true);
      TextWithTheCaret.Must().Be("1‸ two three");
   }

   [XFOnUIThread] public void while_the_editor_is_hidden_it_shows_the_change_afterwards_with_the_caret_where_it_was()
   {
      HideTheEditor();
      Change(new Replacement(0, 3, "1"));
      ShowTheEditor();
      TextWithTheCaret.Must().Be("1 two ‸three");
   }

   [XFOnUIThread] public void it_is_not_told_of_an_edit_for_it()
   {
      Change(new Replacement(0, 3, "1"));
      Ide.UndoSteps.Must().BeEmpty();
   }

   [XFOnUIThread] public void after_the_editor_is_closed_nothing_happens()
   {
      Tell(new MessageFromIde.Close(SimulatedIde.Editor));
      Ide.HasMessagesToTakeIn.Must().BeFalse();
   }
}
