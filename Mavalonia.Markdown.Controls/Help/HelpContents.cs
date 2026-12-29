using Avalonia.Input;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Controls.Help;

///<summary>What the help of a <see cref="MarkdownEditor"/> says, with the keys that are set on it now.</summary>
class HelpContents
{
   ///<summary>With spaces that no line is broken at.</summary>
   static readonly string ExampleOfAHeader = "| Name | Price |".Replace(' ', '\u00A0');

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

   HelpSection Text => Section("Text",
                               HelpEntry.Of("Bold", Keys(_editor.ToggleBoldGesture)),
                               HelpEntry.Of("Italic", Keys(_editor.ToggleItalicGesture)),
                               HelpEntry.Of("Strikethrough", Keys(_editor.ToggleStrikethroughGesture)),
                               HelpEntry.Of("Heading", "Type # and a space, or ## for a smaller one"),
                               HelpEntry.Of("Quote", "Type > and a space"),
                               HelpEntry.Of("New paragraph", Keys(_editor.StartNewBlockGesture)),
                               HelpEntry.Of("New line in the paragraph", Keys(_editor.BreakLineGesture)),
                               _editor.SpellChecker is null ? null : HelpEntry.Of("Correct a misspelled word", Keys(_editor.FixSpellingGesture), "right click"));

   HelpSection Lists => Section("Lists",
                                HelpEntry.Of("Bulleted list", Keys(_editor.ToggleBulletedListGesture), "type - and a space"),
                                HelpEntry.Of("Numbered list", Keys(_editor.ToggleNumberedListGesture), "type 1. and a space"),
                                HelpEntry.Of("Task list", Keys(_editor.ToggleTaskListGesture), "type - [ ] and a space"),
                                HelpEntry.Of("Tick a task", "Click its box", Keys(_editor.ToggleTaskGesture)),
                                HelpEntry.Of("Next item", Keys(_editor.StartNewBlockGesture) is {} keys ? $"{keys}. In an empty item, it leaves the list" : null),
                                HelpEntry.Of("Into the item before", "Tab"),
                                HelpEntry.Of("Out of the list", "Shift+Tab"));

   HelpSection Tables => Section("Tables",
                                 HelpEntry.Of("Insert a table", "Insert table in the menu", Keys(_editor.StartNewBlockGesture) is {} keys ? $"type {ExampleOfAHeader} and press {keys}" : null),
                                 HelpEntry.Of("Insert a row or column", new TableGestures(_editor).Description, "+ at the edge of the table", "the menu"),
                                 HelpEntry.Of("Delete a row or column", "The menu"),
                                 HelpEntry.Of("Move a row or column", "Drag the handle at the edge of the table"),
                                 HelpEntry.Of("Next cell", "Tab. In the last cell, it adds a row"),
                                 HelpEntry.Of("Cell before", "Shift+Tab"),
                                 HelpEntry.Of("Cell below", Keys(_editor.StartNewBlockGesture) is {} enter ? $"{enter}. In the last row, it leaves the table" : null));

   HelpSection Code => Section("Code and diagrams",
                               HelpEntry.Of("Code in a line", Keys(_editor.ToggleCodeGesture)),
                               HelpEntry.Of("Block of code", "Type ```"),
                               _editor.CanInsertADiagram ? HelpEntry.Of("Insert a diagram", "Insert diagram in the menu") : null,
                               _editor.CanInsertADiagram ? HelpEntry.Of("Edit a diagram", "Point at it, and click Edit") : null);

   HelpSection Links => Section("Links",
                                HelpEntry.Of("Write a link", "Type [text](address)"),
                                HelpEntry.Of("Open a link", $"{new KeyGesture(Key.None, _editor.Hotkeys.CommandModifiers).ToPlatformText().TrimEnd('+')}+click"));

   HelpSection CopyingAndPasting => Section("Copying and pasting",
                                            HelpEntry.Of("Copy as Markdown", Keys(_editor.CopyAsMarkdownGesture)),
                                            HelpEntry.Of("Paste without formatting", Keys(_editor.PasteTextGesture)),
                                            HelpEntry.Of("Paste as a quote", Keys(_editor.PasteAsQuoteGesture)));

   static HelpSection Section(string title, params IEnumerable<HelpEntry?> entries) => new(title, [..entries.OfType<HelpEntry>()]);

   static string? Keys(KeyGesture? gesture) => gesture?.ToPlatformText();
}
