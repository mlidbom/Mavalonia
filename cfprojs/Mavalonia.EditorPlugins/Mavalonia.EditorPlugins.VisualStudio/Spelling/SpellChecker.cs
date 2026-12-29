using System.Text.RegularExpressions;

namespace Mavalonia.EditorPlugins.VisualStudio.Spelling;

///<summary>Knows which words are misspelled: those that none of the languages has that the user has chosen, and that the user hasn't added. For use on any thread.</summary>
///<remarks>Visual Studio has a spell checker, and so has ReSharper, but neither lets others ask it.</remarks>
sealed class SpellChecker : IDisposable
{
   ///<summary>As many as the editor offers.</summary>
   const int MaxSuggestions = 10;

   static readonly Regex Possessive = new("'s$", RegexOptions.IgnoreCase);

   readonly Func<Action, AddedWords> _readAddedWords;
   AddedWords _addedWords;
   volatile IReadOnlyList<SpellingLanguage> _languages = [];

   ///<param name="readAddedWords">Reads the words that the user has added, and tells when they change.</param>
   internal SpellChecker(Func<Action, AddedWords> readAddedWords)
   {
      _readAddedWords = readAddedWords;
      _addedWords = readAddedWords(TellOfAChange);
   }

   public void Dispose() => _addedWords.Dispose();

   ///<summary>Tells that words that were misspelled may be right now, or the other way around, on any thread.</summary>
   internal event Action? Changed;

   ///<summary>Those to check in. A word is right when it is in any of them. With none, all words are.</summary>
   internal IReadOnlyList<SpellingLanguage> Languages
   {
      get => _languages;
      set
      {
         _languages = value;
         TellOfAChange();
      }
   }

   ///<summary>To be done when another solution is open than before, or none.</summary>
   internal void ReadTheAddedWordsAnew()
   {
      _addedWords.Dispose();
      _addedWords = _readAddedWords(TellOfAChange);
      TellOfAChange();
   }

   internal bool IsMisspelled(string word)
   {
      var languages = _languages;
      var written = WithAPlainApostrophe(word);
      return languages.Count > 0 && !languages.Any(it => it.Has(written)) && !_addedWords.Contains(written) && !_addedWords.Contains(Possessive.Replace(written, ""));
   }

   ///<summary>What the languages suggest in place of <paramref name="misspelledWord"/>: the first of each, then the second of each, and so on.</summary>
   internal IReadOnlyList<string> GetSuggestions(string misspelledWord) =>
   [
      .._languages.SelectMany(language => language.GetSuggestions(WithAPlainApostrophe(misspelledWord)).Select((word, index) => (word, index)))
                  .OrderBy(it => it.index)
                  .Select(it => it.word)
                  .Distinct()
                  .Take(MaxSuggestions)
   ];

   internal void AddToDictionary(string word) => _addedWords.Add(WithAPlainApostrophe(word));

   ///<summary>The dictionaries have no other.</summary>
   static string WithAPlainApostrophe(string word) => word.Replace('’', '\'');

   void TellOfAChange() => Changed?.Invoke();
}
