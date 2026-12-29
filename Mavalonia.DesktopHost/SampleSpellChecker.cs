using Mavalonia.Markdown.Controls.SpellChecking;

namespace Mavalonia.DesktopHost;

///<summary>Knows some common misspellings, and takes all other words for right. An application has a real one, such as with the dictionaries of Hunspell.</summary>
sealed class SampleSpellChecker : ISpellChecker
{
   readonly Dictionary<string, IReadOnlyList<string>> _suggestionsByMisspelling = new(StringComparer.OrdinalIgnoreCase)
   {
      ["teh"] = ["the", "ten", "tech", "tea"],
      ["recieve"] = ["receive", "relieve"],
      ["definately"] = ["definitely", "definitively"],
      ["seperate"] = ["separate", "desperate"],
      ["occured"] = ["occurred", "occur"],
      ["alot"] = ["a lot", "allot"],
      ["wich"] = ["which", "with", "wish"],
      ["mavalonia"] = []
   };

   public event EventHandler? Changed;

   public Task<IReadOnlyCollection<string>> FindMisspelled(IReadOnlyCollection<string> words) => Task.FromResult<IReadOnlyCollection<string>>([..words.Where(_suggestionsByMisspelling.ContainsKey)]);

   public Task<IReadOnlyList<string>> GetSuggestions(string misspelledWord) => Task.FromResult(_suggestionsByMisspelling[misspelledWord]);

   ///<summary>Until the application ends: a real one saves it.</summary>
   public Task AddToDictionary(string word)
   {
      _suggestionsByMisspelling.Remove(word);
      Changed?.Invoke(this, EventArgs.Empty);
      return Task.CompletedTask;
   }
}
