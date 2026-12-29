using Mavalonia.Markdown.Controls.SpellChecking;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

///<summary>Knows a few words that are misspelled. All others are right.</summary>
sealed class SpellCheckerTestDouble : ISpellChecker
{
   readonly Dictionary<string, IReadOnlyList<string>> _suggestionsByMisspelledWord = new()
   {
      ["teh"] = ["the", "ten"],
      ["recieve"] = ["receive", "relieve"],
      ["alot"] = ["a lot", "allot"],
      ["kat"] = ["cat"],
      ["ello"] = ["hello"],
      ["bookk"] = ["book"],
      ["aigent"] = [],
      ["wrod"] = ["word", "rod", "wood", "wry", "trod", "prod", "brood", "wrote", "wrap", "ward", "wrong", "weird"]
   };

   ///<summary>Null while the answers come at once.</summary>
   TaskCompletionSource? _heldAnswers;

   ///<summary>The words that it was asked about, in the order that it was, a word again each time.</summary>
   internal List<string> Asked { get; } = [];

   public event EventHandler? Changed;

   internal bool HasSubscribers => Changed is not null;

   public async Task<IReadOnlyCollection<string>> FindMisspelled(IReadOnlyCollection<string> words)
   {
      Asked.AddRange(words);
      if(_heldAnswers is not null) await _heldAnswers.Task;
      return [..words.Where(_suggestionsByMisspelledWord.ContainsKey)];
   }

   public async Task<IReadOnlyList<string>> GetSuggestions(string misspelledWord)
   {
      if(_heldAnswers is not null) await _heldAnswers.Task;
      return _suggestionsByMisspelledWord[misspelledWord];
   }

   public Task AddToDictionary(string word)
   {
      _suggestionsByMisspelledWord.Remove(word);
      Changed?.Invoke(this, EventArgs.Empty);
      return Task.CompletedTask;
   }

   ///<summary>From now on, no answer comes before <see cref="ReleaseAnswers"/>, as from a spell checker in another process.</summary>
   internal void HoldAnswers() => _heldAnswers = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

   internal void ReleaseAnswers()
   {
      var held = _heldAnswers!;
      _heldAnswers = null;
      held.SetResult();
   }
}
