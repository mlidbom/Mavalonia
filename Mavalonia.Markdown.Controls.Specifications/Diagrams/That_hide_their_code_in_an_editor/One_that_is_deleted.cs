using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

public class One_that_is_deleted
{
   readonly ViewWithDiagrams _view = new();

   static void Backspace(RenderedEditor editor) => editor.DeleteCharacterBefore();
   static void Delete(RenderedEditor editor) => editor.DeleteCharacterAfter();

   public class from_after_it : One_that_is_deleted
   {
      const string Markdown = "before\n\n```mermaid\ngraph TD\nab‸\n```\n\nafter";

      [XFOnUIThread] public void is_only_selected_at_first() => _view.After(Markdown, Backspace).Must().Be("before\n\n```mermaid\n⟦graph TD\nab⟧\n```\n\nafter");
      [XFOnUIThread] public void by_the_word_is_only_selected_at_first_too() => _view.After(Markdown, it => it.DeleteWordBefore()).Must().Be("before\n\n```mermaid\n⟦graph TD\nab⟧\n```\n\nafter");
      [XFOnUIThread] public void leaves_an_empty_paragraph_the_second_time() => _view.After(Markdown, Backspace, Backspace).Must().Be("before\n\n‸\n\nafter");
      [XFOnUIThread] public void takes_the_empty_paragraph_with_it_the_third_time() => _view.After(Markdown, Backspace, Backspace, Backspace).Must().Be("before‸\n\nafter");
      [XFOnUIThread] public void is_there_again_once_that_is_undone() => _view.BlocksAfter(Markdown, Backspace, Backspace, it => it.Undo()).Must().SequenceEqual(["paragraph \"before\"", "diagram \"graph TD\nab\"", "paragraph \"after\""]);
      [XFOnUIThread] public void with_the_key_that_deletes_forwards_goes_to_the_text_after_it() => _view.After(Markdown, Delete).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n‸after");
   }

   public class from_before_it : One_that_is_deleted
   {
      const string Markdown = "before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter";

      [XFOnUIThread] public void is_only_selected_at_first() => _view.After(Markdown, Delete).Must().Be("before\n\n```mermaid\n⟦graph TD\nab⟧\n```\n\nafter");
      [XFOnUIThread] public void by_the_word_is_only_selected_at_first_too() => _view.After(Markdown, it => it.DeleteWordAfter()).Must().Be("before\n\n```mermaid\n⟦graph TD\nab⟧\n```\n\nafter");
      [XFOnUIThread] public void leaves_an_empty_paragraph_the_second_time() => _view.After(Markdown, Delete, Delete).Must().Be("before\n\n‸\n\nafter");
      [XFOnUIThread] public void with_the_key_that_deletes_backwards_goes_to_the_text_before_it() => _view.After(Markdown, Backspace).Must().Be("before‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter");
   }

   public class from_the_text_beside_it : One_that_is_deleted
   {
      [XFOnUIThread] public void stays_as_the_caret_goes_to_it_from_the_start_of_the_text_after_it() => _view.After("```mermaid\ngraph TD\nab\n```\n\n‸after", Backspace).Must().Be("```mermaid\ngraph TD\nab‸\n```\n\nafter");
      [XFOnUIThread] public void stays_as_the_caret_goes_to_it_from_the_end_of_the_text_before_it() => _view.After("before‸\n\n```mermaid\ngraph TD\nab\n```", Delete).Must().Be("before\n\n```mermaid\n‸graph TD\nab\n```");
      [XFOnUIThread] public void stays_as_an_empty_paragraph_after_it_goes() => _view.After("```mermaid\ngraph TD\nab\n```\n\n‸\n\nafter", Backspace).Must().Be("```mermaid\ngraph TD\nab‸\n```\n\nafter");
      [XFOnUIThread] public void stays_as_an_empty_paragraph_before_it_goes() => _view.After("before\n\n‸\n\n```mermaid\ngraph TD\nab\n```", Delete).Must().Be("before\n\n```mermaid\n‸graph TD\nab\n```");
   }

   public class together_with_other_text : One_that_is_deleted
   {
      [XFOnUIThread] public void on_both_sides_is_gone_with_it() => _view.After("be⟦fore\n\n```mermaid\ngraph TD\nab\n```\n\naf⟧ter", Backspace).Must().Be("be‸ter");
      [XFOnUIThread] public void before_it_is_gone_with_it() => _view.After("be⟦fore\n\n```mermaid\ngraph TD\nab⟧\n```\n\nafter", Backspace).Must().Be("be‸\n\nafter");
      [XFOnUIThread] public void after_it_leaves_an_empty_paragraph() => _view.After("before\n\n```mermaid\n⟦graph TD\nab\n```\n\naf⟧ter", Backspace).Must().Be("before\n\n‸\n\nter");
      [XFOnUIThread] public void that_ends_right_before_it_stays() => _view.BlocksAfter("be⟦fore\n\n```mermaid\n⟧graph TD\nab\n```", Backspace).Must().SequenceEqual(["paragraph \"be\"", "diagram \"graph TD\nab\""]);
      [XFOnUIThread] public void that_starts_right_after_it_stays() => _view.BlocksAfter("```mermaid\ngraph TD\nab⟦\n```\n\naf⟧ter", Backspace).Must().SequenceEqual(["diagram \"graph TD\nab\"", "paragraph \"ter\""]);
   }

   [XFOnUIThread] public void where_there_is_nothing_else_leaves_nothing() => _view.After("```mermaid\ngraph TD\nab‸\n```", Backspace, Backspace).Must().Be("‸");
   [XFOnUIThread] public void in_an_item_of_a_list_leaves_an_empty_item() => _view.After("- ```mermaid\n  graph TD\n  ab‸\n  ```\n- b", Backspace, Backspace).Must().Be("- ‸\n- b");
}
