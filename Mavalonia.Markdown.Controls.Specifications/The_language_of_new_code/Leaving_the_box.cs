using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Testalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class Leaving_the_box
{
   static readonly string[] WithoutALanguage = ["```\nx‸\n```"];

   static IReadOnlyList<string> AfterTypingInTheCode(EditorThatAsksForALanguage editor) => editor.IsAsking ? ["It still asks."] : [editor.Type("x").Markdown];

   [XFOnUIThread] public void with_Enter_when_nothing_is_typed_goes_to_the_code_without_a_language() => AfterTypingInTheCode(AfterAFence().PressEnter()).Must().SequenceEqual(WithoutALanguage);
   [XFOnUIThread] public void with_Escape_when_nothing_is_typed_goes_to_the_code_without_a_language() => AfterTypingInTheCode(AfterAFence().PressEscape()).Must().SequenceEqual(WithoutALanguage);
   [XFOnUIThread] public void with_Escape_when_something_is_typed_goes_to_the_code_without_a_language() => AfterTypingInTheCode(AfterAFence().Type("cs").PressEscape()).Must().SequenceEqual(WithoutALanguage);

   [XFOnUIThread] public void with_a_click_in_the_text_puts_the_caret_there()
   {
      var editor = AfterAFence("one\n\n‸").Type("cs");
      editor.Window.Click(new Point(300, 18));
      (editor.IsAsking, editor.Type("x").Markdown).Must().Be((false, "onex‸\n\n```\n\n```"));
   }

   [XFOnUIThread] public void by_going_to_another_window_and_back_goes_to_the_code_without_a_language()
   {
      var editor = AfterAFence().Type("cs");
      OpenAnotherWindow();
      editor.Window.SwitchTo();
      AfterTypingInTheCode(editor).Must().SequenceEqual(WithoutALanguage);

      static void OpenAnotherWindow() => _ = new HeadlessWindow(new TextBox());
   }

   [XFOnUIThread] public async Task by_pasting_several_lines_puts_them_in_the_code_without_a_language()
   {
      var editor = await AfterAFence().Paste("one\n  two");
      (editor.IsAsking, editor.Type("x").Markdown).Must().Be((false, "```\none\n  twox‸\n```"));
   }

   [XFOnUIThread] public async Task by_pasting_several_lines_as_text_does_the_same() => (await AfterAFence().Paste("one\n  two", RawInputModifiers.Control | RawInputModifiers.Shift)).Markdown.Must().Be("```\none\n  two‸\n```");

   [XFOnUIThread] public async Task by_pasting_several_lines_tells_the_application_of_the_paste()
   {
      var editor = new EditorThatAsksForALanguage();
      var pasted = new List<string>();
      editor.Editor.Pasted += (_, paste) => pasted.Add(editor.Editor.Document.GetText(paste.Written.Start, paste.Written.Length));
      await editor.Type("```").Paste("one\ntwo");
      pasted.Must().SequenceEqual(["one\ntwo"]);
   }

   [XFOnUIThread] public async Task is_not_done_by_pasting_a_word() => (await AfterAFence().Paste("cs")).Seen.Must().Be(new LanguageBoxAsSeen("cs", Selected: "C# csharp"));
   [XFOnUIThread] public async Task is_not_done_by_pasting_a_word_as_text() => (await AfterAFence().Paste("cs", RawInputModifiers.Control | RawInputModifiers.Shift)).Seen.Must().Be(new LanguageBoxAsSeen("cs", Selected: "C# csharp"));
   [XFOnUIThread] public async Task is_not_done_by_pasting_a_line_with_its_line_break() => (await AfterAFence().Paste("cs\r\n")).Seen.Must().Be(new LanguageBoxAsSeen("cs", Selected: "C# csharp"));

   ///<summary>A menu would take the keyboard from the box, and not give it back.</summary>
   [XFOnUIThread] public void is_not_done_by_the_right_button_which_opens_no_menu()
   {
      var editor = AfterAFence();
      IDesktop.Current.Mouse.RightClick(editor.TextBox);
      editor.Type("cs").Seen.Must().Be(new LanguageBoxAsSeen("cs", Selected: "C# csharp"));
   }

   [XFOnUIThread] public void takes_nothing_with_it_that_was_shown_over_the_text()
   {
      var editor = new EditorThatAsksForALanguage("one\n\n‸") { Editor = { Highlights = [new(new(0, 3), Brushes.Yellow)] } };
      editor.Type("```").PressEscape().Editor.Highlights.Must().HaveCount(1);
   }
}
