using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.VisualTree;
using AvaloniaEdit;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public abstract class Using_the_menu
{
   static EditorInAWindow Editor(string markdown, bool inTheSource = false)
   {
      var editor = new EditorInAWindow(markdown) { Editor = { ShowsSource = inTheSource } };
      editor.Editor.FocusTheView();
      return editor;
   }

   ///<summary>Opens the menu with the keyboard, so that what is selected stays so.</summary>
   static MenuOfAControl OpenMenuOf(EditorInAWindow editor)
   {
      editor.Press(PhysicalKey.ContextMenu);
      return new MenuOfAControl(editor.Editor);
   }

   static readonly string[] TheItemsWithTheKeysThatDoTheSame =
   [
      "Cut (Ctrl+X)", "Copy (Ctrl+C)", "Copy as markdown (Ctrl+Shift+C)", "Paste (Ctrl+V)", "Paste as text (Ctrl+Shift+V)", "Paste as quote (Ctrl+Shift+Q)", "Select all (Ctrl+A)",
      "Bold (Ctrl+B)", "Italic (Ctrl+I)", "Code (Ctrl+E)", "Strikethrough (Ctrl+Shift+X)", "Bulleted list (Ctrl+Shift+8)", "Numbered list (Ctrl+Shift+7)", "Task list (Ctrl+Shift+9)", "Insert table", "Insert diagram", "Help"
   ];

   ///<summary>Where what is seen is the markdown, so that Copy copies that.</summary>
   static readonly string[] TheItemsWithTheKeysThatDoTheSameInTheSourceView = [..TheItemsWithTheKeysThatDoTheSame.Where(it => !it.StartsWith("Copy as markdown", StringComparison.Ordinal))];

   static async Task<(string Markdown, string? Clipboard)> Choose(string item, string into, bool inTheSource, string clipboard = "x")
   {
      var editor = Editor(into, inTheSource);
      await editor.Window.Clipboard.SetTextAsync(clipboard);
      await OpenMenuOf(editor).Choose(item);
      return (editor.Markdown, await editor.Window.Clipboard.TryGetTextAsync());
   }

   public class Opening : Using_the_menu
   {
      static bool IsOpenAfterARightClick(EditorInAWindow editor)
      {
         editor.Window.RightClick(new Point(60, 18));
         return new MenuOfAControl(editor.Editor).IsOpen;
      }

      [XFOnUIThread] public void is_done_with_the_right_button_in_the_rendered_view() => IsOpenAfterARightClick(Editor("one two‸")).Must().BeTrue();
      [XFOnUIThread] public void is_done_with_the_right_button_in_the_source_view() => IsOpenAfterARightClick(Editor("one two‸", inTheSource: true)).Must().BeTrue();
      [XFOnUIThread] public void is_done_with_the_menu_key_in_the_rendered_view() => OpenMenuOf(Editor("one‸")).IsOpen.Must().BeTrue();
      [XFOnUIThread] public void is_done_with_the_menu_key_in_the_source_view() => OpenMenuOf(Editor("one‸", inTheSource: true)).IsOpen.Must().BeTrue();

      [XFOnUIThread] public void opens_below_the_caret_when_it_is_opened_with_the_keyboard()
      {
         var editor = Editor("one\n\n‸two");
         var place = OpenMenuOf(editor).Place;
         place.Must().Satisfy(it => Point.Distance(it, new Point(10, 10 + 17 + 14 + 17)) < 8);
      }

      [XFOnUIThread] public void opens_below_the_caret_when_it_is_opened_with_the_keyboard_in_the_source_view()
      {
         var editor = Editor("one\n\n‸two", inTheSource: true);
         var place = OpenMenuOf(editor).Place;
         place.Must().Satisfy(it => Point.Distance(it, new Point(10, 10 + 3 * 19)) < 8);
      }

      [XFOnUIThread] public void opens_the_menu_of_the_application_instead_when_there_is_one()
      {
         var editor = Editor("one two‸");
         var menuOfTheApplication = new ContextMenu { ItemsSource = new[] { new MenuItem { Header = "Quote" } } };
         editor.Editor.ContextMenu = menuOfTheApplication;
         var ours = new MenuOfAControl(editor.Editor);
         editor.Window.RightClick(new Point(60, 18));
         new { Theirs = menuOfTheApplication.IsOpen, Ours = ours.IsOpen }.Must().Satisfy(it => it.Theirs && !it.Ours);
      }

      [XFOnUIThread] public void opens_the_flyout_of_the_application_instead_when_there_is_one()
      {
         var editor = Editor("one two‸");
         var ours = new MenuOfAControl(editor.Editor);
         var flyoutOfTheApplication = new MenuFlyout { ItemsSource = new[] { new MenuItem { Header = "Quote" } } };
         editor.Editor.ContextFlyout = flyoutOfTheApplication;
         editor.Window.RightClick(new Point(60, 18));
         new { Theirs = flyoutOfTheApplication.IsOpen, Ours = ours.IsOpen }.Must().Satisfy(it => it.Theirs && !it.Ours);
      }

      [XFOnUIThread] public void opens_none_when_the_application_wants_none()
      {
         var editor = Editor("one two‸");
         var ours = new MenuOfAControl(editor.Editor);
         editor.Editor.ContextFlyout = null;
         editor.Window.RightClick(new Point(60, 18));
         ours.IsOpen.Must().BeFalse();
      }
   }

   public class The_right_button : Using_the_menu
   {
      static string MarkdownAfterARightClick(string markdown, double x, bool inTheSource = false)
      {
         var editor = Editor(markdown, inTheSource);
         Visual view = inTheSource ? editor.Editor.GetVisualDescendants().OfType<TextEditor>().Single() : editor.RenderedView;
         editor.Window.RightClick(editor.Window.PointOf(view, new Point(10 + x, 18)));
         return editor.Markdown;
      }

      [XFOnUIThread] public void puts_the_caret_where_it_is_pressed() => MarkdownAfterARightClick("‸one two", x: 300).Must().Be("one two‸");
      [XFOnUIThread] public void puts_the_caret_where_it_is_pressed_outside_of_the_selection() => MarkdownAfterARightClick("⟦one⟧ two", x: 300).Must().Be("one two‸");
      [XFOnUIThread] public void leaves_the_selection_that_it_is_pressed_in() => MarkdownAfterARightClick("⟦one two⟧", x: 10).Must().Be("⟦one two⟧");
      [XFOnUIThread] public void puts_the_caret_where_it_is_pressed_in_the_source_view() => MarkdownAfterARightClick("one two three‸", x: 1, inTheSource: true).Must().Be("‸one two three");
      [XFOnUIThread] public void puts_the_caret_where_it_is_pressed_outside_of_the_selection_in_the_source_view() => MarkdownAfterARightClick("one two ⟦three⟧", x: 1, inTheSource: true).Must().Be("‸one two three");
      [XFOnUIThread] public void leaves_the_selection_that_it_is_pressed_in_in_the_source_view() => MarkdownAfterARightClick("⟦one two⟧", x: 10, inTheSource: true).Must().Be("⟦one two⟧");
   }

   public class The_items : Using_the_menu
   {
      [XFOnUIThread] public void tell_the_keys_that_do_the_same() => OpenMenuOf(Editor("⟦one⟧")).Shown.Must().SequenceEqual(TheItemsWithTheKeysThatDoTheSame);
      [XFOnUIThread] public void tell_the_keys_that_do_the_same_in_the_source_view() => OpenMenuOf(Editor("⟦one⟧", inTheSource: true)).Shown.Must().SequenceEqual(TheItemsWithTheKeysThatDoTheSameInTheSourceView);

      [XFOnUIThread] public void tell_the_keys_that_the_application_has_chosen()
      {
         var editor = Editor("⟦one⟧");
         editor.Editor.PasteAsQuoteGesture = new KeyGesture(Key.F2);
         editor.Editor.PasteTextGesture = null;
         OpenMenuOf(editor).Shown.Must().Satisfy(it => it.Contains("Paste as text") && it.Contains("Paste as quote (F2)"));
      }

      [XFOnUIThread] public void can_all_be_chosen_when_something_is_selected() => OpenMenuOf(Editor("⟦one⟧")).Choices.Must().HaveCount(17);
      [XFOnUIThread] public void can_not_cut_or_copy_when_nothing_is_selected() => OpenMenuOf(Editor("one‸")).Choices.Must().Satisfy(it => !it.Contains("Cut") && !it.Contains("Copy") && !it.Contains("Copy as markdown") && it.Count == 14);
      [XFOnUIThread] public void can_not_cut_copy_or_select_all_when_the_document_is_empty() => OpenMenuOf(Editor("‸")).Choices.Must().Satisfy(it => !it.Contains("Cut") && !it.Contains("Copy") && !it.Contains("Select all") && it.Count == 13);
      [XFOnUIThread] public void can_not_format_in_the_source_view_when_nothing_is_selected() => OpenMenuOf(Editor("one‸", inTheSource: true)).Choices.Must().Satisfy(it => !it.Contains("Bold") && !it.Contains("Code") && it.Contains("Bulleted list"));
      [XFOnUIThread] public void can_not_make_a_list_of_a_code_block() => OpenMenuOf(Editor("```\none‸\n```")).Choices.Must().Satisfy(it => !it.Contains("Bulleted list") && !it.Contains("Numbered list") && !it.Contains("Task list"));
      [XFOnUIThread] public void can_make_a_list_but_no_task_of_a_heading() => OpenMenuOf(Editor("# one‸")).Choices.Must().Satisfy(it => it.Contains("Bulleted list") && !it.Contains("Task list"));
   }

   public class Items_that_the_application_adds : Using_the_menu
   {
      readonly EditorInAWindow _editor = Editor("⟦one⟧");
      readonly List<string> _chosen = [];
      int _timesAsked;

      public Items_that_the_application_adds() => _editor.Editor.MenuOpening += AddTheItemsOfTheApplication;

      void AddTheItemsOfTheApplication(object? sender, MenuOpeningEventArgs menu)
      {
         _timesAsked++;
         var editInAWindow = new MenuItem { Header = "Edit in a window" };
         editInAWindow.Click += (_, _) => _chosen.Add("Edit in a window");
         menu.Items.Add(new Separator());
         menu.Items.Add(editInAWindow);
      }

      [XFOnUIThread] public void are_shown_after_ours() => OpenMenuOf(_editor).Shown.Must().SequenceEqual([..TheItemsWithTheKeysThatDoTheSame, "Edit in a window"]);

      [XFOnUIThread] public void are_shown_after_ours_in_the_source_view()
      {
         _editor.Editor.ShowsSource = true;
         OpenMenuOf(_editor).Shown.Must().SequenceEqual([..TheItemsWithTheKeysThatDoTheSameInTheSourceView, "Edit in a window"]);
      }

      [XFOnUIThread] public async Task do_what_the_application_has_them_do()
      {
         await OpenMenuOf(_editor).Choose("Edit in a window");
         _chosen.Must().SequenceEqual(["Edit in a window"]);
      }

      [XFOnUIThread] public void are_asked_for_once_each_time_the_menu_opens()
      {
         OpenMenuOf(_editor).Close();
         _editor.Editor.FocusTheView();
         OpenMenuOf(_editor);
         _timesAsked.Must().Be(2);
      }

      [XFOnUIThread] public void can_be_added_by_a_handler_on_what_the_editor_is_in()
      {
         var editor = Editor("⟦one⟧");
         ((Control)editor.Editor.Parent!).AddHandler(MarkdownEditor.MenuOpeningEvent, (_, menu) => menu.Items.Add(new MenuItem { Header = "Quote" }));
         OpenMenuOf(editor).Shown.Must().SequenceEqual([..TheItemsWithTheKeysThatDoTheSame, "Quote"]);
      }
   }

   public class Items_that_the_application_adds_to_a_section : Using_the_menu
   {
      const string Clipboard = "Cut, Copy, Copy as markdown, Paste, Paste as text, Paste as quote";
      const string Selecting = "Select all";
      const string Formats = "Bold, Italic, Code, Strikethrough";
      const string Lists = "Bulleted list, Numbered list, Task list";
      const string Inserting = "Insert table, Insert diagram";
      const string Help = "Help";

      readonly EditorInAWindow _editor = Editor("⟦one⟧");

      [XFOnUIThread] public void are_shown_at_the_end_of_the_clipboard() => SectionsWhenTheApplication(it => it.Clipboard.Add(Item("Quote"))).Must().SequenceEqual([$"{Clipboard}, Quote", Selecting, Formats, Lists, Inserting, Help]);
      [XFOnUIThread] public void are_shown_at_the_end_of_selecting() => SectionsWhenTheApplication(it => it.Selecting.Add(Item("Select the paragraph"))).Must().SequenceEqual([Clipboard, $"{Selecting}, Select the paragraph", Formats, Lists, Inserting, Help]);
      [XFOnUIThread] public void are_shown_at_the_end_of_the_formats() => SectionsWhenTheApplication(it => it.Formats!.Add(Item("Highlight"))).Must().SequenceEqual([Clipboard, Selecting, $"{Formats}, Highlight", Lists, Inserting, Help]);
      [XFOnUIThread] public void are_shown_at_the_end_of_the_lists() => SectionsWhenTheApplication(it => it.Lists!.Add(Item("Definition list"))).Must().SequenceEqual([Clipboard, Selecting, Formats, $"{Lists}, Definition list", Inserting, Help]);
      [XFOnUIThread] public void are_shown_after_what_can_be_inserted() => SectionsWhenTheApplication(it => it.Inserting!.Add(Item("Insert date"))).Must().SequenceEqual([Clipboard, Selecting, Formats, Lists, $"{Inserting}, Insert date", Help]);

      [XFOnUIThread] public void are_shown_after_the_help() => SectionsWhenTheApplication(it => it.Help!.Add(Item("About"))).Must().SequenceEqual([Clipboard, Selecting, Formats, Lists, Inserting, $"{Help}, About"]);

      [XFOnUIThread] public void are_shown_at_the_end_of_the_clipboard_in_the_source_view()
      {
         _editor.Editor.ShowsSource = true;
         SectionsWhenTheApplication(it => it.Clipboard.Add(Item("Quote"))).Must().SequenceEqual(["Cut, Copy, Paste, Paste as text, Paste as quote, Quote", Selecting, Formats, Lists, Inserting, Help]);
      }

      [XFOnUIThread] public void are_shown_in_the_order_that_they_are_added() => SectionsWhenTheApplication(it =>
      {
         it.Formats!.Add(Item("Highlight"));
         it.Formats.Add(Item("Underline"));
      }).Must().SequenceEqual([Clipboard, Selecting, $"{Formats}, Highlight, Underline", Lists, Inserting, Help]);

      [XFOnUIThread] public void are_shown_at_the_end_of_the_section_also_when_the_application_inserts_and_removes_items_anywhere_in_Items() => SectionsWhenTheApplication(it =>
      {
         it.Items.Insert(0, Item("First"));
         it.Items.Remove(it.Items.OfType<MenuItem>().Single(item => (string?)item.Header == "Paste as text"));
         it.Clipboard.Add(Item("Quote"));
         it.Formats!.Add(Item("Highlight"));
      }).Must().SequenceEqual(["First, Cut, Copy, Copy as markdown, Paste, Paste as quote, Quote", Selecting, $"{Formats}, Highlight", Lists, Inserting, Help]);

      [XFOnUIThread] public void are_shown_before_what_the_application_adds_after_ours_with_Items() => SectionsWhenTheApplication(it =>
      {
         it.Items.Add(new Separator());
         it.Items.Add(Item("Edit in a window"));
         it.Lists!.Add(Item("Definition list"));
      }).Must().SequenceEqual([Clipboard, Selecting, Formats, $"{Lists}, Definition list", Inserting, Help, "Edit in a window"]);

      ///<summary>The section ends just after its last item: what <see cref="MenuOpeningEventArgs.Items"/> puts after that is after the section, also when it's before the separator.</summary>
      [XFOnUIThread] public void are_shown_before_what_the_application_inserts_with_Items_between_the_section_and_its_separator() => SectionsWhenTheApplication(it =>
      {
         it.Items.Insert(it.Items.IndexOf(it.Items.OfType<Separator>().First()), Item("Quote"));
         it.Clipboard.Add(Item("Quote all"));
      }).Must().SequenceEqual([$"{Clipboard}, Quote all, Quote", Selecting, Formats, Lists, Inserting, Help]);

      IReadOnlyList<string> SectionsWhenTheApplication(Action<MenuOpeningEventArgs> addsItsItems)
      {
         _editor.Editor.MenuOpening += (_, menu) => addsItsItems(menu);
         return OpenMenuOf(_editor).Sections;
      }

      static MenuItem Item(string header) => new() { Header = header };
   }

   public class The_check_marks : Using_the_menu
   {
      ///<summary>The items that the menu shows a check mark beside, with the editor <paramref name="inTheSource"/> or not. The frame of the menu is saved for inspection, named after <paramref name="specification"/>.</summary>
      static IReadOnlyList<string> CheckedIn(string markdown, bool inTheSource = false, [CallerMemberName] string specification = "")
      {
         var menu = OpenMenuOf(Editor(markdown, inTheSource));
         menu.RenderFrame().SaveForInspectionAs($"The menu, {specification}");
         return menu.Checked;
      }

      [XFOnUIThread] public void are_beside_the_formats_of_what_is_selected() => CheckedIn("***⟦one⟧*** two").Must().SequenceEqual(["Bold", "Italic"]);
      [XFOnUIThread] public void are_beside_no_format_that_only_some_of_what_is_selected_has() => CheckedIn("⟦**one** two⟧").Must().BeEmpty();
      [XFOnUIThread] public void are_beside_the_formats_of_what_is_typed_at_the_caret() => CheckedIn("`one‸` two").Must().SequenceEqual(["Code"]);
      [XFOnUIThread] public void are_beside_the_formats_of_what_is_typed_at_the_caret_in_the_source_view() => CheckedIn("~~one‸~~", inTheSource: true).Must().SequenceEqual(["Strikethrough"]);
      [XFOnUIThread] public void are_beside_the_kind_of_list_that_the_caret_is_in() => CheckedIn("1. one‸").Must().SequenceEqual(["Numbered list"]);
      [XFOnUIThread] public void are_beside_the_kind_of_list_that_all_that_is_selected_is_in() => CheckedIn("- ⟦one\n- two⟧").Must().SequenceEqual(["Bulleted list"]);
      [XFOnUIThread] public void are_beside_no_kind_of_list_that_only_some_of_what_is_selected_is_in() => CheckedIn("⟦one\n\n- two⟧").Must().BeEmpty();
      [XFOnUIThread] public void are_beside_the_task_list_and_the_kind_of_list_when_all_that_is_selected_are_tasks() => CheckedIn("1. [ ] ⟦one\n2. [x] two⟧").Must().SequenceEqual(["Numbered list", "Task list"]);
      [XFOnUIThread] public void are_beside_the_task_list_when_the_caret_is_in_a_task_in_the_source_view() => CheckedIn("- [ ] one‸", inTheSource: true).Must().SequenceEqual(["Bulleted list", "Task list"]);
      [XFOnUIThread] public void are_not_beside_the_task_list_when_only_some_of_what_is_selected_are_tasks() => CheckedIn("- ⟦one\n- [ ] two⟧").Must().SequenceEqual(["Bulleted list"]);
   }

   public class In_the_rendered_view : Using_the_menu
   {
      [XFOnUIThread] public async Task Cut_cuts_the_text_that_is_seen_of_what_is_selected() => (await Choose("Cut", "a **⟦b⟧** c", inTheSource: false)).Must().Satisfy(it => it.Clipboard == "b" && it.Markdown == "a ‸ c");
      [XFOnUIThread] public async Task Copy_copies_the_text_that_is_seen_of_what_is_selected() => (await Choose("Copy", "a **⟦b⟧** c", inTheSource: false)).Must().Satisfy(it => it.Clipboard == "b" && it.Markdown == "a **⟦b⟧** c");
      [XFOnUIThread] public async Task Copy_as_markdown_copies_the_markdown_of_what_is_selected() => (await Choose("Copy as markdown", "a **⟦b⟧** c", inTheSource: false)).Must().Satisfy(it => it.Clipboard == "**b**" && it.Markdown == "a **⟦b⟧** c");
      [XFOnUIThread] public async Task Paste_pastes() => (await Choose("Paste", "a ⟦b⟧", inTheSource: false)).Markdown.Must().Be("a x‸");
      [XFOnUIThread] public async Task Paste_as_text_pastes() => (await Choose("Paste as text", "a ⟦b⟧", inTheSource: false)).Markdown.Must().Be("a x‸");
      [XFOnUIThread] public async Task Paste_as_quote_pastes_a_quote() => (await Choose("Paste as quote", "a‸", inTheSource: false)).Markdown.Must().Be("a\n\n> x\n\n‸");
      [XFOnUIThread] public async Task Select_all_selects_all() => (await Choose("Select all", "a‸\n\nb", inTheSource: false)).Markdown.Must().Be("⟦a\n\nb⟧");
      [XFOnUIThread] public async Task Bold_makes_what_is_selected_bold() => (await Choose("Bold", "a ⟦b⟧ c", inTheSource: false)).Markdown.Must().Be("a ⟦**b⟧** c");
      [XFOnUIThread] public async Task Code_makes_what_is_typed_next_code() => (await ChooseAndType("Code", "a ‸", "b")).Must().Be("a `b‸`");
      [XFOnUIThread] public async Task Bulleted_list_makes_the_paragraph_an_item_of_a_bulleted_list() => (await Choose("Bulleted list", "a‸", inTheSource: false)).Markdown.Must().Be("- a‸");
      [XFOnUIThread] public async Task Numbered_list_takes_the_item_out_of_its_numbered_list() => (await Choose("Numbered list", "1. a‸", inTheSource: false)).Markdown.Must().Be("a‸");
      [XFOnUIThread] public async Task Task_list_makes_the_item_of_a_numbered_list_a_task() => (await Choose("Task list", "1. a‸", inTheSource: false)).Markdown.Must().Be("1. [ ] a‸");

      static async Task<string> ChooseAndType(string item, string into, string text)
      {
         var editor = Editor(into);
         await OpenMenuOf(editor).Choose(item);
         return editor.Type(text).Markdown;
      }
   }

   public class In_the_source_view : Using_the_menu
   {
      [XFOnUIThread] public async Task Cut_cuts_what_is_selected() => (await Choose("Cut", "a **⟦b⟧** c", inTheSource: true)).Must().Satisfy(it => it.Clipboard == "b" && it.Markdown == "a **‸** c");
      [XFOnUIThread] public async Task Copy_copies_what_is_selected() => (await Choose("Copy", "a **⟦b⟧** c", inTheSource: true)).Must().Satisfy(it => it.Clipboard == "b" && it.Markdown == "a **⟦b⟧** c");
      [XFOnUIThread] public async Task Paste_pastes() => (await Choose("Paste", "a ⟦b⟧", inTheSource: true)).Markdown.Must().Be("a x‸");
      [XFOnUIThread] public async Task Paste_as_text_pastes() => (await Choose("Paste as text", "a ⟦b⟧", inTheSource: true)).Markdown.Must().Be("a x‸");
      [XFOnUIThread] public async Task Paste_as_quote_pastes_a_quote() => (await Choose("Paste as quote", "a‸", inTheSource: true)).Markdown.Must().Be("a\n\n> x\n\n‸");
      [XFOnUIThread] public async Task Select_all_selects_all() => (await Choose("Select all", "a‸\n\nb", inTheSource: true)).Markdown.Must().Be("⟦a\n\nb⟧");
      [XFOnUIThread] public async Task Italic_makes_what_is_selected_italic() => (await Choose("Italic", "a ⟦b⟧ c", inTheSource: true)).Markdown.Must().Be("a ⟦*b⟧* c");
      [XFOnUIThread] public async Task Numbered_list_makes_the_paragraph_an_item_of_a_numbered_list() => (await Choose("Numbered list", "a‸", inTheSource: true)).Markdown.Must().Be("1. a‸");
      [XFOnUIThread] public async Task Task_list_makes_the_paragraph_a_task() => (await Choose("Task list", "a‸", inTheSource: true)).Markdown.Must().Be("- [ ] a‸");
   }
}
