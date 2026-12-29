using Mavalonia.EditorPlugins.VisualStudio.Spelling;

namespace Mavalonia.EditorPlugins.VisualStudio.Settings;

///<summary>The settings that say which languages the spelling is checked in, as <c>registration.json</c> declares them.</summary>
static class SpellingSettings
{
   ///<summary>The language that each is about, by the moniker of the setting.</summary>
   internal static readonly IReadOnlyDictionary<string, SpellingLanguage> LanguagesByMoniker = new Dictionary<string, SpellingLanguage>
   {
      ["mavaloniaMarkdownEditor.checkAmericanEnglish"] = SpellingLanguage.AmericanEnglish,
      ["mavaloniaMarkdownEditor.checkBritishEnglish"] = SpellingLanguage.BritishEnglish,
      ["mavaloniaMarkdownEditor.checkSwedish"] = SpellingLanguage.Swedish
   };
}
