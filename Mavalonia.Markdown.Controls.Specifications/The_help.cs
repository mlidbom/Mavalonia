using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Help;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class The_help
{
   static HelpView? FindHelp(EditorInAWindow editor) => editor.Editor.OpenHelp?.Popup.Child as HelpView;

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

   [XFOnUIThread] public async Task closes_with_Escape_and_gives_the_keyboard_back_to_the_editor()
   {
      var editor = await EditorWithItsHelpOpen("a‸");
      HeadlessWindow.Around(FindHelp(editor)!).Press(PhysicalKey.Escape);
      editor.Editor.OpenHelp.Must().BeNull();
      editor.Type("b").Markdown.Must().Be("ab‸");
   }

   [XFOnUIThread] public async Task closes_with_its_button()
   {
      var editor = await EditorWithItsHelpOpen("a‸");
      var help = FindHelp(editor)!;
      HeadlessWindow.Around(help).ClickTheCenterOf(help.GetVisualDescendants().OfType<Button>().First());
      editor.Editor.OpenHelp.Must().BeNull();
   }

   [XFOnUIThread] public void starts_with_tables_in_a_table() => FirstSection("| a‸ |\n|---|").Must().Be("Tables");
   [XFOnUIThread] public void starts_with_lists_in_a_list() => FirstSection("- a‸").Must().Be("Lists");
   [XFOnUIThread] public void starts_with_code_in_code() => FirstSection("```\na‸\n```").Must().Be("Code and diagrams");
   [XFOnUIThread] public void starts_with_text_elsewhere() => FirstSection("a‸").Must().Be("Text");

   [XFOnUIThread] public void has_each_section_once() => SectionsOf(new EditorInAWindow("- a‸")).Select(it => it.Title).Must().SequenceEqual(["Lists", "Text", "Tables", "Code and diagrams", "Links", "Copying and pasting"]);

   [XFOnUIThread] public void tells_the_keys_that_the_application_has_set()
   {
      var editor = new EditorInAWindow("a‸") { Editor = { ToggleBoldGesture = new KeyGesture(Key.F2), ToggleItalicGesture = null, StartNewBlockGesture = new KeyGesture(Key.Enter, KeyModifiers.Control) } };
      new { Bold = Way(editor, "Bold"), Italic = Way(editor, "Italic"), Paragraph = Way(editor, "New paragraph"), Below = Way(editor, "Cell below") }.Must()
         .Be(new { Bold = (string?)"F2", Italic = (string?)null, Paragraph = (string?)"Ctrl+Enter", Below = (string?)"Ctrl+Enter. In the last row, it leaves the table" });
   }
}
