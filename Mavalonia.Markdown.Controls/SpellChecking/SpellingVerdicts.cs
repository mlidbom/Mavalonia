namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>What an <see cref="ISpellChecker"/> has said of the words that it was asked about, until that may be otherwise: see <see cref="ISpellChecker.Changed"/>.</summary>
sealed class SpellingVerdicts
{
   readonly ISpellChecker _spellChecker;
   readonly HashSet<string> _asked = [];
   readonly HashSet<string> _right = [];
   readonly HashSet<string> _misspelled = [];

   internal SpellingVerdicts(ISpellChecker spellChecker) => _spellChecker = spellChecker;

   internal bool IsMisspelled(string word) => _misspelled.Contains(word);
   internal bool IsRight(string word) => _right.Contains(word);

   ///<summary>Whether <paramref name="word"/> is misspelled. Asked now when that isn't known, also when it has been asked and not said yet.</summary>
   internal async Task<bool> FindOutWhetherIsMisspelled(string word)
   {
      if(!IsRight(word) && !IsMisspelled(word)) await Ask([word]);
      return IsMisspelled(word);
   }

   ///<summary>Asks about those of <paramref name="words"/> that it hasn't been asked about yet.</summary>
   ///<returns>Whether there were any.</returns>
   internal async Task<bool> AskAbout(IEnumerable<string> words)
   {
      var newWords = words.Where(_asked.Add).ToList();
      if(newWords.Count == 0) return false;

      await Ask(newWords);
      return true;
   }

   async Task Ask(IReadOnlyCollection<string> words)
   {
      _asked.UnionWith(words);
      _misspelled.UnionWith(await _spellChecker.FindMisspelled(words));
      _right.UnionWith(words.Except(_misspelled));
   }
}
