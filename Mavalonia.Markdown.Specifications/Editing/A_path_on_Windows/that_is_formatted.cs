using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering.Texts;
using static Mavalonia.Markdown.Specifications.Editing.Editing;
using static Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows.ShownAfter;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

public class that_is_formatted
{
   static string Toggle(TextFormats format, string markdown) => Of(markdown, it => it.Toggle(format));

   [XF] public void as_bold_is_written_between_the_markup_of_bold_text() => Toggle(TextFormats.Bold, @"a ⟦C:\Dev\_a⟧ b").Must().Be(@"a ⟦**C:\Dev\_a⟧** b");
   [XF] public void as_bold_when_it_ends_in_a_backslash_is_written_between_the_markup_of_bold_text() => Toggle(TextFormats.Bold, @"a ⟦C:\Dev\⟧ b").Must().Be(@"a ⟦**C:\Dev\⟧** b");
   [XF] public void as_italic_is_written_between_the_markup_of_italic_text() => Toggle(TextFormats.Italic, @"⟦C:\Dev\_a\⟧").Must().Be(@"⟦*C:\Dev\_a\⟧*");
   [XF] public void as_not_bold_is_written_as_it_is() => Toggle(TextFormats.Bold, @"a **⟦C:\Dev\_a\⟧** b").Must().Be(@"a ⟦C:\Dev\_a\⟧ b");
   [XF] public void as_code_is_written_as_it_is() => Toggle(TextFormats.Code, @"a ⟦C:\Dev\_a⟧ b").Must().Be(@"a ⟦`C:\Dev\_a⟧` b");
   [XF] public void as_code_and_back_is_written_as_it_is() => Of(@"a ⟦C:\Dev\_a⟧ b", it => it.Toggle(TextFormats.Code), it => it.Toggle(TextFormats.Code)).Must().Be(@"a ⟦C:\Dev\_a⟧ b");
   [XF] public void as_bold_in_a_part_of_it_shows_that_part_bold() => Shown(@"C:\Dev\⟦_a⟧\_b", it => it.Toggle(TextFormats.Bold)).Must().Be(@"C:\Dev\[Bold: _a]\_b");
   [XF] public void as_bold_in_a_part_of_it_right_after_the_drive_shows_that_part_bold() => Shown(@"C:\⟦Dev⟧\_a", it => it.Toggle(TextFormats.Bold)).Must().Be(@"C:\[Bold: Dev]\_a");
   [XF] public void as_bold_in_a_part_of_it_that_ends_in_a_backslash_shows_that_part_bold() => Shown(@"C:\⟦Dev\⟧_a\_b", it => it.Toggle(TextFormats.Bold)).Must().Be(@"C:\[Bold: Dev\]_a\_b");
}
