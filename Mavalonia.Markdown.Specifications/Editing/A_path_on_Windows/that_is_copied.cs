using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Xunit;
using static Mavalonia.Markdown.Specifications.Editing.Editing;
using static Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows.ShownAfter;

namespace Mavalonia.Markdown.Specifications.Editing.A_path_on_Windows;

public class that_is_copied
{
   static T Copied<T>(string markdown, Func<RenderedEditor, T> copy)
   {
      using var editor = EditorOf(markdown);
      return copy(editor);
   }

   [XF] public void as_text_is_the_path_as_it_is_shown() => Copied(@"a ⟦C:\Dev\_a\⟧ b", it => it.SelectedText).Must().Be(@"C:\Dev\_a\");
   [XF] public void as_rich_text_is_the_path_as_it_is_shown() => Copied(@"a ⟦C:\Dev\_a\⟧ b", it => it.SelectedHtml.Trim()).Must().Be(@"<p>C:\Dev\_a\</p>");
   [XF] public void as_rich_text_from_a_cell_has_no_backslash_before_a_pipe() => Copied("⟦| C:\\Dev\\|a |\n|---|⟧", it => it.SelectedHtml).Must().Contain(@"C:\Dev|a");
   [XF] public void as_markdown_is_the_path_as_it_is_written() => Copied(@"a ⟦C:\Dev\_a\⟧ b", it => it.SelectedMarkdown).Must().Be(@"C:\Dev\_a\");
   [XF] public void as_markdown_is_escaped_as_it_is_written() => Copied(@"⟦C:\\Dev\\\_a a \\ b⟧ c", it => it.SelectedMarkdown).Must().Be(@"C:\\Dev\\\_a a \\ b");

   [Theory]
   [InlineData(@"C:\⟦Dev\_a⟧", @"Dev\_a")]
   [InlineData(@"⟦\\ser⟧ver\_a", @"\\ser")]
   [InlineData(@"C:\⟦Dev\_a b⟧", @"Dev\_a b")]
   [InlineData(@"C:\Dev\⟦__pycache__⟧\a", "__pycache__")]
   [InlineData(@"C:\Dev\⟦*.cs and D:\Dev\*⟧.md", @"*.cs and D:\Dev\*")]
   [InlineData("C:\\Dev⟦\\_a\n\nb⟧", "\\_a\nb")]
   [InlineData("> C:\\Dev⟦\\_a b\n> c⟧", "\\_a b\nc")]
   [InlineData("- C:\\Dev⟦\\_a b\n  c⟧", "\\_a b\nc")]
   [InlineData("a\n\n⟦b\n\n\\\\ser⟧ver\\_a", "b\n\\\\ser")]
   public void as_markdown_in_part_shows_that_part(string markdown, string shown) => Shown("‸" + Copied(markdown, it => it.SelectedMarkdown)).Must().Be(shown);
}
