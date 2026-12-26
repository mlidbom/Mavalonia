using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class Choosing_a_language
{
   static EditorThatAsksForALanguage Choose(string typed, string into = "‸") => AfterAFence(into).Type(typed).PressEnter();

   [XFOnUIThread] public void with_Enter_has_the_fence_say_it_and_goes_to_the_code() => Choose("cs").Type("x").Must().Satisfy(it => !it.IsAsking && it.Markdown == "```csharp\nx‸\n```");
   [XFOnUIThread] public void with_a_click_has_the_fence_say_it_and_goes_to_the_code() => AfterAFence().Type("ja").ClickInTheList("JavaScript React jsx").Type("x").Must().Satisfy(it => !it.IsAsking && it.Markdown == "```jsx\nx‸\n```");
   [XFOnUIThread] public void with_a_click_in_the_whole_list_has_the_fence_say_it() => AfterAFence().ClickInTheList("Ruby").Markdown.Must().Be("```ruby\n‸\n```");

   [XFOnUIThread] public void with_the_down_arrow_takes_the_one_after_the_best() => AfterAFence().Type("java").Press(PhysicalKey.ArrowDown).PressEnter().Markdown.Must().Be("```javascript\n‸\n```");
   [XFOnUIThread] public void with_the_up_arrow_goes_back() => AfterAFence().Type("java").Press(PhysicalKey.ArrowDown, times: 2).Press(PhysicalKey.ArrowUp).Seen!.Selected.Must().Be("JavaScript");
   [XFOnUIThread] public void with_the_down_arrow_when_nothing_is_typed_starts_with_the_first() => AfterAFence().Press(PhysicalKey.ArrowDown).PressEnter().Markdown.Must().Be("```mermaid\n‸\n```");
   [XFOnUIThread] public void with_the_down_arrow_ends_with_the_last() => AfterAFence().Press(PhysicalKey.ArrowDown, times: 70).PressEnter().Markdown.Must().Be("```xsl\n‸\n```");

   [XFOnUIThread] public void goes_to_the_start_of_the_code_that_was_there() => Choose("cs", into: "a\n\n‸b c").Markdown.Must().Be("a\n\n```csharp\n‸b c\n```");
   [XFOnUIThread] public void works_in_a_quote_in_a_list_item() => Choose("cs", into: "- > ‸").Type("x").Markdown.Must().Be("- > ```csharp\n  > x‸\n  > ```");
   [XFOnUIThread] public void works_with_windows_line_breaks() => Choose("cs", into: "a\r\n\r\n‸").Type("x").Markdown.Must().Be("a\r\n\r\n```csharp\r\nx‸\r\n```");

   [XFOnUIThread] public void is_undone_at_first_without_the_block_and_then_with_it()
   {
      var editor = Choose("cs", into: "a\n\n‸");
      var steps = new[] { editor.Undo().Markdown, editor.Undo().Markdown, editor.Redo().Markdown, editor.Redo().Markdown, editor.Type("x").Markdown };
      steps.Must().SequenceEqual(["a\n\n```\n‸\n```", "a\n\n‸", "a\n\n```\n‸\n```", "a\n\n```csharp\n‸\n```", "a\n\n```csharp\nx‸\n```"]);
   }

   [XFOnUIThread] public void is_undone_with_the_code_that_is_typed_after_it_left_to_be_undone_first() => Choose("cs").Type("x").Undo().Markdown.Must().Be("```csharp\n‸\n```");
}
