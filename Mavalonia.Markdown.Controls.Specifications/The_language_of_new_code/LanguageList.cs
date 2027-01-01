using Avalonia.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.VisualTreeBX;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>The list of languages in the box that asks for the language of new code, as a person sees it.</summary>
class LanguageList
{
   readonly ListBox _list;

   internal LanguageList(ListBox list) => _list = list;

   ///<summary>Not while the box says something in place of it.</summary>
   internal bool IsShown => _list.IsEffectivelyVisible;

   ///<summary>The language that is selected, as it's <see cref="Listed"/>. Null when none is, and while the list isn't shown.</summary>
   internal string? Selected => IsShown && _list.SelectedItem is not null ? TextOf(_list.ContainerFromIndex(_list.SelectedIndex)!) : null;

   ///<summary>Every language that the list has, from the first to the last, also those that a person has to scroll to.</summary>
   internal IReadOnlyList<string> Listed => [..Items.Select(TextOf)];

   ///<summary>As <see cref="Listed"/>, but only what people call them.</summary>
   internal IReadOnlyList<string> ListedNames => [..Items.Select(it => it.GetVisibleDescendants<TextBlock>().First().Text!)];

   ///<summary>The item of the language that is listed as <paramref name="listed"/>.</summary>
   internal Control ItemListedAs(string listed) => Items.First(it => TextOf(it) == listed);

   ///<summary>The ✕ of the language that is listed as <paramref name="listed"/>. Null when it has none.</summary>
   internal Button? RemovalOf(string listed) => ItemListedAs(listed).GetVisibleDescendants<Button>().SingleOrDefault();

   ///<summary>From the first to the last. Each is there only while it's looked at, as the list is scrolled to one after another. None while the list isn't shown.</summary>
   IEnumerable<Control> Items => Enumerable.Range(0, IsShown ? _list.ItemCount : 0).Select(ItemAt);

   Control ItemAt(int number)
   {
      _list.ScrollIntoView(number);
      _list.UpdateLayout();
      return _list.ContainerFromIndex(number)!;
   }

   ///<summary>An item as it's seen: the name, and then the word that the fence gets where that is another.</summary>
   static string TextOf(Control item) => string.Join(' ', item.GetVisibleDescendants<TextBlock>().Select(it => it.Text).Where(it => !string.IsNullOrEmpty(it)));
}
