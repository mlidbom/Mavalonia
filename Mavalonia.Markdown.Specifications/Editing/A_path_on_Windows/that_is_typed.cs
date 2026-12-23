using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Specifications.Rendering;
using Xunit;
using static Mavalonia.Markdown.Specifications.Editing.Editing;
using static Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows.ShownAfter;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

public class that_is_typed
{
   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_written_as_it_is(string path) => Of("a ‸ b", Type(path)).Must().Be($"a {path}‸ b");

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_shown_as_it_is(string path) => Shown("a ‸ b", Type(path)).Must().Be($"a {path} b");

   [XF] public void with_a_drive_shows_each_character_as_it_is_typed()
   {
      const string path = @"C:\Dev\_worktrees\.a\**\*.cs";
      Enumerable.Range(1, path.Length).Select(it => path[..it]).Where(it => Shown("‸", Type(it)) != it).Must().BeEmpty();
   }

   [XF] public void right_after_an_equals_sign_is_shown_as_it_is() => Shown("‸", Type(@"a=C:\Dev\_a")).Must().Be(@"a=C:\Dev\_a");
   [XF] public void between_the_markup_of_bold_text_is_bold() => Shown("‸", Type(@"**C:\Dev\** a")).Must().Be(@"[Bold: C:\Dev\] a");
   [XF] public void between_the_markup_of_bold_text_in_a_cell_is_bold() => Shown("| ‸ | a |\n|---|---|", Type(@"**C:\Dev\_a** b")).Must().Be("[Bold: C:\\Dev\\_a] b\na");
   [XF] public void between_the_markup_of_italic_text_in_a_cell_is_italic() => Shown("| ‸ | a |\n|---|---|", Type(@"*C:\Dev\* b")).Must().Be("[Italic: C:\\Dev\\] b\na");
   [XF] public void between_backticks_in_a_cell_is_code() => Shown("| ‸ | a |\n|---|---|", Type(@"`C:\Dev\_a` b")).Must().Be("[Code: C:\\Dev\\_a] b\na");
   [XF] public void as_the_label_of_a_link_in_a_cell_is_a_link() => Shown("| ‸ | a |\n|---|---|", Type(@"[C:\Dev\](u) b")).Must().Be("[link to u: C:\\Dev\\] b\na");
   [XF] public void in_a_cell_is_written_as_it_is() => Of("| ‸ | a |\n|---|---|", Type(@"C:\Dev\_a\")).Must().Be("| C:\\Dev\\_a\\‸ | a |\n|---|---|");
   [XF] public void before_a_pipe_in_a_cell_leaves_the_pipe_in_the_cell() => Shown("| ‸ | a |\n|---|---|", Type(@"C:\Dev\|b")).Must().Be("C:\\Dev\\|b\na");
   [XF] public void before_a_line_break_shows_its_last_backslash() => Shown("‸", Type(@"C:\Dev\"), it => it.BreakLine(), Type("a")).Must().Be("C:\\Dev\\\na");
   [XF] public void with_a_third_backslash_as_only_one_of_the_first_two_was_shown_shows_two() => Shown("‸", Type(@"\\\server\_a")).Must().Be(@"\\server\_a");
}
