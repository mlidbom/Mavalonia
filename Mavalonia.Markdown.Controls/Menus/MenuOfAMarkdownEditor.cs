using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Controls.SpellChecking;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>The menu that a <see cref="MarkdownEditor"/> has when the application gives it no other.</summary>
class MenuOfAMarkdownEditor : MenuMadeWhenItOpens
{
   readonly MarkdownEditor _editor;

   internal MenuOfAMarkdownEditor(MarkdownEditor editor) : base(editor) => _editor = editor;

   private protected override Point PlaceBelowTheCaret => _editor.CaretRectangle.BottomLeft;

   private protected override MenuOpeningEventArgs MakeOurItems()
   {
      var selectedCells = _editor.SelectedCells;
      return new MenuOpeningEventArgs(
         spelling: CreateSpellingItems(),
         table: selectedCells is null ? null : new TableMenuItems(_editor, selectedCells).Create(),
         clipboard: ItemsOfTheClipboard(),
         selecting: [new MenuCommand("Select all", _editor.SelectAll, _editor.Hotkeys.SelectAll.FirstOrDefault()) { IsEnabled = _editor.Document.TextLength > 0 }],
         formats:
         [
            ToggleOf("Bold", TextFormats.Bold, _editor.ToggleBoldGesture),
            ToggleOf("Italic", TextFormats.Italic, _editor.ToggleItalicGesture),
            ToggleOf("Code", TextFormats.Code, _editor.ToggleCodeGesture),
            ToggleOf("Strikethrough", TextFormats.Strikethrough, _editor.ToggleStrikethroughGesture)
         ],
         lists: selectedCells is null ? ItemsOfTheLists() : [],
         inserting: selectedCells is null ? CreateInsertingItems() : [],
         help: [new MenuCommand("Help", _editor.ShowHelp)]);
   }

   IEnumerable<Control> ItemsOfTheLists() =>
   [
      ToggleOf("Bulleted list", ListKind.Bulleted, _editor.ToggleBulletedListGesture),
      ToggleOf("Numbered list", ListKind.Numbered, _editor.ToggleNumberedListGesture),
      new MenuToggle("Task list", _editor.ToggleTaskList, _editor.ToggleTaskListGesture, _editor.IsInATaskList) { IsEnabled = _editor.CanToggleATaskList }
   ];

   IEnumerable<Control> CreateInsertingItems() =>
   [
      new MenuItem { Header = "Insert table", ItemsSource = new[] { new TableSizePicker(_editor.InsertTable) } },
      new MenuItem { Header = "Insert diagram", IsEnabled = _editor.CanInsertADiagram, ItemsSource = ItemsOfTheTypesOfDiagrams() }
   ];

   IReadOnlyList<Control> ItemsOfTheTypesOfDiagrams() =>
   [
      ..DiagramExamples.WithButtons.Select(InsertionOf),
      new Separator(),
      //bug: Where this submenu doesn't fit on the screen, and so scrolls, the Up and Down keys can't be relied on while the pointer rests on it: as it scrolls, the item that is now under the pointer is selected,
      //     so that Down doesn't get to the last types. Without the pointer there, the keys work, and the mouse wheel always does.
      //     Seen with Avalonia 12.1.5. It looks like Avalonia's own behaviour for a menu that scrolls, but nobody has confirmed that in its code.
      new MenuItem { Header = "More types", ItemsSource = DiagramExamples.Others.Select(InsertionOf).ToList() }
   ];

   MenuCommand InsertionOf(DiagramExample example) => new(example.Name, () => _editor.InsertDiagram(example.Source));

   ///<summary>Null when the caret isn't in a misspelled word.</summary>
   IEnumerable<Control>? CreateSpellingItems() =>
      _editor.SpellingCheck is {} check && check.MisspelledWordAtCaret is {} word ? new SpellingFixes(check, word.Text).CreateItems(this) : null;

   IEnumerable<Control> ItemsOfTheClipboard()
   {
      var keys = _editor.Hotkeys;
      var isAnythingSelected = !_editor.Selection.IsEmpty;

      yield return new MenuCommand("Cut", _editor.Cut, keys.Cut.FirstOrDefault()) { IsEnabled = isAnythingSelected };
      yield return new MenuCommand("Copy", _editor.Copy, keys.Copy.FirstOrDefault()) { IsEnabled = isAnythingSelected };
      if(!WhatIsSeenIsTheMarkdown) yield return new MenuCommand("Copy as markdown", _editor.CopyAsMarkdown, _editor.CopyAsMarkdownGesture) { IsEnabled = isAnythingSelected };
      yield return new MenuCommand("Paste", _editor.Paste, keys.Paste.FirstOrDefault());
      yield return new MenuCommand("Paste as text", _editor.PasteText, _editor.PasteTextGesture);
      yield return new MenuCommand("Paste as quote", _editor.PasteAsQuote, _editor.PasteAsQuoteGesture);
   }

   ///<summary>Whether what is seen is the markdown, as in the source view, where <see cref="MarkdownEditor.Copy"/> copies the markdown already.</summary>
   bool WhatIsSeenIsTheMarkdown => _editor.ShowsSource;

   MenuToggle ToggleOf(string header, TextFormats format, KeyGesture? gesture) =>
      new(header, () => _editor.ToggleFormat(format), gesture, _editor.HasFormat(format)) { IsEnabled = _editor.CanToggleAFormat };

   MenuToggle ToggleOf(string header, ListKind kind, KeyGesture? gesture) =>
      new(header, () => _editor.ToggleList(kind), gesture, _editor.IsInAList(kind)) { IsEnabled = _editor.CanToggleAList };
}
