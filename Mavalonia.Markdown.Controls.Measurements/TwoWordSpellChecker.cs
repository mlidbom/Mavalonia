using Mavalonia.Markdown.Controls.SpellChecking;

namespace Mavalonia.Markdown.Controls.Measurements;

///<summary>Says that two words of <see cref="ADocumentWithManyLinks"/> are misspelled, which are then marked all through the document.</summary>
sealed class TwoWordSpellChecker : ISpellChecker
{
   event EventHandler? ISpellChecker.Changed { add {} remove {} }

   public Task<IReadOnlyCollection<string>> FindMisspelled(IReadOnlyCollection<string> words) => Task.FromResult<IReadOnlyCollection<string>>([..words.Where(it => it is "markdown" or "quote")]);
   public Task<IReadOnlyList<string>> GetSuggestions(string misspelledWord) => throw new NotSupportedException();
   public Task AddToDictionary(string word) => throw new NotSupportedException();
}
