using Avalonia.Controls;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public class The_menu_in_a_table
{
   static MenuOfAControl OpenMenuOf(EditorInAWindow editor)
   {
      editor.Editor.FocusTheView();
      editor.Press(PhysicalKey.ContextMenu);
      return new MenuOfAControl(editor.Editor);
   }

   static async Task<string> After(string item, string markdown = "| a | b |\n|---|---|\n| 1‸ | 2 |", bool inTheSource = false)
   {
      var editor = new EditorInAWindow(markdown) { Editor = { ShowsSource = inTheSource } };
      await OpenMenuOf(editor).Choose(item);
      return editor.Markdown;
   }

   [XFOnUIThread] public void has_what_can_be_done_with_the_table_first_and_nothing_that_can_not_be_in_a_cell() => OpenMenuOf(new EditorInAWindow("| a‸ |\n|---|")).Sections.Must().SequenceEqual(
   [
      "Insert row above, Insert row below, Insert column left, Insert column right", "Delete row, Delete column, Delete table",
      "Cut, Copy, Copy as markdown, Paste, Paste as text, Paste as quote", "Select all", "Bold, Italic, Code, Strikethrough", "Help"
   ]);

   [XFOnUIThread] public void shows_the_keys_that_do_the_same() => OpenMenuOf(new EditorInAWindow("| a‸ |\n|---|")).Shown.Take(5).Must().SequenceEqual(
      ["Insert row above (Shift+Alt+Up Arrow)", "Insert row below (Shift+Alt+Down Arrow)", "Insert column left (Shift+Alt+Left Arrow)", "Insert column right (Shift+Alt+Right Arrow)", "Delete row"]);

   [XFOnUIThread] public void shows_no_such_keys_in_the_source_view_where_they_select_a_rectangle() => OpenMenuOf(new EditorInAWindow("| a‸ |\n|---|") { Editor = { ShowsSource = true } }).Shown.Take(2).Must().SequenceEqual(["Insert row above", "Insert row below"]);

   [XFOnUIThread] public void says_how_many_rows_and_columns_are_selected() => OpenMenuOf(new EditorInAWindow("| a | b | c |\n|---|---|---|\n| 1 | ⟦2 | 3 |\n| 4 | 5 | 6⟧ |")).Shown.Take(7).Select(it => it.Split(" (")[0]).Must().SequenceEqual(
      ["Insert 2 rows above", "Insert 2 rows below", "Insert 2 columns left", "Insert 2 columns right", "Delete 2 rows", "Delete 2 columns", "Delete table"]);

   [XFOnUIThread] public void has_nothing_of_the_table_when_more_than_that_is_selected() => OpenMenuOf(new EditorInAWindow("⟦a\n\n| b⟧ |\n|---|")).Choices.Must().Satisfy(it => !it.Contains("Delete table") && it.Contains("Insert table"));

   [XFOnUIThread] public async Task inserts_a_row_above() => (await After("Insert row above")).Must().Be("| a | b |\n|---|---|\n| ‸ |  |\n| 1 | 2 |");
   [XFOnUIThread] public async Task inserts_a_row_below() => (await After("Insert row below")).Must().Be("| a | b |\n|---|---|\n| 1 | 2 |\n| ‸ |  |");
   [XFOnUIThread] public async Task inserts_a_column_to_the_left() => (await After("Insert column left")).Must().Be("|  | a | b |\n|---|---|---|\n| ‸ | 1 | 2 |");
   [XFOnUIThread] public async Task inserts_a_column_to_the_right() => (await After("Insert column right")).Must().Be("| a |  | b |\n|---|---|---|\n| 1 | ‸ | 2 |");
   [XFOnUIThread] public async Task deletes_the_row() => (await After("Delete row")).Must().Be("| a‸ | b |\n|---|---|");
   [XFOnUIThread] public async Task deletes_the_column() => (await After("Delete column")).Must().Be("| b |\n|---|\n| 2‸ |");
   [XFOnUIThread] public async Task deletes_the_table() => (await After("Delete table")).Must().Be("‸");
   [XFOnUIThread] public async Task does_the_same_in_the_source_view() => (await After("Delete column", inTheSource: true)).Must().Be("| b |\n|---|\n| 2‸ |");

   public class with_items_that_the_application_adds : The_menu_in_a_table
   {
      static IReadOnlyList<string> SectionsWhenTheApplication(Action<MenuOpeningEventArgs> addsItsItems)
      {
         var editor = new EditorInAWindow("| a‸ |\n|---|");
         editor.Editor.MenuOpening += (_, menu) => addsItsItems(menu);
         return [..OpenMenuOf(editor).Sections.Skip(1)];
      }

      static MenuItem Item(string header) => new() { Header = header };

      const string Clipboard = "Cut, Copy, Copy as markdown, Paste, Paste as text, Paste as quote";
      const string Formats = "Bold, Italic, Code, Strikethrough";

      [XFOnUIThread] public void shows_them_after_what_can_be_done_with_the_table() => SectionsWhenTheApplication(it => it.Table!.Add(Item("Sort"))).Must().SequenceEqual(["Delete row, Delete column, Delete table, Sort", Clipboard, "Select all", Formats, "Help"]);

      [XFOnUIThread] public void shows_them_in_sections_that_have_no_items_of_ours_there() => SectionsWhenTheApplication(it =>
      {
         it.Inserting!.Add(Item("Insert image"));
         it.Lists!.Add(Item("Comma-separated list"));
         it.Inserting.Add(Item("Insert date"));
      }).Must().SequenceEqual(["Delete row, Delete column, Delete table", Clipboard, "Select all", Formats, "Comma-separated list", "Insert image, Insert date", "Help"]);
   }
}
