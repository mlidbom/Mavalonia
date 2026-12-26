using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>The languages that what is typed in a <see cref="LanguageBox"/> finds, in the list of the box, where one of them may be selected.</summary>
///<remarks>The keyboard focus is never in the list, but where a person types: it's the box that gets the keys, also those that select another.</remarks>
sealed class FoundLanguages
{
   readonly ListBox _list;

   internal FoundLanguages(ListBox list)
   {
      _list = list;
      _list.Tapped += TellWhatIsClicked;
   }

   ///<summary>Tells the language that a person has clicked.</summary>
   internal event Action<CodeLanguage>? Clicked;

   ///<summary>Null when none is selected, and while the list isn't shown.</summary>
   internal CodeLanguage? Selected => _list.IsVisible ? (CodeLanguage?)_list.SelectedItem : null;

   ///<summary>Shows <paramref name="languages"/>, and no list when there are none.</summary>
   internal void Show(IReadOnlyList<CodeLanguage> languages, bool selectTheFirst)
   {
      _list.IsVisible = languages.Count > 0;
      _list.ItemsSource = languages;
      Select(selectTheFirst ? 0 : -1);
   }

   internal void Hide() => _list.IsVisible = false;

   internal void SelectNext() => Select(_list.SelectedIndex + 1);

   ///<summary>Before the first, that's none.</summary>
   internal void SelectPrevious() => Select(_list.SelectedIndex - 1);

   void Select(int number)
   {
      if(!_list.IsVisible) return;

      _list.SelectedIndex = Math.Clamp(number, -1, _list.ItemCount - 1);
      _list.ScrollIntoView(Math.Max(_list.SelectedIndex, 0));
   }

   ///<summary>Has the list scrolled to where it was once <paramref name="showOthers"/> has shown others in it.</summary>
   internal void StayScrolledWhile(Action showOthers)
   {
      var scrolledTo = _list.Scroll!.Offset;
      showOthers();
      _list.UpdateLayout();
      _list.Scroll.Offset = scrolledTo;
   }

   void TellWhatIsClicked(object? sender, TappedEventArgs e)
   {
      if(LanguageAt(e.Source as Visual) is {} language) Clicked?.Invoke(language);
   }

   ///<summary>The language whose item <paramref name="clicked"/> is in. Null for the button in the item, which does something else.</summary>
   static CodeLanguage? LanguageAt(Visual? clicked) =>
      clicked.FindAncestorOfType<Button>(includeSelf: true) is null ? clicked.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext as CodeLanguage : null;
}
