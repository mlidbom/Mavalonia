using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

public class One_that_the_caret_passes
{
   readonly ViewWithDiagrams _view = new();

   string Move(string markdown, CaretMovement movement, int times = 1) =>
      _view.After(markdown, [..Enumerable.Repeat<Action<RenderedEditor>>(it => it.Move(movement), times)]);

   [XFOnUIThread] public void from_the_text_before_it_is_reached_on_its_near_side() =>
      Move("before‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter", CaretMovement.ToTheCharacterAfter).Must().Be("before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter");

   [XFOnUIThread] public void is_passed_in_one_step() =>
      Move("before‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter", CaretMovement.ToTheCharacterAfter, times: 2).Must().Be("before\n\n```mermaid\ngraph TD\nab‸\n```\n\nafter");

   [XFOnUIThread] public void is_left_for_the_text_after_it() =>
      Move("before‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter", CaretMovement.ToTheCharacterAfter, times: 3).Must().Be("before\n\n```mermaid\ngraph TD\nab\n```\n\n‸after");

   [XFOnUIThread] public void backwards_is_passed_in_one_step_too() =>
      Move("before\n\n```mermaid\ngraph TD\nab\n```\n\n‸after", CaretMovement.ToTheCharacterBefore, times: 2).Must().Be("before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter");

   [XFOnUIThread] public void by_the_word_is_passed_in_one_step_too() =>
      Move("before‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter", CaretMovement.ToTheWordAfter, times: 2).Must().Be("before\n\n```mermaid\ngraph TD\nab‸\n```\n\nafter");

   [XFOnUIThread] public void stays_a_diagram() =>
      _view.BlocksAfter("before‸\n\n```mermaid\ngraph TD\nab\n```\n\nafter", it => it.Move(CaretMovement.ToTheCharacterAfter), it => it.Move(CaretMovement.ToTheCharacterAfter)).Must().SequenceEqual(["paragraph \"before\"", "diagram \"graph TD\nab\"", "paragraph \"after\""]);

   [XFOnUIThread] public void with_what_is_selected_reaching_over_it_is_selected_as_a_whole() =>
      _view.After("before‸\n\n```mermaid\ngraph TD\nab\n```", it => it.Move(CaretMovement.ToTheCharacterAfter), it => it.Move(CaretMovement.ToTheCharacterAfter, extendSelection: true)).Must().Be("before\n\n```mermaid\n⟦graph TD\nab⟧\n```");
}
