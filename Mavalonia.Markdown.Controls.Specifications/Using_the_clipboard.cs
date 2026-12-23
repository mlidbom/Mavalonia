using System.Text;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications;

public abstract class Using_the_clipboard
{
   const RawInputModifiers Ctrl = RawInputModifiers.Control;
   const RawInputModifiers CtrlShift = RawInputModifiers.Control | RawInputModifiers.Shift;

   static readonly DataFormat<byte[]> HtmlFormatOfWindows = DataFormat.CreateBytesPlatformFormat("HTML Format");

   ///<summary>What a Mavalonia older than 0.17.0 put on the clipboard, empty, beside the markdown that it copied as text.</summary>
   static readonly DataFormat<string> MarkerOfAnOlderMavalonia = DataFormat.CreateStringApplicationFormat("Mavalonia.Markdown");

   static EditorInAWindow Editor(string markdown, bool inTheSource = false)
   {
      var editor = new EditorInAWindow(markdown) { Editor = { ShowsSource = inTheSource } };
      editor.Editor.FocusTheView();
      return editor;
   }

   static async Task<string> Press(PhysicalKey key, RawInputModifiers modifiers, string into, string text, string? html = null, bool inTheSource = false, bool asAnOlderMavaloniaCopiedIt = false)
   {
      var editor = Editor(into, inTheSource);
      await PutOnTheClipboard(editor.Window, text, html, asAnOlderMavaloniaCopiedIt);

      editor.Press(key, modifiers);
      await Task.Yield();
      return editor.Markdown;
   }

   static Task PutOnTheClipboard(HeadlessWindow window, string text, string? html, bool asAnOlderMavaloniaCopiedIt = false)
   {
      var item = new DataTransferItem();
      item.SetText(text);
      if(html is not null) item.Set(HtmlFormatOfWindows, Encoding.UTF8.GetBytes($"Version:0.9\r\nStartHTML:0000000030\r\n<html><body>{html}</body></html>"));
      if(asAnOlderMavaloniaCopiedIt) item.Set(MarkerOfAnOlderMavalonia, "");

      return window.PutOnTheClipboard(item);
   }

   public class Copying : Using_the_clipboard
   {
      static async Task<string?> TextCopiedFrom(EditorInAWindow editor, PhysicalKey key, RawInputModifiers modifiers)
      {
         editor.Press(key, modifiers);
         await Task.Yield();
         return await editor.Window.Clipboard.TryGetTextAsync();
      }

      [XFOnUIThread] public async Task with_Ctrl_and_C_copies_the_text_that_is_seen() => (await TextCopiedFrom(Editor("a **⟦b `c`⟧** d"), PhysicalKey.C, Ctrl)).Must().Be("b c");
      [XFOnUIThread] public async Task with_Ctrl_and_C_copies_blocks_on_lines_of_their_own() => (await TextCopiedFrom(Editor("⟦# a\n\nb\n\n1. c\n2. d⟧"), PhysicalKey.C, Ctrl)).Must().Be("a\n\nb\n\n1. c\n2. d");
      [XFOnUIThread] public async Task with_Ctrl_and_Shift_and_C_copies_the_markdown() => (await TextCopiedFrom(Editor("a **⟦b `c`⟧** d"), PhysicalKey.C, CtrlShift)).Must().Be("**b `c`**");

      [XFOnUIThread] public async Task as_markdown_with_the_keys_that_the_application_chooses()
      {
         var editor = Editor("a **⟦b⟧** c");
         editor.Editor.CopyAsMarkdownGesture = new KeyGesture(Key.F2);
         (await TextCopiedFrom(editor, PhysicalKey.F2, RawInputModifiers.None)).Must().Be("**b**");
      }

      [XFOnUIThread] public async Task with_Ctrl_and_C_in_the_source_view_copies_the_markdown_that_is_seen_there() => (await TextCopiedFrom(Editor("a ⟦**b**⟧ c", inTheSource: true), PhysicalKey.C, Ctrl)).Must().Be("**b**");
      [XFOnUIThread] public async Task with_Ctrl_and_Shift_and_C_in_the_source_view_copies_the_markdown() => (await TextCopiedFrom(Editor("a ⟦**b**⟧ c", inTheSource: true), PhysicalKey.C, CtrlShift)).Must().Be("**b**");

      [XFOnUIThread] public async Task cuts_the_text_that_is_seen_with_Ctrl_and_X()
      {
         var editor = Editor("a **⟦b⟧** c");
         new { Clipboard = await TextCopiedFrom(editor, PhysicalKey.X, Ctrl), editor.Markdown }.Must().Satisfy(it => it.Clipboard == "b" && it.Markdown == "a ‸ c");
      }

      ///<summary>Copies from one editor with <paramref name="modifiers"/> and C, and pastes into another, with Ctrl and V, or with Ctrl and Shift and V <paramref name="asText"/>.</summary>
      static async Task<string> PastedInAnotherEditor(string from, RawInputModifiers modifiers = Ctrl, bool asText = false)
      {
         var source = Editor(from);
         source.Press(PhysicalKey.C, modifiers);
         var copied = await source.Window.Clipboard.TryGetDataAsync();

         var editor = Editor("‸");
         await editor.Window.Clipboard.SetDataAsync(copied);
         editor.Press(PhysicalKey.V, asText ? CtrlShift : Ctrl);
         await Task.Yield();
         return editor.Markdown;
      }

      [XFOnUIThread] public async Task and_pasting_in_another_editor_pastes_the_markdown() => (await PastedInAnotherEditor("⟦a **b `c`**\n\n- d⟧")).Must().Be("a **b `c`**\n\n- d‸");
      [XFOnUIThread] public async Task as_markdown_and_pasting_in_another_editor_pastes_the_markdown() => (await PastedInAnotherEditor("⟦a **b `c`**⟧", modifiers: CtrlShift)).Must().Be("a **b `c`**‸");
      [XFOnUIThread] public async Task and_pasting_as_text_in_another_editor_pastes_the_text_that_is_seen() => (await PastedInAnotherEditor("⟦a **b** c⟧", asText: true)).Must().Be("a b c‸");
   }

   public class Pasting_with_Ctrl_and_V : Using_the_clipboard
   {
      static Task<string> Paste(string into, string text, string? html = null) => Press(PhysicalKey.V, Ctrl, into, text, html);

      [XFOnUIThread] public async Task pastes_text_as_the_markdown_it_is() => (await Paste("> a ‸", "**b**\nc")).Must().Be("> a **b**\n> c‸");

      [XFOnUIThread] public async Task pastes_what_an_older_Mavalonia_copied_as_the_markdown_that_its_text_is() => (await Press(PhysicalKey.V, Ctrl, "a ‸", "**b**", "<i>c</i>", asAnOlderMavaloniaCopiedIt: true)).Must().Be("a **b**‸");
      [XFOnUIThread] public async Task pastes_rich_text_as_markdown() => (await Paste("> a ‸", "b c", "<b>b</b> c")).Must().Be("> a **b** c‸");
      [XFOnUIThread] public async Task pastes_a_table_into_a_quote() => (await Paste("> ‸", "A B", "<table><tr><th>A</th><th>B</th></tr></table>")).Must().Be("> | A | B |\n> |---|---|‸");
      [XFOnUIThread] public async Task pastes_rich_text_that_is_nothing_but_code_as_its_text() => (await Paste("‸", "**b**", "<pre>**b**</pre>")).Must().Be("**b**‸");
      [XFOnUIThread] public async Task pastes_rich_text_that_has_no_text_in_it_as_its_text() => (await Paste("‸", "x", "<img src='y'>")).Must().Be("x‸");
      [XFOnUIThread] public async Task pastes_rich_text_into_code_as_its_text() => (await Paste("```\n‸\n```", "b c", "<b>b</b> c")).Must().Be("```\nb c‸\n```");
      [XFOnUIThread] public async Task changes_nothing_when_there_is_only_an_image() => (await Paste("a‸", "", "<img src='y'>")).Must().Be("a‸");
      [XFOnUIThread] public async Task changes_nothing_when_there_is_nothing_on_the_clipboard() => (await Paste("a‸", "")).Must().Be("a‸");
   }

   public class Pasting_with_Ctrl_and_Shift_and_V : Using_the_clipboard
   {
      ///<summary>The text that the rendered view shows after pasting <paramref name="text"/> into <paramref name="into"/>.</summary>
      static async Task<string> ShownAfterPasting(string text, string into)
      {
         var editor = Editor(into);
         await PutOnTheClipboard(editor.Window, text, html: null);
         editor.Press(PhysicalKey.V, CtrlShift);
         await Task.Yield();
         return editor.Shown;
      }

      [XFOnUIThread] public async Task pastes_the_text_of_rich_text() => (await Press(PhysicalKey.V, CtrlShift, "a ‸", "b c", "<b>b</b> c")).Must().Be("a b c‸");
      [XFOnUIThread] public async Task pastes_text_that_looks_like_markup_as_it_is() => (await ShownAfterPasting("b*c*d `e` [f](g)", into: "a ‸")).Must().Be("a b*c*d `e` [f](g)");
      [XFOnUIThread] public async Task pastes_a_path_on_Windows_as_it_is() => (await Press(PhysicalKey.V, CtrlShift, "a ‸", @"C:\Dev\_worktrees\ and *b*")).Must().Be(@"a C:\Dev\_worktrees\ and \*b\*‸");
      [XFOnUIThread] public async Task pastes_a_path_on_Windows_right_after_a_word_as_it_is() => (await ShownAfterPasting(@"C:\Dev\_a", into: "a‸ b")).Must().Be(@"aC:\Dev\_a b");
      [XFOnUIThread] public async Task pastes_a_path_on_Windows_and_other_text_right_after_a_word_as_they_are() => (await ShownAfterPasting(@"C:\Dev\_a *b*", into: "a‸")).Must().Be(@"aC:\Dev\_a *b*");
      [XFOnUIThread] public async Task pastes_a_path_on_Windows_and_another_line_right_after_a_word_as_they_are() => (await ShownAfterPasting("C:\\Dev\\_a\n*b*", into: "> a‸")).Must().Be("aC:\\Dev\\_a\n*b*");
      [XFOnUIThread] public async Task pastes_a_path_on_Windows_right_after_a_word_in_a_cell_as_it_is() => (await ShownAfterPasting(@"C:\Dev\_a|b", into: "| a‸ |\n|---|")).Must().Be(@"aC:\Dev\_a|b");
      [XFOnUIThread] public async Task pastes_lines_that_look_like_blocks_as_they_are() => (await ShownAfterPasting("- b\n1. c\n# d", into: "a\n\n‸")).Must().Be("a\n- b\n1. c\n# d");
      [XFOnUIThread] public async Task pastes_text_that_looks_like_a_task_as_it_is_in_a_list() => (await ShownAfterPasting("[ ] b", into: "- ‸")).Must().Be("[ ] b");
      [XFOnUIThread] public async Task pastes_paragraphs_that_look_like_tasks_as_they_are_in_a_list() => (await ShownAfterPasting("[x] b\n\n[ ] c", into: "- ‸a")).Must().Be("[x] b\n[ ] c\na");
      [XFOnUIThread] public async Task pastes_text_that_looks_like_a_task_into_one_without_escapes() => (await Press(PhysicalKey.V, CtrlShift, "- [ ] ‸", "[x] b")).Must().Be("- [ ] [x] b‸");
      [XFOnUIThread] public async Task pastes_text_that_looks_like_a_task_with_the_caret_after_it() => (await Press(PhysicalKey.V, CtrlShift, "- ‸", "[ ] b")).Must().Be(@"- \[ ] b‸");
      [XFOnUIThread] public async Task pastes_text_that_looks_like_a_task_without_escapes_outside_a_list() => (await Press(PhysicalKey.V, CtrlShift, "‸", "[ ] b")).Must().Be("[ ] b‸");
      [XFOnUIThread] public async Task pastes_lines_between_blank_lines_as_paragraphs() => (await Press(PhysicalKey.V, CtrlShift, "a‸", "b\n\nc")).Must().Be("a\n\nb\n\nc‸");
      [XFOnUIThread] public async Task pastes_text_into_code_as_it_is() => (await Press(PhysicalKey.V, CtrlShift, "```\n‸\n```", "a*b*")).Must().Be("```\na*b*‸\n```");
      [XFOnUIThread] public async Task pastes_text_into_a_cell_of_a_table_as_it_is() => (await ShownAfterPasting("b*c*", into: "| a‸ |\n|---|")).Must().Be("ab*c*");
      [XFOnUIThread] public async Task pastes_text_into_the_markdown_as_it_is_in_the_source_view() => (await Press(PhysicalKey.V, CtrlShift, "a ‸", "*b*", inTheSource: true)).Must().Be("a *b*‸");
   }

   public class Pasting_with_Ctrl_and_Shift_and_Q : Using_the_clipboard
   {
      static Task<string> PasteAsQuote(string into, string text, string? html = null) => Press(PhysicalKey.Q, CtrlShift, into, text, html);

      [XFOnUIThread] public async Task pastes_text_as_a_quote() => (await PasteAsQuote("a‸", "b\n\nc")).Must().Be("a\n\n> b\n>\n> c\n\n‸");
      [XFOnUIThread] public async Task pastes_rich_text_as_a_quote() => (await PasteAsQuote("‸", "b c", "<p><b>b</b></p><ul><li>c</li></ul>")).Must().Be("> **b**\n>\n> - c\n\n‸");
      [XFOnUIThread] public async Task changes_nothing_when_there_is_nothing_on_the_clipboard() => (await PasteAsQuote("a‸", "")).Must().Be("a‸");
   }

   public class Telling_the_application_what_a_paste_wrote : Using_the_clipboard
   {
      ///<summary>The markdown afterwards, with what the <see cref="MarkdownEditor.Pasted"/> event says was written by the paste written as selected. Null when it isn't raised.</summary>
      static async Task<string?> WrittenByPressing(PhysicalKey key, RawInputModifiers modifiers, string into, string text, string? html = null, bool inTheSource = false)
      {
         var editor = Editor(into, inTheSource);
         await PutOnTheClipboard(editor.Window, text, html);
         var pastes = new List<PastedEventArgs>();
         editor.Editor.Pasted += (_, paste) => pastes.Add(paste);

         editor.Press(key, modifiers);
         await Task.Yield();
         return pastes switch
         {
            [] => null,
            [{ Source: MarkdownEditor, Written: var written }] => new MarkdownWithSelection(editor.Editor.Document.Text, new TextSelection(written.Start, written.End)).ToString(),
            _ => throw new InvalidOperationException($"Told of {pastes.Count} pastes, one of them by {pastes[0].Source}.")
         };
      }

      [XFOnUIThread] public async Task with_Ctrl_and_V() => (await WrittenByPressing(PhysicalKey.V, Ctrl, "a ‸", "b", "<b>b</b>")).Must().Be("a ⟦**b**⟧");
      [XFOnUIThread] public async Task with_Ctrl_and_Shift_and_V() => (await WrittenByPressing(PhysicalKey.V, CtrlShift, "a ‸", "b", "<b>b</b>")).Must().Be("a ⟦b⟧");
      [XFOnUIThread] public async Task with_Ctrl_and_Shift_and_Q() => (await WrittenByPressing(PhysicalKey.Q, CtrlShift, "a‸", "b")).Must().Be("a⟦\n\n> b\n\n⟧");
      [XFOnUIThread] public async Task with_Ctrl_and_V_in_the_source_view() => (await WrittenByPressing(PhysicalKey.V, Ctrl, "a ⟦x⟧", "b", "<b>b</b>", inTheSource: true)).Must().Be("a ⟦**b**⟧");
      [XFOnUIThread] public async Task with_Ctrl_and_Shift_and_Q_in_the_source_view() => (await WrittenByPressing(PhysicalKey.Q, CtrlShift, "a‸", "b", inTheSource: true)).Must().Be("a⟦\n\n> b\n\n⟧");
      [XFOnUIThread] public async Task but_not_when_there_is_nothing_on_the_clipboard() => (await WrittenByPressing(PhysicalKey.V, Ctrl, "a‸", "")).Must().BeNull();
   }

   public class In_the_source_view : Using_the_clipboard
   {
      static Task<string> Press(PhysicalKey key, RawInputModifiers modifiers, string into, string text, string? html = null) => Press(key, modifiers, into, text, html, inTheSource: true);

      [XFOnUIThread] public async Task pastes_rich_text_as_markdown_with_Ctrl_and_V() => (await Press(PhysicalKey.V, Ctrl, "a ⟦x⟧", "b c", "<b>b</b> c")).Must().Be("a **b** c‸");
      [XFOnUIThread] public async Task pastes_exactly_where_the_caret_is_in_the_markup_with_Ctrl_and_V() => (await Press(PhysicalKey.V, Ctrl, "a *‸*", "b")).Must().Be("a *b‸*");
      [XFOnUIThread] public async Task pastes_text_with_the_line_breaks_of_the_document_with_Ctrl_and_V() => (await Press(PhysicalKey.V, Ctrl, "x\na ‸", "**b**\r\nc")).Must().Be("x\na **b**\nc‸");
      [XFOnUIThread] public async Task pastes_the_text_of_rich_text_with_Ctrl_and_Shift_and_V() => (await Press(PhysicalKey.V, CtrlShift, "a ‸", "b c", "<b>b</b> c")).Must().Be("a b c‸");
      [XFOnUIThread] public async Task pastes_as_a_quote_with_Ctrl_and_Shift_and_Q() => (await Press(PhysicalKey.Q, CtrlShift, "a‸", "b", "<b>b</b>")).Must().Be("a\n\n> **b**\n\n‸");
   }
}
