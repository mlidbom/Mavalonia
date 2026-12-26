using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class A_language_that_is_not_in_the_list
{
   const string QuestionAboutZig = "Use “zig” as the language, and add it to the list? Enter: yes   Esc: no";

   readonly EditorThatAsksForALanguage _editor = AfterAFence().Type("zig");

   [XFOnUIThread] public void shows_no_list_and_says_nothing_yet() => _editor.Seen.Must().Be(new LanguageBoxAsSeen("zig"));

   public class when_Enter_is_pressed : A_language_that_is_not_in_the_list
   {
      public when_Enter_is_pressed() => _editor.PressEnter();

      [XFOnUIThread] public void is_asked_about() => _editor.Seen.Must().Be(new LanguageBoxAsSeen("zig", Says: QuestionAboutZig));
      [XFOnUIThread] public void is_not_in_the_fence_or_the_list_yet() => (_editor.Markdown, _editor.Editor.AddedCodeLanguages.Count).Must().Be(("```\n‸\n```", 0));

      [XFOnUIThread] public void and_Enter_again_is_said_by_the_fence_and_added() =>
         _editor.PressEnter().Type("x").Must().Satisfy(it => !it.IsAsking && it.Markdown == "```zig\nx‸\n```" && it.Editor.AddedCodeLanguages.SequenceEqual(["zig"]));

      [XFOnUIThread] public void and_then_Escape_can_be_corrected() => _editor.PressEscape().Press(PhysicalKey.Backspace, times: 3).Type("cs").Seen.Must().Be(new LanguageBoxAsSeen("cs", Selected: "C# csharp"));
      [XFOnUIThread] public void and_then_Escape_twice_leaves_the_box_without_it() => _editor.PressEscape().PressEscape().Must().Satisfy(it => !it.IsAsking && it.Markdown == "```\n‸\n```" && it.Editor.AddedCodeLanguages.Count == 0);
      [XFOnUIThread] public void and_something_else_is_typed_is_no_longer_asked_about() => _editor.Type("x").Seen.Must().Be(new LanguageBoxAsSeen("zigx"));
      [XFOnUIThread] public void and_an_arrow_is_still_asked_about() => _editor.Press(PhysicalKey.ArrowDown).Seen.Must().Be(new LanguageBoxAsSeen("zig", Says: QuestionAboutZig));
   }

   ///<summary>The arrow leaves the list, and with nothing selected in that, Enter takes what is typed, as it does when nothing is typed.</summary>
   public class that_finds_another_language : A_language_that_is_not_in_the_list
   {
      [XFOnUIThread] public void is_asked_about_after_the_up_arrow() => AfterAFence().Type("d").Press(PhysicalKey.ArrowUp).PressEnter().Seen.Must().Be(new LanguageBoxAsSeen("d", Says: "Use “d” as the language, and add it to the list? Enter: yes   Esc: no"));
      [XFOnUIThread] public void is_not_asked_about_after_the_up_arrow_when_it_is_what_a_language_is_called() => AfterAFence().Type("cs").Press(PhysicalKey.ArrowUp).PressEnter().Markdown.Must().Be("```csharp\n‸\n```");
   }

   ///<summary>What a fence is read as, by Mavalonia or by others, wouldn't be what was typed.</summary>
   public class that_a_fence_cannot_say : A_language_that_is_not_in_the_list
   {
      static bool CanBeAdded(string language) => AfterAFence().Type(language).PressEnter().PressEnter().Markdown == $"```{language}\n‸\n```";
      static string? SaidOf(string language) => AfterAFence().Type(language).PressEnter().Seen!.Says;

      [XFOnUIThread] public void is_not_asked_about() => SaidOf("my lang").Must().Be("“my lang” can’t be a language. That has to be one word, without signs such as , { ` or \\ Esc: back");
      [XFOnUIThread] public void can_be_corrected() => AfterAFence().Type("c,").PressEnter().PressEscape().Press(PhysicalKey.Backspace).Seen.Must().Be(new LanguageBoxAsSeen("c", Selected: "C"));

      static readonly string[] WithACharacterThatEndsTheWordOrTheFenceOrThatIsReadAsSomethingElse = ["my lang", "a`b", "a,b", "a{b", @"a\*b", "a&amp;b"];
      static readonly string[] WithOtherCharacters = ["a_b", "a__b_c", "a-b", "a+b", "a#b", "a.b", "a/b", "a:b", "å", "日本", "a*b*", "<a>", "[a]", "a~~~", "2"];

      [XFOnUIThread] public void is_one_with_a_character_that_ends_the_word_or_the_fence_or_that_is_read_as_something_else() => WithACharacterThatEndsTheWordOrTheFenceOrThatIsReadAsSomethingElse.Where(CanBeAdded).Must().BeEmpty();
      [XFOnUIThread] public void is_none_with_other_characters() => WithOtherCharacters.Where(it => !CanBeAdded(it)).Must().BeEmpty();
   }
}
