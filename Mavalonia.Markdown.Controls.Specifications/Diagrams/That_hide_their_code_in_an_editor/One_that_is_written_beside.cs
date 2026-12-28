using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

public class One_that_is_written_beside
{
   readonly ViewWithDiagrams _view = new();

   static readonly Action<RenderedEditor> TypeText = ViewWithDiagrams.Type("text");

   public class after_it : One_that_is_written_beside
   {
      const string Markdown = "before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter";

      string Of(params Action<RenderedEditor>[] edits) => _view.After(Markdown, [it => it.Move(CaretMovement.ToTheCharacterAfter), ..edits]);

      [XFOnUIThread] public void gets_a_paragraph_after_it() => Of(TypeText).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\ntext‸\n\nafter");
      [XFOnUIThread] public void in_a_format_gets_one_in_that() => Of(it => it.Toggle(TextFormats.Bold), TypeText).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n**text‸**\n\nafter");
      [XFOnUIThread] public void with_the_Enter_key_gets_an_empty_one() => Of(it => it.StartNewBlock()).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n‸\n\nafter");
      [XFOnUIThread] public void with_the_keys_that_break_a_line_gets_an_empty_one() => Of(it => it.BreakLine()).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n‸\n\nafter");
      [XFOnUIThread] public void by_pasting_text_gets_one_with_that() => Of(it => it.Paste("text")).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\ntext‸\n\nafter");
      [XFOnUIThread] public void by_pasting_blocks_gets_those() => Of(it => it.Paste("- one\n- two")).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n- one\n- two‸\n\nafter");
      [XFOnUIThread] public void with_a_quote_gets_that() => Of(it => it.Quote("q")).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n> q\n\n‸\n\nafter");
      [XFOnUIThread] public void has_its_diagram_unchanged() => _view.BlocksAfter(Markdown, it => it.Move(CaretMovement.ToTheCharacterAfter), TypeText)[1].Must().Be("diagram \"graph TD\nab\"");
      [XFOnUIThread] public void where_there_is_an_empty_paragraph_gets_the_text_in_that() => _view.After("```mermaid\ngraph TD\nab‸\n```\n\n\n\nafter", TypeText).Must().Be("```mermaid\ngraph TD\nab\n```\n\ntext‸\n\nafter");
      [XFOnUIThread] public void is_undone_as_one_step() => Of(TypeText, it => it.Undo()).Must().Be("before\n\n```mermaid\ngraph TD\nab‸\n```\n\nafter");
   }

   public class before_it : One_that_is_written_beside
   {
      const string Markdown = "before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter";

      string Of(Action<RenderedEditor> edit) => _view.After(Markdown, edit);

      [XFOnUIThread] public void gets_a_paragraph_before_it() => Of(TypeText).Must().Be("before\n\ntext‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter");
      [XFOnUIThread] public void with_the_Enter_key_gets_an_empty_one() => Of(it => it.StartNewBlock()).Must().Be("before\n\n‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter");
      [XFOnUIThread] public void with_the_keys_that_break_a_line_gets_an_empty_one() => Of(it => it.BreakLine()).Must().Be("before\n\n‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter");
      [XFOnUIThread] public void by_pasting_text_gets_one_with_that() => Of(it => it.Paste("text")).Must().Be("before\n\ntext‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter");
      [XFOnUIThread] public void with_a_quote_gets_that() => Of(it => it.Quote("q")).Must().Be("before\n\n> q\n\n‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter");
      [XFOnUIThread] public void where_there_is_an_empty_paragraph_gets_the_text_in_that() => _view.After("before\n\n\n\n```mermaid\n‸graph TD\nab\n```", TypeText).Must().Be("before\n\ntext‸\n\n```mermaid\ngraph TD\nab\n```");
      [XFOnUIThread] public void right_under_other_text_gets_a_paragraph_between_them() => _view.After("before\n```mermaid\n‸graph TD\nab\n```\nafter", TypeText).Must().Be("before\n\ntext‸\n\n```mermaid\ngraph TD\nab\n```\nafter");
   }

   public class whose_fences_are_indented : One_that_is_written_beside
   {
      [XFOnUIThread] public void gets_the_text_before_the_spaces_that_indent_them() => _view.After("  ```mermaid\n  ‸graph TD\n  ab\n  ```", TypeText).Must().Be("text‸\n\n  ```mermaid\n  graph TD\n  ab\n  ```");
      [XFOnUIThread] public void gets_the_text_after_them() => _view.After("  ```mermaid\n  graph TD\n  ab‸\n  ```", TypeText).Must().Be("  ```mermaid\n  graph TD\n  ab\n  ```\n\ntext‸");
   }

   public class where_there_is_nothing_else : One_that_is_written_beside
   {
      [XFOnUIThread] public void gets_the_text_after_it() => _view.After("```mermaid\ngraph TD\nab‸\n```", TypeText).Must().Be("```mermaid\ngraph TD\nab\n```\n\ntext‸");
      [XFOnUIThread] public void gets_the_text_before_it() => _view.After("```mermaid\n‸graph TD\nab\n```", TypeText).Must().Be("text‸\n\n```mermaid\ngraph TD\nab\n```");
      [XFOnUIThread] public void gets_the_text_on_an_empty_line_after_it() => _view.After("```mermaid\ngraph TD\nab‸\n```\n", TypeText).Must().Be("```mermaid\ngraph TD\nab\n```\ntext‸");
   }

   public class in_something : One_that_is_written_beside
   {
      [XFOnUIThread] public void as_an_item_of_a_list_gets_the_text_after_it_in_that() => _view.After("- ```mermaid\n  graph TD\n  ab‸\n  ```\n- b", TypeText).Must().Be("- ```mermaid\n  graph TD\n  ab\n  ```\n\n  text‸\n\n- b");
      [XFOnUIThread] public void as_an_item_of_a_list_gets_the_text_before_it_in_an_item_of_its_own() => _view.After("- ```mermaid\n  ‸graph TD\n  ab\n  ```\n- b", TypeText).Must().Be("- text‸\n- ```mermaid\n  graph TD\n  ab\n  ```\n- b");
      [XFOnUIThread] public void as_an_item_of_a_numbered_list_gets_the_text_before_it_in_an_item_of_its_own() => _view.BlocksAfter("1. ```mermaid\n   ‸graph TD\n   ab\n   ```", TypeText).Must().SequenceEqual(["1. > paragraph \"text\"", "2. > diagram \"graph TD\nab\""]);
      [XFOnUIThread] public void as_an_item_after_its_text_gets_the_text_between_them() => _view.After("- one\n\n  ```mermaid\n  ‸graph TD\n  ab\n  ```", TypeText).Must().Be("- one\n\n  text‸\n\n  ```mermaid\n  graph TD\n  ab\n  ```");
      [XFOnUIThread] public void as_a_quote_gets_the_text_before_it_in_that() => _view.BlocksAfter("> ```mermaid\n> ‸graph TD\n> ab\n> ```", TypeText).Must().SequenceEqual(["quote > paragraph \"text\"", "quote > diagram \"graph TD\nab\""]);
      [XFOnUIThread] public void as_a_quote_gets_the_text_after_it_in_that() => _view.BlocksAfter("> ```mermaid\n> graph TD\n> ab‸\n> ```", TypeText).Must().SequenceEqual(["quote > diagram \"graph TD\nab\"", "quote > paragraph \"text\""]);
   }

   public class while_it_is_selected : One_that_is_written_beside
   {
      const string Markdown = "before\n\n```mermaid\n⟦graph TD\nab⟧\n```\n\nafter";

      [XFOnUIThread] public void gets_the_text_in_its_place() => _view.After(Markdown, TypeText).Must().Be("before\n\ntext‸\n\nafter");
      [XFOnUIThread] public void gets_text_that_is_pasted_in_its_place() => _view.After(Markdown, it => it.Paste("text")).Must().Be("before\n\ntext‸\n\nafter");
      [XFOnUIThread] public void with_text_after_it_gets_the_text_in_its_place() => _view.After("before\n\n```mermaid\n⟦graph TD\nab\n```\n\naf⟧ter", TypeText).Must().Be("before\n\ntext‸\n\nter");
      [XFOnUIThread] public void with_text_before_it_gets_the_text_after_what_is_left_of_that() => _view.After("be⟦fore\n\n```mermaid\ngraph TD\nab⟧\n```\n\nafter", TypeText).Must().Be("betext‸\n\nafter");
      [XFOnUIThread] public void where_there_is_nothing_else_gets_the_text_in_its_place() => _view.After("```mermaid\n⟦graph TD\nab⟧\n```", TypeText).Must().Be("text‸");
      [XFOnUIThread] public void has_what_is_copied_as_its_code()
      {
         var editor = _view.Open(Markdown);
         (editor.SelectedText, editor.SelectedHtml).Must().Be(("graph TD\nab", ""));
      }
   }
}
