using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

public class One_whose_code_is_written
{
   const string AsCode = $"code mermaid \"{ViewWithDiagrams.Description}\"";
   const string AsADiagram = $"diagram \"{ViewWithDiagrams.Description}\"";

   readonly ViewWithDiagrams _view = new();

   static void GoToTheEnd(RenderedEditor editor) => editor.Move(CaretMovement.ToTheEnd);
   static void GoToTheStart(RenderedEditor editor) => editor.Move(CaretMovement.ToTheStart);

   IReadOnlyList<string> BlocksAfterTypingItAnd(params Action<RenderedEditor>[] edits) =>
      _view.BlocksAfter("```mermaid\n‸\n```\n\nafter", [ViewWithDiagrams.Type(ViewWithDiagrams.Description), ..edits]);

   [XFOnUIThread] public void is_shown_as_code_while_a_person_types_it() => BlocksAfterTypingItAnd().Must().SequenceEqual([AsCode, "paragraph \"after\""]);
   [XFOnUIThread] public void is_shown_as_code_while_the_caret_moves_in_it() => BlocksAfterTypingItAnd(it => it.Move(CaretMovement.ToTheWordBefore), it => it.Move(CaretMovement.ToTheWordBefore))[0].Must().Be(AsCode);
   [XFOnUIThread] public void is_shown_as_a_diagram_once_the_caret_leaves_it() => BlocksAfterTypingItAnd(GoToTheEnd)[0].Must().Be(AsADiagram);
   [XFOnUIThread] public void is_shown_as_a_diagram_once_a_paragraph_is_started_after_it() => BlocksAfterTypingItAnd(ViewWithDiagrams.Type("\n\n"))[0].Must().Be(AsADiagram);
   [XFOnUIThread] public void stays_a_diagram_as_the_caret_comes_back() => BlocksAfterTypingItAnd(GoToTheEnd, GoToTheStart)[0].Must().Be(AsADiagram);
   [XFOnUIThread] public void is_shown_as_code_while_what_is_selected_starts_in_it() => BlocksAfterTypingItAnd(it => it.Move(CaretMovement.ToTheEnd, extendSelection: true))[0].Must().Be(AsCode);
   [XFOnUIThread] public void is_shown_as_code_while_more_of_it_is_undone() => BlocksAfterTypingItAnd(ViewWithDiagrams.Type("c"), it => it.Move(CaretMovement.ToTheCharacterBefore), it => it.DeleteCharacterAfter(), it => it.Undo())[0].Must().Be("code mermaid \"graph TD\nabc\"");

   [XFOnUIThread] public void has_the_caret_before_it_once_what_was_typed_inside_it_is_undone() =>
      _view.After("before\n\n```mermaid\n‸\n```\n\nafter", ViewWithDiagrams.Type(ViewWithDiagrams.Description), it => it.Move(CaretMovement.ToTheCharacterBefore), ViewWithDiagrams.Type("x"), GoToTheEnd, it => it.Undo()).Must().Be("before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter");

   public class and_is_no_diagram : One_whose_code_is_written
   {
      const string Markdown = "before‸\n\n```mermaid\ngraph TD\nab }{\n```\n\nafter";

      IReadOnlyList<string> BlocksAfterCorrectingItAnd(params Action<RenderedEditor>[] edits) =>
         _view.BlocksAfter(Markdown, [it => it.Move(CaretMovement.ToTheBlockAfter), it => it.DeleteCharacterBefore(), it => it.DeleteCharacterBefore(), it => it.DeleteCharacterBefore(), ..edits]);

      [XFOnUIThread] public void is_shown_as_code() => _view.BlocksAfter(Markdown)[1].Must().Be("code mermaid \"graph TD\nab }{\"");
      [XFOnUIThread] public void is_shown_as_a_diagram_at_once_when_somebody_else_corrects_it_while_the_caret_is_in_it() =>
         _view.BlocksAfter(Markdown, it => it.Move(CaretMovement.ToTheBlockAfter), it => it.Document.Remove(it.Document.Text.IndexOf(" }{", StringComparison.Ordinal), 3))[1].Must().Be(AsADiagram);

      [XFOnUIThread] public void is_shown_as_code_while_a_person_corrects_it() => BlocksAfterCorrectingItAnd()[1].Must().Be(AsCode);
      [XFOnUIThread] public void is_shown_as_a_diagram_once_it_is_corrected_and_the_caret_leaves_it() => BlocksAfterCorrectingItAnd(GoToTheEnd)[1].Must().Be(AsADiagram);

      [XFOnUIThread] public void has_the_caret_before_it_once_it_is_corrected_by_pasting() =>
         _view.After(Markdown.Replace("ab }{", "a }{ --> b", StringComparison.Ordinal), it => it.Select(new TextSelection(it.Document.Text.IndexOf(" }{", StringComparison.Ordinal), it.Document.Text.IndexOf(" -->", StringComparison.Ordinal))), it => it.Paste("c")).Must().Be("before\n\n```mermaid\n‸graph TD\nac --> b\n```\n\nafter");

      [XFOnUIThread] public void is_shown_as_a_diagram_at_once_when_somebody_else_corrects_it() =>
         _view.BlocksAfter(Markdown, it => it.Document.Remove(it.Document.Text.IndexOf(" }{", StringComparison.Ordinal), 3))[1].Must().Be(AsADiagram);
   }

   public class by_somebody_else : One_whose_code_is_written
   {
      const string Markdown = "before\n\n```mermaid\ngraph TD\nab‸\n```";

      static Action<RenderedEditor> InsertAtTheEnd(string text) => it => it.Document.Insert(it.Document.Text.LastIndexOf("\n```", StringComparison.Ordinal), text);

      [XFOnUIThread] public void stays_a_diagram_also_when_a_person_has_gone_to_it() => _view.BlocksAfter(Markdown, it => it.Move(CaretMovement.ToTheCharacterBefore), InsertAtTheEnd("c"))[1].Must().Be("diagram \"graph TD\nabc\"");
      [XFOnUIThread] public void is_shown_as_code_once_it_is_no_diagram() => _view.BlocksAfter(Markdown, InsertAtTheEnd(" }{"))[1].Must().Be("code mermaid \"graph TD\nab }{\"");
      [XFOnUIThread] public void has_the_caret_before_it_once_it_is_the_same_as_another_and_the_caret_was_in_it() =>
         _view.After("```mermaid\ngraph TD\nab\n```\n\n```mermaid\n‸ph TD\nab\n```", it => it.Document.Insert(it.Selection.Caret, "gra")).Must().Be("```mermaid\ngraph TD\nab\n```\n\n```mermaid\n‸graph TD\nab\n```");
      [XFOnUIThread] public void has_the_caret_after_it_still() => _view.After(Markdown, InsertAtTheEnd("c")).Must().Be("before\n\n```mermaid\ngraph TD\nabc‸\n```");
   }

   public class elsewhere_and_pasted : One_whose_code_is_written
   {
      const string Copied = $"```mermaid\n{ViewWithDiagrams.Description}\n```";

      [XFOnUIThread] public void is_shown_as_a_diagram_at_once() => _view.BlocksAfter("before\n\n‸", it => it.Paste(Copied)).Must().SequenceEqual(["paragraph \"before\"", AsADiagram]);
      [XFOnUIThread] public void has_the_caret_after_it() => _view.After($"{Copied}\n\n‸", it => it.Paste(Copied), ViewWithDiagrams.Type("x")).Must().Be($"{Copied}\n\n{Copied}\n\nx‸");
      [XFOnUIThread] public void in_code_that_is_written_leaves_that_as_code() => BlocksAfterTypingItAnd(it => it.Paste("c"))[0].Must().Be("code mermaid \"graph TD\nabc\"");
   }
}
