extern alias Extension;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Texts;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Documents;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Documents;

public class A_synchronized_document : IDisposable
{
   const int Editor = 7;

   readonly DocumentInMemory _document = new("one two") { LineBreak = "\r\n", Folder = @"C:\docs" };
   readonly List<MessageFromIde> _sent = [];
   readonly SynchronizedDocument _synchronized;

   public A_synchronized_document()
   {
      _synchronized = new SynchronizedDocument(_document, Editor, _sent.Add);
      _synchronized.Open();
   }

   public void Dispose() => _synchronized.Dispose();

   static MessageToIde.Edit Insert(string text, int changesBefore, int undoStep = 1) => new(Editor, changesBefore, [new Replacement(0, 0, text)], undoStep);

   [XF] public void opens_an_editor_of_its_text_with_its_line_break_and_its_folder() => _sent.Single().Must().Be(new MessageFromIde.Open(Editor, "one two", "\r\n", @"C:\docs", ChecksSpelling: true));

   public class when_the_editor_edits_the_text_that_it_has : A_synchronized_document
   {
      public when_the_editor_edits_the_text_that_it_has() => _synchronized.Make(Insert("x", changesBefore: 0, undoStep: 5));

      [XF] public void makes_the_edit() => _document.Text.Must().Be("xone two");
      [XF] public void confirms_it() => _sent.Last().Must().Be(new MessageFromIde.Confirm(Editor, 1));
      [XF] public void has_it_undone_with_the_others_of_the_same_step_of_the_same_editor() => _document.UndoSteps.Single().Must().Be(new UndoStep(Editor, 5));
   }

   public class when_the_document_changes : A_synchronized_document
   {
      public when_the_document_changes()
      {
         _synchronized.Make(Insert("x", changesBefore: 0));
         _document.Change(new Replacement(1, 3, "three"), isUndo: true);
      }

      [XF] public void tells_the_editor_of_the_change_and_how_many_of_its_edits_the_text_had() =>
         _sent.Last().Must().Satisfy(it => it is MessageFromIde.Change { Editor: Editor, EditsBefore: 1, Replacements: [{ Offset: 1, RemovedLength: 3, Inserted: "three" }], IsUndo: true });

      [XF] public void ignores_an_edit_that_was_made_before_the_editor_had_the_change()
      {
         _synchronized.Make(Insert("y", changesBefore: 0));
         _document.Text.Must().Be("xthree two");
      }

      [XF] public void makes_an_edit_that_was_made_after()
      {
         _synchronized.Make(Insert("y", changesBefore: 1));
         _document.Text.Must().Be("yxthree two");
      }

      [XF] public void counts_from_the_start_again_once_it_opens_another_editor()
      {
         _synchronized.Open();
         _synchronized.Make(Insert("y", changesBefore: 0));
         _document.Text.Must().Be("yxthree two");
         _sent.Last().Must().Be(new MessageFromIde.Confirm(Editor, 1));
      }
   }

   public class when_its_file_can_not_be_written : A_synchronized_document
   {
      public when_its_file_can_not_be_written()
      {
         _document.IsWritable = false;
         _synchronized.Make(Insert("x", changesBefore: 0));
      }

      [XF] public void gives_the_editor_its_text_back() => _sent.Last().Must().Be(new MessageFromIde.Reset(Editor, "one two"));

      [XF] public void ignores_what_was_typed_before_the_editor_had_it_back()
      {
         _document.IsWritable = true;
         _synchronized.Make(Insert("y", changesBefore: 0));
         _document.Text.Must().Be("one two");
      }

      [XF] public void makes_an_edit_once_it_can_be_written()
      {
         _document.IsWritable = true;
         _synchronized.Make(Insert("y", changesBefore: 1));
         _document.Text.Must().Be("yone two");
      }
   }
}
