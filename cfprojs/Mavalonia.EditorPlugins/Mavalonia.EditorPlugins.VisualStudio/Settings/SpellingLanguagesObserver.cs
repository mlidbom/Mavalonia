using System.Runtime.InteropServices;
using Mavalonia.EditorPlugins.VisualStudio.Spelling;
using Microsoft.VisualStudio.Shell;

namespace Mavalonia.EditorPlugins.VisualStudio.Settings;

///<summary>Has the spelling be checked in the languages that the user's settings in Tools > Options > Mavalonia Markdown Editor say, also when the user changes them.</summary>
[Guid("0f6d8c0e-3f5e-4d0b-8c5b-3b1a5a8a6f10")]
sealed class SpellingLanguagesObserver(SettingsObserverArguments args, SpellChecker spellChecker) : SettingsObserver(args, callOnMainThread: true)
{
   protected override string[] ObservedMonikerPatterns => [..SpellingSettings.LanguagesByMoniker.Keys];

   ///<summary>Called for each setting that has changed, and for all to begin with.</summary>
   protected override void SettingChanged(string moniker) => spellChecker.Languages = [..SpellingSettings.LanguagesByMoniker.Where(it => SettingsReader.GetValueOrThrow<bool>(it.Key)).Select(it => it.Value)];
}
