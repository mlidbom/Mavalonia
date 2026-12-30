extern alias Extension;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Spelling;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Spelling;

///<summary>With the dictionaries that the extension brings, and the words that are added for a solution.</summary>
public class A_spell_checker : IDisposable
{
   readonly SolutionFolder _folder = new();
   readonly SpellChecker _spellChecker;
   int _changes;

   public A_spell_checker()
   {
      _folder.WriteWords("Sample.slnx.DotSettings", "Tevent", "quxify");
      _folder.WriteWords("Sample.slnx.DotSettings.user", "personalword");
      _spellChecker = new SpellChecker(onChanged => AddedWords.ForSolution(_folder.Solution, onChanged, warning => throw new InvalidOperationException(warning))) { Languages = [SpellingLanguage.AmericanEnglish] };
      _spellChecker.Changed += () => Interlocked.Increment(ref _changes);
   }

   public void Dispose()
   {
      _spellChecker.Dispose();
      _folder.Dispose();
   }

   IReadOnlyList<string> Misspelled(params string[] words) => [..words.Where(_spellChecker.IsMisspelled)];

   [XF] public void knows_the_words_of_its_languages() => Misspelled("one", "Two", "don't", "isn’t", "recieve", "colour").Must().SequenceEqual(["recieve", "colour"]);
   [XF] public void suggests_the_likeliest_first() => _spellChecker.GetSuggestions("recieve")[0].Must().Be("receive");
   [XF] public void takes_the_words_that_the_user_has_added_for_right_with_capitals_or_not() => Misspelled("Tevent", "tevent", "Quxify", "personalword").Must().BeEmpty();
   [XF] public void takes_their_possessives_for_right() => Misspelled("Tevent's", "Tevent’s").Must().BeEmpty();

   public class with_several_languages : A_spell_checker
   {
      public with_several_languages() => _spellChecker.Languages = [SpellingLanguage.AmericanEnglish, SpellingLanguage.BritishEnglish, SpellingLanguage.Swedish];

      [XF] public void takes_a_word_of_any_of_them_for_right() => Misspelled("color", "colour", "användargränssnitt", "recieve").Must().SequenceEqual(["recieve"]);
      [XF] public void suggests_words_of_each_but_none_twice() => _spellChecker.GetSuggestions("intresant").Must().Satisfy(it => it.Contains("intressant") && it.Distinct().Count() == it.Count && it.Count <= 10);
      [XF] public void has_told_of_the_change() => _changes.Must().Be(1);
   }

   public class without_a_language : A_spell_checker
   {
      [XF] public void takes_every_word_for_right()
      {
         _spellChecker.Languages = [];
         Misspelled("recieve").Must().BeEmpty();
      }
   }

   public class that_a_word_is_added_to : A_spell_checker
   {
      public that_a_word_is_added_to() => _spellChecker.AddToDictionary("Saigent");

      [XF] public void takes_it_for_right() => Misspelled("saigent", "Saigent", "saigent's").Must().BeEmpty();
      [XF] public void tells_of_it() => _changes.Must().BeGreaterThan(0);
      [XF] public void has_it_in_the_file_that_the_team_shares_in_lower_case() => File.ReadAllText(_folder.GetPath("Sample.slnx.DotSettings")).Must().Contain("/Words/=saigent/");
   }

   public class when_somebody_else_adds_a_word_to_the_file : A_spell_checker
   {
      [XF] public async Task takes_it_for_right_and_tells_of_it()
      {
         _folder.WriteWords("Sample.slnx.DotSettings", "Tevent", "saigent");
         for(var attempt = 0; attempt < 100 && _changes == 0; attempt++) await Task.Delay(50);
         new { _changes, Misspelled = Misspelled("saigent", "Quxify") }.Must().Satisfy(it => it is { _changes: > 0, Misspelled: ["Quxify"] });
      }
   }

   public class that_is_disposed_just_after_a_file_has_changed : A_spell_checker
   {
      [XF] public async Task tells_of_nothing()
      {
         _folder.WriteWords("Sample.slnx.DotSettings", "saigent");
         _spellChecker.Dispose();
         await Task.Delay(500);
         _changes.Must().Be(0);
      }
   }

   public class when_another_solution_is_opened : A_spell_checker
   {
      [XF] public void has_the_words_of_that_one()
      {
         _folder.WriteWords("Sample.slnx.DotSettings", "another");
         _spellChecker.ReloadAddedWords();
         Misspelled("another", "quxify").Must().SequenceEqual(["quxify"]);
      }
   }
}
