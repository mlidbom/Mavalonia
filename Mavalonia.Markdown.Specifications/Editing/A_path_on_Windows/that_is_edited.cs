using Compze.Must;
using Compze.xUnitBDD;
using static Mavalonia.Markdown.Specifications.Editing.Editing;
using static Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows.ShownAfter;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

public class that_is_edited
{
   [XF] public void by_typing_inside_it_changes_nothing_else() => Of(@"C:\Dev\‸_a\#b", Type("x_")).Must().Be(@"C:\Dev\x_‸_a\#b");
   [XF] public void by_deleting_inside_it_changes_nothing_else() => Of(@"C:\Dev\x‸_a\#b", it => it.DeleteCharacterBefore()).Must().Be(@"C:\Dev\‸_a\#b");
   [XF] public void by_deleting_the_backslash_before_punctuation_deletes_the_backslash() => Of(@"C:\Dev\‸_a", it => it.DeleteCharacterBefore()).Must().Be(@"C:\Dev‸_a");
   [XF] public void by_deleting_the_punctuation_after_a_backslash_deletes_the_punctuation() => Of(@"C:\Dev\_‸a", it => it.DeleteCharacterBefore()).Must().Be(@"C:\Dev\‸a");

   [XF] public void by_deleting_what_it_starts_with_shows_the_rest_as_before() => Shown(@"C‸:\Dev\_a", it => it.DeleteCharacterBefore()).Must().Be(@":\Dev\_a");
   [XF] public void by_typing_before_what_it_starts_with_shows_the_rest_as_before() => Shown(@"‸C:\Dev\_a", Type("x")).Must().Be(@"xC:\Dev\_a");
   [XF] public void by_typing_a_space_inside_it_shows_the_rest_as_before() => Shown(@"C:\Dev‸x\_a", Type(" ")).Must().Be(@"C:\Dev x\_a");
   [XF] public void by_typing_what_a_path_starts_with_before_an_escape_shows_the_rest_as_before() => Shown(@"‸:\Dev\_a", Type("C")).Must().Be(@"C:\Dev_a");

   [XF] public void by_starting_a_new_block_inside_it_shows_its_two_parts() => Shown(@"C:\Dev‸\_a", it => it.StartNewBlock()).Must().Be("C:\\Dev\n\\_a");
   [XF] public void by_starting_a_new_block_inside_the_server_that_it_starts_with_shows_its_two_parts() => Shown(@"\\ser‸ver\_a", it => it.StartNewBlock()).Must().Be("\\\\ser\nver\\_a");
   [XF] public void by_breaking_the_line_inside_it_shows_its_two_parts() => Shown(@"C:\Dev‸\_a", it => it.BreakLine()).Must().Be("C:\\Dev\n\\_a");
}
