using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using TextMateSharp.Grammars;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>TextMateSharp has the colours of code, and an upgrade of it may bring other languages. These specifications say so then.</summary>
public class The_languages_in_the_list
{
   static readonly IReadOnlyList<Language> LanguagesWithColours = [..new RegistryOptions(ThemeName.LightPlus).GetAvailableLanguages().DistinctBy(it => it.Id)];

   ///<summary>The language that code is coloured in when its fence says <paramref name="word"/>. Null when it gets no colours.</summary>
   static string? ColouredAs(string word) => LanguagesWithColours.FirstOrDefault(it => NamesOf(it).Contains(word, StringComparer.OrdinalIgnoreCase))?.Id;

   ///<summary>What it's called, and the extensions of its files, but for patterns of whole file names.</summary>
   static IEnumerable<string> NamesOf(Language language) => [language.Id, ..language.Aliases ?? [], ..(language.Extensions ?? []).Select(it => it.TrimStart('.')).Where(it => !it.Contains('*', StringComparison.Ordinal))];

   ///<summary>The word that the fence gets for a language that is listed as <paramref name="listed"/>, in letters of any case: the name, or what is after that.</summary>
   static string WordOf(string listed) => listed.Split(' ')[^1];

   [XFOnUIThread] public void are_those_that_code_can_be_coloured_in_and_Mermaid()
   {
      var listed = AfterAFence().Listed;
      listed.Select(it => ColouredAs(WordOf(it)) ?? it).Order().Must().SequenceEqual([..LanguagesWithColours.Select(it => it.Id).Append("Mermaid").Order()]);
   }

   [XFOnUIThread] public void are_the_most_used_first_and_then_the_others_by_name()
   {
      string[] mostUsed = ["Mermaid", "C#", "PowerShell", "Bash", "JSON", "XML", "YAML", "Markdown", "Python", "JavaScript", "TypeScript", "HTML", "CSS", "SQL"];
      var listed = AfterAFence().ListedNames;
      listed.Take(mostUsed.Length).Must().SequenceEqual(mostUsed);
      listed.Skip(mostUsed.Length).Must().SequenceEqual([..listed.Skip(mostUsed.Length).Order(StringComparer.OrdinalIgnoreCase)]);
   }

   ///<summary>What colours a language also finds it.</summary>
   [XFOnUIThread] public void are_found_by_every_name_and_file_extension_that_code_is_coloured_by()
   {
      var editor = AfterAFence();
      var words = LanguagesWithColours.SelectMany(NamesOf).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
      words.Where(it => SelectedBy(it) is not {} selected || ColouredAs(WordOf(selected)) != ColouredAs(it)).Must().BeEmpty();

      string? SelectedBy(string typed)
      {
         editor.TextBox.Text = typed;
         editor.Editor.UpdateLayout();
         return editor.Seen!.Selected;
      }
   }
}
