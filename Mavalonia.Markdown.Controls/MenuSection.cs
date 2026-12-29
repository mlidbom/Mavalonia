using Avalonia.Controls;
using Mavalonia.Markdown.Controls.Menus;

namespace Mavalonia.Markdown.Controls;

///<summary>A section of the menu of a <see cref="MarkdownView"/> or a <see cref="MarkdownEditor"/>, such as <see cref="MenuOpeningEventArgs.Clipboard"/>: a place for the application's own items.<br/>
///Mavalonia lays the sections out, with a separator between each two.</summary>
public sealed class MenuSection
{
   readonly ItemsInSections _items;

   internal MenuSection(ItemsInSections items, int end)
   {
      _items = items;
      End = end;
   }

   ///<summary>Where in <see cref="MenuOpeningEventArgs.Items"/> an item added to it goes: just after its last item.</summary>
   internal int End { get; set; }

   ///<summary>Whether there is to be a separator before it once it has an item.</summary>
   internal bool LacksItsSeparator { get; set; }

   ///<summary>Shows <paramref name="item"/> at the end of this section, after the items added to it before, and before the separator after it.</summary>
   public void Add(Control item) => _items.AddTo(this, item);
}
