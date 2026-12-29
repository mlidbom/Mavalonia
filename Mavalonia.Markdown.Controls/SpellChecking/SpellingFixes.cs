using Avalonia.Controls;
using Mavalonia.Markdown.Controls.Menus;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>What a menu offers to do about a misspelled word that the caret is in: to put one of the suggestions in place of it, which are numbered, or to add it to the dictionary.</summary>
sealed class SpellingFixes
{
   const int MaxSuggestions = 10;

   readonly SpellingCheck _check;
   readonly string _word;

   internal SpellingFixes(SpellingCheck check, string word)
   {
      _check = check;
      _word = word;
   }

   ///<summary>The items for <paramref name="menu"/>, which is about to open. Where the suggestions take their time, they come in place of an item that says so.</summary>
   internal IEnumerable<Control> ItemsFor(MenuFlyout menu)
   {
      var suggestions = _check.GetSuggestions(_word);
      if(suggestions.IsCompletedSuccessfully) return ItemsOffering(suggestions.Result);

      var waiting = Notice("Looking for suggestions…");
      ReplaceOnceKnown(waiting, suggestions, menu).SurfaceExceptions();
      return ItemsWith([waiting]);
   }

   internal IEnumerable<Control> ItemsOffering(IReadOnlyList<string> suggestions) => ItemsWith(ItemsOf(suggestions));

   IEnumerable<Control> ItemsWith(IEnumerable<Control> suggestions) => [..suggestions, new Separator(), new MenuCommand("Add to dictionary", () => _check.AddToDictionary(_word)) { Mnemonic = 'A' }];

   IEnumerable<Control> ItemsOf(IReadOnlyList<string> suggestions) =>
      suggestions.Count == 0
         ? [Notice("No suggestions")]
         : suggestions.Take(MaxSuggestions).Select((suggestion, index) => new MenuCommand(suggestion, () => _check.Correct(_word, suggestion)) { Mnemonic = DigitOf(index + 1) });

   ///<summary>The tenth has 0, which is after 9 on a keyboard.</summary>
   static char DigitOf(int number) => (char)('0' + number % 10);

   static MenuItem Notice(string text) => new() { Header = text, IsEnabled = false };

   ///<summary>Does nothing when the menu has been opened anew meanwhile, with other items.</summary>
   async Task ReplaceOnceKnown(MenuItem waiting, Task<IReadOnlyList<string>> suggestions, MenuFlyout menu)
   {
      var items = ItemsOf(await suggestions);
      var index = menu.Items.IndexOf(waiting);
      if(index < 0) return;

      menu.Items.RemoveAt(index);
      foreach(var item in items) menu.Items.Insert(index++, item);
   }
}
