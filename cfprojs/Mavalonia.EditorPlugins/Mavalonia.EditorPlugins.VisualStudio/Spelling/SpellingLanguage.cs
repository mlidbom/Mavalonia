using System.IO;
using WeCantSpell.Hunspell;

namespace Mavalonia.EditorPlugins.VisualStudio.Spelling;

///<summary>A language that the spelling can be checked in, with the dictionary of Hunspell that the extension brings for it.</summary>
sealed class SpellingLanguage
{
   internal static readonly SpellingLanguage AmericanEnglish = new("en_US");
   internal static readonly SpellingLanguage BritishEnglish = new("en_GB");
   internal static readonly SpellingLanguage Swedish = new("sv_SE");

   static string Folder => Path.Combine(Path.GetDirectoryName(typeof(SpellingLanguage).Assembly.Location)!, "Spelling", "Dictionaries");

   ///<summary>Loaded once it's asked for the first time, which takes up to 0.2 s: Swedish takes 35 MB, and few use it.</summary>
   readonly Lazy<WordList> _dictionary;

   ///<param name="name">The name of the files of the dictionary.</param>
   SpellingLanguage(string name) => _dictionary = new Lazy<WordList>(() => WordList.CreateFromFiles(Path.Combine(Folder, $"{name}.dic")));

   internal bool Has(string word) => _dictionary.Value.Check(word);

   ///<summary>The words of it that are like <paramref name="misspelledWord"/>, the most likely first.</summary>
   internal IReadOnlyList<string> GetSuggestions(string misspelledWord) => [.._dictionary.Value.Suggest(misspelledWord)];
}
