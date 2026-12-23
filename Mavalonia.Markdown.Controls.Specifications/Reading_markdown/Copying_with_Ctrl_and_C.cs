using Avalonia.Input;
using Avalonia.Input.Platform;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Html;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

public class Copying_with_Ctrl_and_C
{
   const RawInputModifiers Ctrl = RawInputModifiers.Control;

   static readonly DataFormat<byte[]> HtmlFormat = DataFormat.CreateBytesPlatformFormat("HTML Format");

   [XFOnUIThread] public async Task copies_the_text_that_is_seen_of_what_is_selected() =>
      (await CopiedFrom(new ViewInAWindow("- a **two** b").Select("a", to: "two")).TryGetTextAsync()).Must().Be("a two");

   [XFOnUIThread] public async Task copies_code_without_its_backticks() =>
      (await CopiedFrom(new ViewInAWindow("Look up `SomeSymbol` there").Select("SomeSymbol", to: "SomeSymbol")).TryGetTextAsync()).Must().Be("SomeSymbol");

   [XFOnUIThread] public async Task copies_a_path_as_it_is_shown_with_all_its_backslashes() =>
      (await CopiedFrom(new ViewInAWindow(@"In C:\Dev\a\_b.cs there").Select("C:", to: "b.cs")).TryGetTextAsync()).Must().Be(@"C:\Dev\a\_b.cs");

   [XFOnUIThread] public async Task copies_a_table_as_its_rows_one_to_a_line_and_its_cells_with_tabs_between() =>
      (await CopiedFrom(new ViewInAWindow("| A | B |\n|---|---|\n| 1 | 2 |").Select("A", to: "2")).TryGetTextAsync()).Must().Be("A\tB\n1\t2");

   [XFOnUIThread] public async Task copies_the_markdown_of_what_is_selected_with_Ctrl_and_Shift_and_C() =>
      (await new ViewInAWindow("- a **two** b").Select("a", to: "two").Press(PhysicalKey.C, Ctrl | RawInputModifiers.Shift).Window.Clipboard.TryGetTextAsync()).Must().Be("a **two**");

   [XFOnUIThread] public async Task copies_the_markdown_of_what_is_selected_with_the_keys_that_the_application_chooses()
   {
      var view = new ViewInAWindow("- a **two** b").Select("a", to: "two");
      view.View.CopyAsMarkdownGesture = new KeyGesture(Key.F2);
      (await view.Press(PhysicalKey.F2).Window.Clipboard.TryGetTextAsync()).Must().Be("a **two**");
   }

   [XFOnUIThread] public async Task copies_rich_text_too() =>
      CopiedHtml.ParseHtmlFormatOfWindows((await CopiedFrom(new ViewInAWindow("a **two** b").Select("a", to: "two")).TryGetValueAsync(HtmlFormat))!).Markdown.Must().Be("a **two**");

   [XFOnUIThread] public async Task copies_code_as_text_only() =>
      new { Text = await CopiedFrom(SelectedCode()).TryGetTextAsync(), Html = await CopiedFrom(SelectedCode()).TryGetValueAsync(HtmlFormat) }.Must().Satisfy(it => it.Text == "two" && it.Html == null);

   [XFOnUIThread] public async Task and_pasting_in_an_editor_pastes_the_markdown_as_it_is_written()
   {
      var copied = await CopiedFrom(new ViewInAWindow("__a__ *  b\n\n*  c").Select("a", to: "c")).TryGetDataAsync();
      var editor = new EditorInAWindow("‸");
      await editor.Window.Clipboard.SetDataAsync(copied);
      editor.Press(PhysicalKey.V, Ctrl);
      await Task.Yield();
      editor.Markdown.Must().Be("__a__ *  b\n\n*  c‸");
   }

   static ViewInAWindow SelectedCode() => new ViewInAWindow("```\none two\n```").Select("two", to: "two");

   static IClipboard CopiedFrom(ViewInAWindow view) => view.Press(PhysicalKey.C, Ctrl).Window.Clipboard;
}
