extern alias Extension;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio.ReSharperSettings;
using static Compze.Must.MustActions;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.ReSharperSettings;

public class A_settings_file : IDisposable
{
   readonly SolutionFolder _folder = new();

   public void Dispose() => _folder.Dispose();

   static IReadOnlyList<string> WordsIn(string path) => [..new SettingsFile(path).ReadWords()];

   public class has_the_words : A_settings_file
   {
      [XF] public void that_the_user_has_added() => WordsIn(_folder.WriteWords("a.DotSettings", "Tevent", "tommand")).Must().SequenceEqual(["Tevent", "tommand"]);
      [XF] public void with_the_chars_that_ReSharper_writes_as_numbers() => WordsIn(_folder.WriteWords("a.DotSettings", "Taggregate_0027s", "sm_00F6rg_00E5s")).Must().SequenceEqual(["Taggregate's", "smörgås"]);
      [XF] public void but_none_that_was_removed() => WordsIn(_folder.WriteSettings("a.DotSettings", (SolutionFolder.GetWordKey("one"), "False"), (SolutionFolder.GetWordKey("two"), "True"))).Must().SequenceEqual(["two"]);
      [XF] public void but_no_other_settings() => WordsIn(_folder.WriteSettings("a.DotSettings", ("CodeStyle/Naming/=one/@EntryIndexedValue", "True"))).Must().BeEmpty();
      [XF] public void of_none_when_there_is_no_such_file() => WordsIn(_folder.GetPath("none.DotSettings")).Must().BeEmpty();

      [XF] public void of_the_files_that_it_includes_by_their_relative_paths()
      {
         _folder.WriteWords("shared.DotSettings", "shared");
         WordsIn(WriteIncluding(relativePath: @"..\shared.DotSettings", absolutePath: @"C:\another\checkout\shared.DotSettings")).Must().SequenceEqual(["own", "shared"]);
      }

      [XF] public void of_the_files_that_it_includes_by_their_absolute_paths_when_the_relative_ones_lead_nowhere() =>
         WordsIn(WriteIncluding(relativePath: @"..\nowhere.DotSettings", absolutePath: _folder.WriteWords("shared.DotSettings", "shared"))).Must().SequenceEqual(["own", "shared"]);

      [XF] public void once_when_it_includes_itself() => WordsIn(WriteIncluding(relativePath: @"..\a.DotSettings", absolutePath: "")).Must().SequenceEqual(["own"]);

      string WriteIncluding(string relativePath, string absolutePath)
      {
         const string included = "Environment/InjectedLayers/FileInjectedLayer/=631A75D1";
         return _folder.WriteSettings("a.DotSettings", ($"{included}/AbsolutePath/@EntryValue", absolutePath), ($"{included}/RelativePath/@EntryValue", relativePath), (SolutionFolder.GetWordKey("own"), "True"));
      }
   }

   public class that_a_word_is_added_to : A_settings_file
   {
      [XF] public void has_it_after_the_others()
      {
         var path = _folder.WriteWords("a.DotSettings", "one");
         new SettingsFile(path).AddWord("smörgås's");
         WordsIn(path).Must().SequenceEqual(["one", "smörgås's"]);
      }

      [XF] public void is_otherwise_the_same_byte_for_byte()
      {
         var path = _folder.WriteWords("a.DotSettings", "one");
         var before = File.ReadAllBytes(path);
         new SettingsFile(path).AddWord("two");
         const string added = "\r\n\t<s:Boolean x:Key=\"/Default/UserDictionary/Words/=two/@EntryIndexedValue\">True</s:Boolean>";
         var end = before.Length - "</wpf:ResourceDictionary>".Length;
         byte[] expected = [..before[..end], ..System.Text.Encoding.UTF8.GetBytes(added), ..before[end..]];
         Convert.ToHexString(File.ReadAllBytes(path)).Must().Be(Convert.ToHexString(expected));
      }

      [XF] public void is_made_when_there_is_none()
      {
         var path = _folder.GetPath("new.DotSettings");
         new SettingsFile(path).AddWord("one");
         WordsIn(path).Must().SequenceEqual(["one"]);
      }

      [XF] public void stays_as_it_is_when_it_has_something_else_than_settings()
      {
         var path = _folder.GetPath("a.DotSettings");
         File.WriteAllText(path, "<another/>");
         Invoking(() => new SettingsFile(path).AddWord("one")).Must().Throw<InvalidDataException>();
         File.ReadAllText(path).Must().Be("<another/>");
      }
   }
}
