using Avalonia.Controls;
using Avalonia.Interactivity;
using Mavalonia.Markdown.Controls.Menus;

namespace Mavalonia.Markdown.Controls;

///<summary>Tells that the menu of a <see cref="MarkdownView"/> or a <see cref="MarkdownEditor"/> is opening, so that the application can add its own items to it.<br/>
///The menu is in sections, separated by separators, such as <see cref="Clipboard"/>. An item that the application adds to a section,<br/>
///such as with <c>menu.Clipboard.Add(quote)</c>, is shown at its end, wherever our items in it are.</summary>
///<remarks>The menu makes its items anew each time it opens, so add them each time.</remarks>
public class MenuOpeningEventArgs : RoutedEventArgs
{
   ///<summary>Lays out the sections in the order that they are shown, leaving out those that are null.</summary>
   internal MenuOpeningEventArgs(IEnumerable<Control> clipboard, IEnumerable<Control> selecting, IEnumerable<Control>? formats = null, IEnumerable<Control>? lists = null, IEnumerable<Control>? inserting = null, IEnumerable<Control>? spelling = null, IEnumerable<Control>? table = null, IEnumerable<Control>? help = null) : base(MarkdownView.MenuOpeningEvent)
   {
      var items = new ItemsInSections();
      Items = items;
      Spelling = spelling is null ? null : items.AddSection(spelling);
      Table = table is null ? null : items.AddSection(table);
      Clipboard = items.AddSection(clipboard);
      Selecting = items.AddSection(selecting);
      Formats = formats is null ? null : items.AddSection(formats);
      Lists = lists is null ? null : items.AddSection(lists);
      Inserting = inserting is null ? null : items.AddSection(inserting);
      Help = help is null ? null : items.AddSection(help);
   }

   ///<summary>What can be done about the misspelled word that the menu of a <see cref="MarkdownEditor"/> is opened at, first in the menu: the suggestions, and Add to dictionary.<br/>
   ///Null when it's opened elsewhere, when the editor has no <see cref="MarkdownEditor.SpellChecker"/>, and in the menu of a <see cref="MarkdownView"/>.</summary>
   public MenuSection? Spelling { get; }

   ///<summary>What can be done with the table that the menu of a <see cref="MarkdownEditor"/> is opened in, after <see cref="Spelling"/>: such as Insert row above, and Delete column.<br/>
   ///Null when it's opened elsewhere, and in the menu of a <see cref="MarkdownView"/>.</summary>
   public MenuSection? Table { get; }

   ///<summary>The items that cut, copy and paste, after <see cref="Table"/>: such as Copy, and Copy link in a <see cref="MarkdownView"/> opened at a link.</summary>
   public MenuSection Clipboard { get; }

   ///<summary>The items that select, after <see cref="Clipboard"/>: Select all.</summary>
   public MenuSection Selecting { get; }

   ///<summary>The formats of text, such as Bold, after <see cref="Selecting"/> in the menu of a <see cref="MarkdownEditor"/>.<br/>
   ///Null in that of a <see cref="MarkdownView"/>, which has none.</summary>
   public MenuSection? Formats { get; }

   ///<summary>The kinds of list, such as Bulleted list and Task list, after <see cref="Formats"/> in the menu of a <see cref="MarkdownEditor"/>. None of ours are in it in a table, which can't have a list in it.<br/>
   ///Null in that of a <see cref="MarkdownView"/>, which has none.</summary>
   public MenuSection? Lists { get; }

   ///<summary>What can be put in the text, such as Insert table and Insert diagram, after <see cref="Lists"/> in the menu of a <see cref="MarkdownEditor"/>. None of ours are in it in a table, which can't have those in it.<br/>
   ///Null in that of a <see cref="MarkdownView"/>, which has none.</summary>
   public MenuSection? Inserting { get; }

   ///<summary>What tells a person what they can do, after <see cref="Inserting"/> in the menu of a <see cref="MarkdownEditor"/>: Help.<br/>
   ///Null in that of a <see cref="MarkdownView"/>, which has none.</summary>
   public MenuSection? Help { get; }

   ///<summary>All the items that the menu is about to show, in their order: ours, those added to the sections, and the separators between the sections.<br/>
   ///The application can also add items anywhere in it, such as a <see cref="Separator"/> followed by its own items at the end,<br/>
   ///and each section still ends just after its last item.</summary>
   public IList<Control> Items { get; }
}
