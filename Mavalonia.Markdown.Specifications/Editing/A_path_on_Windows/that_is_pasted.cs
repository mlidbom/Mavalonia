using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Specifications.Rendering;
using Xunit;
using static Mavalonia.Markdown.Specifications.Editing.Editing;
using static Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows.ShownAfter;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

public class that_is_pasted
{
   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_written_as_it_is(string path) => Of("a ‸ b", it => it.Paste(path)).Must().Be($"a {path}‸ b");

   [XF] public void over_a_word_is_written_as_it_is() => Of("⟦a⟧ b", it => it.Paste(@"C:\Dev\_a\")).Must().Be(@"C:\Dev\_a\‸ b");
   [XF] public void over_a_word_that_is_bold_is_written_as_it_is() => Of("a **⟦b⟧ c**", it => it.Paste(@"C:\Dev\_a")).Must().Be(@"a C:\Dev\_a‸ **c**");
   [XF] public void right_after_a_word_so_that_it_is_none_there_is_shown_as_it_is() => Shown("a‸", it => it.Paste(@"C:\Dev\_a")).Must().Be(@"aC:\Dev\_a");
   [XF] public void right_after_an_equals_sign_is_written_as_it_is() => Of("a=‸", it => it.Paste(@"C:\Dev\_a")).Must().Be(@"a=C:\Dev\_a‸");
   [XF] public void in_a_cell_is_written_as_it_is() => Of("| ‸ |\n|---|", it => it.Paste(@"C:\Dev\_a\")).Must().Be("| C:\\Dev\\_a\\‸ |\n|---|");
}
