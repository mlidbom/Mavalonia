using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Help;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class The_help
{
   static HelpView? FindHelp(EditorInAWindow editor) => editor.Editor.ShownHelp?.Popup.Child as HelpView;

   static async Task<EditorInAWindow> EditorWithItsHelpOpen(string markdown)
   {
      var editor = new EditorInAWindow(markdown);
      editor.Press(PhysicalKey.ContextMenu);
      await new MenuOfAControl(editor.Editor).Choose("Help");
      HeadlessWindow.DoWhatIsPending();
      return editor;
   }

   static IReadOnlyList<HelpSection> SectionsOf(EditorInAWindow editor) => new HelpContents(editor.Editor).Sections;
   static string FirstSection(string markdown) => SectionsOf(new EditorInAWindow(markdown))[0].Title;
   static string? Way(EditorInAWindow editor, string action) => SectionsOf(editor).SelectMany(it => it.Entries).SingleOrDefault(it => it.Action == action)?.Way;

   [XFOnUIThread] public async Task is_opened_from_the_menu() => FindHelp(await EditorWithItsHelpOpen("a‸")).Must().NotBeNull();

   [XFOnUIThread] public async Task shows_what_a_person_can_do()
   {
      var texts = FindHelp(await EditorWithItsHelpOpen("| a‸ |\n|---|"))!.GetVisualDescendants().OfType<TextBlock>().Select(it => it.Text).ToList();
      texts.Must().Satisfy(it => it.Contains("Tables") && it.Contains("Next cell") && it.Contains("Tab. In the last cell, it adds a row"));
   }

   [XFOnUIThread] public async Task breaks_no_line_inside_the_example_of_a_table()
   {
      var text = FindHelp(await EditorWithItsHelpOpen("| a‸ |\n|---|"))!.GetVisualDescendants().OfType<TextBlock>().Single(it => it.Text!.Contains("Price", StringComparison.Ordinal));
      text.TextLayout.TextLines.Select(it => string.Concat(text.Text!.Skip(it.FirstTextSourceIndex).Take(it.Length))).Must().Satisfy(lines => lines.Any(it => it.Contains("Name", StringComparison.Ordinal) && it.Contains("Price", StringComparison.Ordinal)));
   }

   [XFOnUIThread] public async Task closes_with_Escape_and_gives_the_keyboard_back_to_the_editor()
   {
      var editor = await EditorWithItsHelpOpen("a‸");
      HeadlessWindow.Around(FindHelp(editor)!).Press(PhysicalKey.Escape);
      editor.Editor.ShownHelp.Must().BeNull();
      editor.Type("b").Markdown.Must().Be("ab‸");
   }

   [XFOnUIThread] public async Task closes_with_its_button()
   {
      var editor = await EditorWithItsHelpOpen("a‸");
      var help = FindHelp(editor)!;
      HeadlessWindow.Around(help).ClickTheCenterOf(help.GetVisualDescendants().OfType<Button>().First());
      editor.Editor.ShownHelp.Must().BeNull();
   }

   [XFOnUIThread] public async Task scrolls_with_the_keys()
   {
      var help = FindHelp(await EditorWithItsHelpOpen("a‸"))!;
      var scroller = help.GetVisualDescendants().OfType<ScrollViewer>().First();
      var window = HeadlessWindow.Around(help);

      OffsetAfter(PhysicalKey.ArrowDown).Must().BeGreaterThan(0);
      OffsetAfter(PhysicalKey.End).Must().Be(scroller.ScrollBarMaximum.Y);
      OffsetAfter(PhysicalKey.PageUp).Must().BeLessThan(scroller.ScrollBarMaximum.Y);
      OffsetAfter(PhysicalKey.Home).Must().Satisfy(it => it <= 0);

      double OffsetAfter(PhysicalKey key)
      {
         window.Press(key);
         return scroller.Offset.Y;
      }
   }

   [XFOnUIThread] public void is_not_shown_when_the_editor_is_taken_out_of_its_window_before_that()
   {
      var editor = new EditorInAWindow("a‸");
      editor.Editor.ShowHelp();
      editor.Window.Content = new Panel();
      editor.Editor.ShownHelp.Must().BeNull();
   }

   [XFOnUIThread] public async Task closes_when_the_editor_is_taken_out_of_its_window()
   {
      var editor = await EditorWithItsHelpOpen("a‸");
      editor.Window.Content = new Panel();
      editor.Editor.ShownHelp.Must().BeNull();
   }

   [XFOnUIThread] public void tells_nothing_of_our_menu_where_the_application_has_another()
   {
      var editor = new EditorInAWindow("| a‸ |\n|---|") { Editor = { ContextFlyout = new MenuFlyout() } };
      new { Insert = Way(editor, "Insert a row or column"), Delete = Way(editor, "Delete a row or column") }.Must()
         .Be(new { Insert = (string?)"Shift+Alt+arrow key, or + at the edge of the table", Delete = (string?)null });
   }

   [XFOnUIThread] public void starts_with_tables_in_a_table() => FirstSection("| a‸ |\n|---|").Must().Be("Tables");
   [XFOnUIThread] public void starts_with_lists_in_a_list() => FirstSection("- a‸").Must().Be("Lists");
   [XFOnUIThread] public void starts_with_code_in_code() => FirstSection("```\na‸\n```").Must().Be("Code, diagrams and diffs");
   [XFOnUIThread] public void starts_with_text_elsewhere() => FirstSection("a‸").Must().Be("Text");

   [XFOnUIThread] public void tells_only_what_can_be_done_in_the_source_view_while_that_is_shown()
   {
      var editor = new EditorInAWindow("| a‸ |\n|---|") { Editor = { ShowsSource = true } };
      SectionsOf(editor)[0].Entries.Must().SequenceEqual([new HelpEntry("Insert a table", "Insert table in the menu"), new HelpEntry("Insert a row or column", "The menu"), new HelpEntry("Delete a row or column", "The menu")]);
      new { Paragraph = Way(editor, "New paragraph"), Tick = Way(editor, "Tick a task"), Bold = Way(editor, "Bold") }.Must().Be(new { Paragraph = (string?)null, Tick = (string?)null, Bold = (string?)"Ctrl+B" });
   }

   [XFOnUIThread] public void tells_how_to_open_code_in_a_window_only_in_the_view_that_shows_its_buttons()
   {
      var editor = new EditorInAWindow("a‸");
      var inTheRenderedView = Way(editor, "Read any of them in a window");
      editor.Editor.ShowsSource = true;
      (inTheRenderedView, Way(editor, "Read any of them in a window")).Must().Be(("Point at it, and click Open", (string?)null));
   }

   [XFOnUIThread] public void has_each_section_once() => SectionsOf(new EditorInAWindow("- a‸")).Select(it => it.Title).Must().SequenceEqual(["Lists", "Text", "Tables", "Code, diagrams and diffs", "Links", "Copying and pasting"]);

   [XFOnUIThread] public void tells_the_keys_that_the_application_has_set()
   {
      var editor = new EditorInAWindow("a‸") { Editor = { ToggleBoldGesture = new KeyGesture(Key.F2), ToggleItalicGesture = null, StartNewBlockGesture = new KeyGesture(Key.Enter, KeyModifiers.Control) } };
      new { Bold = Way(editor, "Bold"), Italic = Way(editor, "Italic"), Paragraph = Way(editor, "New paragraph"), Below = Way(editor, "Cell below") }.Must()
         .Be(new { Bold = (string?)"F2", Italic = (string?)null, Paragraph = (string?)"Ctrl+Enter", Below = (string?)"Ctrl+Enter. In the last row, it leaves the table" });
   }
}
