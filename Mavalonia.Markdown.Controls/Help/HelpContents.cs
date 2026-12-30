using Avalonia.Input;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Controls.Help;

///<summary>What the help of a <see cref="MarkdownEditor"/> says, with the keys that are set on it now.</summary>
class HelpContents
{
   const char NoBreakSpace = (char)0xA0;
   const char WordJoiner = (char)0x2060;

   ///<summary>Broken into lines nowhere: neither at its spaces, nor after a <c>|</c>.</summary>
   static readonly string HeaderExample = "| Name | Price |".Replace("| ", $"|{WordJoiner}{NoBreakSpace}", StringComparison.Ordinal).Replace(' ', NoBreakSpace);

   readonly MarkdownEditor _editor;

   internal HelpContents(MarkdownEditor editor) => _editor = editor;

   ///<summary>The sections. That about what the caret is in is first.</summary>
   internal IReadOnlyList<HelpSection> Sections
   {
      get
      {
         var (text, lists, tables, code) = (Text, Lists, Tables, Code);
         var first = _editor.BlockAtCaret switch
         {
            TableCell => tables,
            CodeBlock => code,
            { Containers: var containers } when containers.OutermostFirst.OfType<ListItem>().Any() => lists,
            _ => text
         };
         return [first, ..new[] { text, lists, tables, code, Links, CopyingAndPasting }.Where(it => it != first)];
      }
   }

   HelpSection Text => CreateSection("Text",
   [
      CreateEntry("Bold", Format(_editor.ToggleBoldGesture)),
      CreateEntry("Italic", Format(_editor.ToggleItalicGesture)),
      CreateEntry("Strikethrough", Format(_editor.ToggleStrikethroughGesture)),
      CreateEntry("Heading", "type # and a space, or ## for a smaller one"),
      CreateEntry("Quote", "type > and a space"),
      CreateEntry("New paragraph", StartNewBlockKeys),
      CreateEntry("New line in the paragraph", InRenderedView(Format(_editor.BreakLineGesture))),
      _editor.SpellChecker is null ? null : CreateEntry("Correct a misspelled word", Format(_editor.FixSpellingGesture), InOurMenu("right click"))
   ]);

   HelpSection Lists => CreateSection("Lists",
   [
      CreateEntry("Bulleted list", Format(_editor.ToggleBulletedListGesture), "type - and a space"),
      CreateEntry("Numbered list", Format(_editor.ToggleNumberedListGesture), "type 1. and a space"),
      CreateEntry("Task list", Format(_editor.ToggleTaskListGesture), "type - [ ] and a space"),
      CreateEntry("Tick a task", InRenderedView("click its box"), Format(_editor.ToggleTaskGesture)),
      CreateEntry("Next item", StartNewBlockKeys is {} keys ? $"{keys}. In an empty item, it leaves the list" : null),
      CreateEntry("Into the item before", "Tab"),
      CreateEntry("Out of the list", "Shift+Tab")
   ]);

   HelpSection Tables => CreateSection("Tables",
   [
      CreateEntry("Insert a table", InOurMenu("Insert table in the menu"), StartNewBlockKeys is {} keys ? $"type {HeaderExample} and press {keys}" : null),
      CreateEntry("Insert a row or column", InRenderedView(new TableGestures(_editor).Description), InRenderedView("+ at the edge of the table"), InOurMenu("the menu")),
      CreateEntry("Delete a row or column", InOurMenu("the menu")),
      CreateEntry("Move a row or column", InRenderedView("drag the handle at the edge of the table")),
      CreateEntry("Next cell", InRenderedView("Tab. In the last cell, it adds a row")),
      CreateEntry("Cell before", InRenderedView("Shift+Tab")),
      CreateEntry("Cell below", StartNewBlockKeys is {} enter ? $"{enter}. In the last row, it leaves the table" : null)
   ]);

   HelpSection Code => CreateSection("Code, diagrams and diffs",
   [
      CreateEntry("Code in a line", Format(_editor.ToggleCodeGesture)),
      CreateEntry("Block of code", "type ```"),
      _editor.CanInsertADiagram ? CreateEntry("Insert a diagram", InOurMenu("Insert diagram in the menu")) : null,
      _editor.CanInsertADiagram ? CreateEntry("Edit a diagram", InRenderedView("point at it, and click Edit")) : null,
      CreateEntry("Edit a diff", InRenderedView("point at it, and click Unified")),
      _editor.CanOpenCode ? CreateEntry("Read any of them in a window", InRenderedView("point at it, and click Open")) : null
   ]);

   HelpSection Links => CreateSection("Links",
   [
      CreateEntry("Write a link", "type [text](address)"),
      CreateEntry("Open a link", $"{Format(new KeyGesture(Key.None, _editor.Hotkeys.CommandModifiers))!.TrimEnd('+')}+click")
   ]);

   HelpSection CopyingAndPasting => CreateSection("Copying and pasting",
   [
      CreateEntry("Copy as Markdown", Format(_editor.CopyAsMarkdownGesture)),
      CreateEntry("Paste without formatting", Format(_editor.PasteTextGesture)),
      CreateEntry("Paste as a quote", Format(_editor.PasteAsQuoteGesture))
   ]);

   static HelpSection CreateSection(string title, IEnumerable<HelpEntry?> entries) => new(title, [..entries.OfType<HelpEntry>()]);

   ///<inheritdoc cref="HelpEntry.CreateOrNull"/>
   static HelpEntry? CreateEntry(string action, params IEnumerable<string?> ways) => HelpEntry.CreateOrNull(action, ways);

   ///<summary>Null where the application has given the editor another menu, or none.</summary>
   string? InOurMenu(string way) => _editor.HasOurMenu ? way : null;

   ///<summary>Null while the source is shown, where there is no such thing, or where the keys do what they do in any text editor.</summary>
   string? InRenderedView(string? way) => _editor.ShowsSource ? null : way;

   string? StartNewBlockKeys => InRenderedView(Format(_editor.StartNewBlockGesture));

   static string? Format(KeyGesture? gesture) => gesture?.ToPlatformText();
}
