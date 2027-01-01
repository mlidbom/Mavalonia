using Compze.Must;
using Compze.xUnitBDD;
using Xunit;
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

   [Theory]
   [InlineData(@"$env:TEMP‸\_a", ".", @"$env:TEMP.\_a")]
   [InlineData(@"%TEMP‸%\_a", "-", @"%TEMP-%\_a")]
   [InlineData(@"..‸\_a", ".", @"...\_a")]
   [InlineData(@"a ‸.\_a", "=", @"a =.\_a")]
   [InlineData(@"‸C:\Dev\__a__\b", "é.", @"é.C:\Dev\__a__\b")]
   [InlineData(@"**C:\Dev\**‸", "-", @"[Bold: C:\Dev\]-")]
   [InlineData(@"**C‸:\Dev\**", "(", @"[Bold: C(:\Dev\]")]
   public void by_typing_punctuation_that_makes_it_a_path_or_none_shows_the_rest_as_before(string markdown, string typed, string shown) => Shown(markdown, Type(typed)).Must().Be(shown);

   [XF] public void by_typing_a_dash_before_it_in_a_cell_where_that_starts_no_list_shows_the_rest_as_before() => Shown("| ‸.\\_a |\n|---|", Type("-")).Must().Be("-.\\_a");

   [Theory]
   [InlineData(@"‸C:\Dev\_a", "in ", @"in ‸C:\Dev\_a")]
   [InlineData(@"‸C:\_a", "in ", @"in ‸C:\_a")]
   [InlineData(@"b ‸.\_a", "(in ", @"b (in ‸.\_a")]
   [InlineData(@"‸.\_a", "- ", @"- ‸.\_a")]
   [InlineData(@"b ‸\\server\_a", "in ", @"b in ‸\\server\_a")]
   [InlineData(@"‸C:\Dev\__a__\b", "in ", @"in ‸C:\Dev\__a__\b")]
   [InlineData(@"‸C:\Dev\_a and __b__ *c*", "in ", @"in ‸C:\Dev\_a and __b__ *c*")]
   public void by_typing_a_word_before_it_leaves_it_written_as_it_is(string markdown, string typed, string written) => Of(markdown, Type(typed)).Must().Be(written);

   [Theory]
   [InlineData(@"⟦a *C:\Dev⟧\_a*", "x", @"[Italic: x\_a]")]
   [InlineData(@"⟦a *C:⟧\some\folder* b", "x", @"[Italic: x\some\folder] b")]
   [InlineData(@"⟦a **C:\Dev⟧\_a\_b**", "x", @"[Bold: x\_a\_b]")]
   [InlineData(@"⟦a *C:\Dev⟧\_a*", ".", @".[Italic: \_a]")]
   [InlineData(@"src\⟦main⟧.cs", ".", @"src\..cs")]
   [InlineData(@"src\⟦main⟧", "-", @"src\-")]
   public void by_typing_over_its_start_and_the_text_before_it_shows_the_rest_with_all_backslashes(string markdown, string typed, string shown) => Shown(markdown, Type(typed)).Must().Be(shown);

   [Theory]
   [InlineData(@"a⟦ *C:\Dev⟧\_a*", @"a\[Italic: _a]")]
   [InlineData(@"src\⟦main⟧.cs", @"src\.cs")]
   [InlineData(@"*src\⟦main* a⟧.cs", @"[Italic: src\].cs")]
   public void by_deleting_a_part_of_it_shows_the_rest_with_all_backslashes(string markdown, string shown) => Shown(markdown, it => it.DeleteCharacterBefore()).Must().Be(shown);

   [XF] public void by_pasting_a_word_between_its_backslashes_shows_all_of_them() => Shown(@"\\‸\a", it => it.Paste("x")).Must().Be(@"\x\a");

   [XF] public void by_deleting_its_drive_and_typing_another_leaves_it_written_as_it_is() => Of(@"C‸:\Dev\_a", it => it.DeleteCharacterBefore(), Type("D")).Must().Be(@"D‸:\Dev\_a");
   [XF] public void by_typing_a_letter_before_it_and_deleting_that_leaves_it_written_as_it_is() => Of(@"‸C:\_a", Type("x"), it => it.DeleteCharacterBefore()).Must().Be(@"‸C:\_a");

   [XF] public void by_starting_a_new_block_inside_it_shows_its_two_parts() => Shown(@"C:\Dev‸\_a", it => it.StartNewBlock()).Must().Be("C:\\Dev\n\\_a");
   [XF] public void by_starting_a_new_block_inside_the_server_that_it_starts_with_shows_its_two_parts() => Shown(@"\\ser‸ver\_a", it => it.StartNewBlock()).Must().Be("\\\\ser\nver\\_a");
   [XF] public void by_breaking_the_line_inside_it_shows_its_two_parts() => Shown(@"C:\Dev‸\_a", it => it.BreakLine()).Must().Be("C:\\Dev\n\\_a");
}
