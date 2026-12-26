using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class What_is_typed_in_the_box
{
   static string? SelectedBy(string typed) => AfterAFence().Type(typed).Seen!.Selected;
   static IReadOnlyList<string> ListedFor(string typed) => AfterAFence().Type(typed).Listed;

   [XFOnUIThread] public void selects_the_language_with_that_file_extension() => SelectedBy("cs").Must().Be("C# csharp");
   [XFOnUIThread] public void selects_the_language_with_that_name() => SelectedBy("c").Must().Be("C");
   [XFOnUIThread] public void selects_the_language_with_that_short_name() => SelectedBy("sh").Must().Be("Bash");
   [XFOnUIThread] public void selects_the_language_with_that_name_in_other_letters() => SelectedBy("C#").Must().Be("C# csharp");
   [XFOnUIThread] public void selects_the_language_whose_name_starts_with_it() => SelectedBy("merm").Must().Be("Mermaid");
   [XFOnUIThread] public void selects_the_language_whose_fence_starts_with_it() => SelectedBy("csha").Must().Be("C# csharp");
   [XFOnUIThread] public void selects_the_language_whose_name_contains_it() => SelectedBy("basic").Must().Be("Visual Basic vb");
   [XFOnUIThread] public void selects_nothing_when_no_language_has_it() => SelectedBy("zig").Must().BeNull();
   [XFOnUIThread] public void selects_the_same_with_spaces_around_it() => SelectedBy(" cs ").Must().Be("C# csharp");

   [XFOnUIThread] public void lists_the_language_called_that_then_those_that_start_with_it_and_then_those_that_contain_it() => ListedFor("java").Must().SequenceEqual(["Java", "JavaScript", "JavaScript React jsx"]);
   [XFOnUIThread] public void lists_no_language_for_a_file_extension_that_only_starts_with_it() => ListedFor("c").Take(4).Must().SequenceEqual(["C", "C# csharp", "CSS", "C++ cpp"]);
   [XFOnUIThread] public void lists_those_that_start_with_it_before_those_that_contain_it() => ListedFor("ma").Must().SequenceEqual(["Markdown", "Makefile", "Mermaid"]);

   [XFOnUIThread] public void lists_all_languages_when_it_is_deleted_again() => AfterAFence().Type("c").Press(PhysicalKey.Backspace).Must().Satisfy(it => it.Seen == new LanguageBoxAsSeen("") && it.Listed.Count == 64);

   [XFOnUIThread] public void does_not_go_to_the_document() => AfterAFence().Type("cs").Markdown.Must().Be("```\n‸\n```");
   [XFOnUIThread] public void is_not_undone_in_the_document() => AfterAFence().Type("cs").Undo().Markdown.Must().Be("```\n‸\n```");
}
