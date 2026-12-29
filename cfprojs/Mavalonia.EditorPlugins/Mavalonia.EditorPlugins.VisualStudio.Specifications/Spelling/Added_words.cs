extern alias Extension;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Spelling;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Spelling;

///<summary>Of a solution whose files others have written, in folders of any kind.</summary>
public class Added_words : IDisposable
{
   readonly SolutionFolder _folder = new();
   readonly List<string> _warnings = [];

   public void Dispose() => _folder.Dispose();

   AddedWords Read() => AddedWords.ForSolution(_folder.Solution, () => {}, _warnings.Add);

   [XF] public void are_read_when_the_file_includes_what_cannot_be_a_path()
   {
      const string included = "Environment/InjectedLayers/FileInjectedLayer/=631A75D1";
      _folder.WriteSettings("Sample.slnx.DotSettings", ($"{included}/AbsolutePath/@EntryValue", ""), ($"{included}/RelativePath/@EntryValue", "..\\c:d|e.DotSettings"), (SolutionFolder.GetWordKey("saigent"), "True"));
      using var words = Read();
      new { HasIt = words.Contains("saigent"), _warnings }.Must().Satisfy(it => it.HasIt && it._warnings.Count == 0);
   }

   public class in_a_folder_that_cannot_be_watched : Added_words
   {
      readonly AddedWords _words;

      public in_a_folder_that_cannot_be_watched()
      {
         _folder.WriteWords("Sample.slnx.DotSettings", "saigent");
         _folder.PreventWatching();
         _words = Read();
      }

      [XF] public void are_read() => _words.Contains("saigent").Must().BeTrue();

      [XF] public void are_known_once_they_are_added()
      {
         _words.Add("tommand");
         _words.Contains("tommand").Must().BeTrue();
      }

      [XF] public void are_logged_once_not_to_be_followed()
      {
         _words.Add("tommand");
         _warnings.Must().Satisfy(it => it.Count == 1 && it[0].Contains(_folder.Path, StringComparison.Ordinal));
      }
   }
}
