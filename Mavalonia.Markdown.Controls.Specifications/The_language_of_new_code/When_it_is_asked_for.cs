using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class When_it_is_asked_for
{
   [XFOnUIThread] public void it_is_when_a_fence_of_backticks_is_typed() => AfterAFence().Must().Satisfy(it => it.IsAsking && it.Markdown == "```\n‸\n```");
   [XFOnUIThread] public void it_is_when_a_fence_of_tildes_is_typed() => new EditorThatAsksForALanguage().Type("~~~").Must().Satisfy(it => it.IsAsking && it.Markdown == "```\n‸\n```");
   [XFOnUIThread] public void it_is_when_there_is_text_after_the_fence_that_becomes_the_code() => AfterAFence("a\n\n‸b c").Must().Satisfy(it => it.IsAsking && it.Markdown == "a\n\n```\n‸b c\n```");
   [XFOnUIThread] public void it_is_in_a_list_item() => AfterAFence("- ‸").IsAsking.Must().BeTrue();

   [XFOnUIThread] public void it_is_not_before_the_fence_is_all_there() => new EditorThatAsksForALanguage().Type("``").IsAsking.Must().BeFalse();
   [XFOnUIThread] public void it_is_not_when_three_backticks_make_no_block() => AfterAFence("a ‸").IsAsking.Must().BeFalse();
   [XFOnUIThread] public void it_is_not_when_three_backticks_are_typed_in_code() => AfterAFence("```\n‸\n```").IsAsking.Must().BeFalse();
   [XFOnUIThread] public void it_is_not_in_the_source_view() => new EditorThatAsksForALanguage { Editor = { ShowsSource = true } }.Type("```").Must().Satisfy(it => !it.IsAsking && it.Markdown == "```‸");
   [XFOnUIThread] public async Task it_is_not_when_code_is_pasted() => (await new EditorThatAsksForALanguage().Paste("```\na\n```")).Must().Satisfy(it => !it.IsAsking && it.Markdown.StartsWith("```\na", StringComparison.Ordinal));
   [XFOnUIThread] public void it_is_not_when_typing_a_fence_is_undone_and_redone() => AfterAFence().PressEscape().Undo().Redo().Must().Satisfy(it => !it.IsAsking && it.Markdown == "```\n‸\n```");

   [XFOnUIThread] public void the_box_has_the_keyboard_and_all_languages_with_none_selected() => AfterAFence().Must().Satisfy(it => it.TextBox.IsFocused && it.Seen == new LanguageBoxAsSeen("") && it.Listed.Count == 64);

   [XFOnUIThread] public void the_box_is_right_below_the_line_that_the_code_starts_on()
   {
      var editor = AfterAFence("a\n\n‸b c");
      var caret = CaretIn(editor);
      editor.Bounds.Must().Satisfy(it => it.Top >= caret.Bottom && it.Top < caret.Bottom + 8 && Math.Abs(it.Left - caret.Left) < 2);
   }

   ///<summary>As where a person writes at the bottom of a window. What is typed in stays beside the code, and the list is above that.</summary>
   [XFOnUIThread] public void the_box_is_right_above_the_line_when_there_is_no_room_below_it()
   {
      var editor = AfterAFence(string.Join("\n\n", Enumerable.Repeat("a", 17)) + "\n\n‸");
      var caret = CaretIn(editor);
      editor.Bounds.Must().Satisfy(it => it.Bottom <= caret.Top && it.Bottom > caret.Top - 8);
      editor.BoundsOf(editor.List).Bottom.Must().Satisfy(it => it <= editor.BoundsOf(editor.TextBox).Top + 1);

      editor.Type("c#");
      editor.Bounds.Must().Satisfy(it => it.Bottom <= caret.Top && it.Bottom > caret.Top - 8);
   }

   static Rect CaretIn(EditorThatAsksForALanguage editor) => editor.Editor.CaretRectangle.Translate(editor.Window.PointOf(editor.Editor, default));

   [XFOnUIThread] public void more_backticks_of_a_longer_fence_are_not_typed_in_the_box() => AfterAFence().Type("``c").Seen.Must().Be(new LanguageBoxAsSeen("c", Selected: "C"));
   [XFOnUIThread] public void more_tildes_of_a_longer_fence_are_not_typed_in_the_box() => new EditorThatAsksForALanguage().Type("~~~~~").Seen.Must().Be(new LanguageBoxAsSeen(""));

   [XFOnUIThread] public void it_is_asked_for_again_when_the_next_fence_is_typed()
   {
      var editor = AfterAFence("‸\n\nb").Type("c").PressEnter();
      editor.Editor.Selection = new(editor.Editor.Document.TextLength, editor.Editor.Document.TextLength);
      editor.PressEnter().Type("```").Type("cs").PressEnter().Markdown.Must().Be("```c\n\n```\n\nb\n\n```csharp\n‸\n```");
   }
}
