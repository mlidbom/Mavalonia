using System.Collections.ObjectModel;
using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>The items of a menu, in sections separated by separators, which items can be added to at their ends.<br/>
///Where each section ends is kept right as items are inserted and removed anywhere in the list: it's just after the section's last item.</summary>
sealed class ItemsInSections : Collection<Control>
{
   readonly List<MenuSection> _sections = [];

   ///<summary>Adds a section of <paramref name="items"/> after the others, with a separator before it unless it's the first.</summary>
   internal MenuSection AddSection(IEnumerable<Control> items)
   {
      if(_sections.Count > 0) Add(new Separator());
      foreach(var item in items) Add(item);
      var section = new MenuSection(this, end: Count);
      _sections.Add(section);
      return section;
   }

   ///<summary>Inserts <paramref name="item"/> just after the last item of <paramref name="section"/>, so that it's the last.</summary>
   internal void AddTo(MenuSection section, Control item)
   {
      base.InsertItem(section.End, item);
      foreach(var it in TheSectionAndThoseAfterIt(section)) it.End++;
   }

   protected override void InsertItem(int index, Control item)
   {
      base.InsertItem(index, item);
      foreach(var section in SectionsEndingAfter(index)) section.End++;
   }

   protected override void RemoveItem(int index)
   {
      base.RemoveItem(index);
      foreach(var section in SectionsEndingAfter(index)) section.End--;
   }

   protected override void ClearItems()
   {
      base.ClearItems();
      foreach(var section in _sections) section.End = 0;
   }

   IEnumerable<MenuSection> SectionsEndingAfter(int index) => _sections.Where(it => index < it.End);

   ///<summary>Those whose ends are at or after the end of <paramref name="section"/>, in that order. Not only those that end after it:<br/>
   ///one after it that ends where it does, such as an empty one whose separator the application removed, is still after it.</summary>
   IEnumerable<MenuSection> TheSectionAndThoseAfterIt(MenuSection section) => _sections.SkipWhile(it => it != section);
}
