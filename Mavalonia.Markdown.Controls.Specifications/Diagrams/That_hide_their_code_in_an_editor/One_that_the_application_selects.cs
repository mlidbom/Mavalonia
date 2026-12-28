using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

///<summary>Such as what a search has found, or where the caret was the last time that a document was open.</summary>
public class One_that_the_application_selects
{
   readonly ViewWithDiagrams _view = new();

   const string Markdown = "before\n\n```mermaid\ngraph TD\nab\n```\n\nafter";

   string Select(string from, string upTo) =>
      _view.After($"{Markdown}‸", it => it.Select(new TextSelection(Markdown.IndexOf(from, StringComparison.Ordinal), Markdown.IndexOf(upTo, StringComparison.Ordinal))));

   [XFOnUIThread] public void by_a_part_of_its_code_is_selected_as_a_whole() => Select("raph", upTo: "b\n```").Must().Be("before\n\n```mermaid\n⟦graph TD\nab⟧\n```\n\nafter");
   [XFOnUIThread] public void by_text_before_it_and_a_part_of_its_code_is_selected_as_a_whole_with_that() => Select("fore", upTo: "b\n```").Must().Be("be⟦fore\n\n```mermaid\ngraph TD\nab⟧\n```\n\nafter");
   [XFOnUIThread] public void by_a_place_in_its_code_has_the_caret_before_it() => Select("b\n```", upTo: "b\n```").Must().Be("before\n\n```mermaid\n‸graph TD\nab\n```\n\nafter");
   [XFOnUIThread] public void stays_a_diagram() => _view.BlocksAfter("```mermaid\ngraph‸ TD\nab\n```").Must().SequenceEqual([$"diagram \"{ViewWithDiagrams.Description}\""]);
}
