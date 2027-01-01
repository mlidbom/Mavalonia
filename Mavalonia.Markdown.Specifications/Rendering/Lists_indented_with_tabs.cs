using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>In CommonMark, a tab before the text of a line goes on to the next column that is a multiple of four.</summary>
public class Lists_indented_with_tabs
{
   static void Rendered(string markdown, params string[] blocks) => RenderedMarkdown.Of(markdown).Described.Must().SequenceEqual(blocks);
   static void RenderedForReading(string markdown, params string[] blocks) => RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).Described.Must().SequenceEqual(blocks);

   [XF] public void show_code_one_tab_in() => Rendered("- a\n\n\t```\n\tb\n\t  c\n\t```", "• > paragraph \"a\"", "• > code \"b\n  c\"");
   [XF] public void show_code_two_tabs_in() => Rendered("- a\n\t- b\n\t\t```\n\t\tc\n\t\t```", "• > paragraph \"a\"", "• > • > paragraph \"b\"", "• > • > code \"c\"");
   [XF] public void show_the_tabs_that_the_code_itself_has() => Rendered("- a\n\n\t```\n\tb\n\t\tc\n\t```", "• > paragraph \"a\"", "• > code \"b\n\tc\"");
   [XF] public void show_what_is_left_of_a_tab_that_the_code_starts_inside_as_spaces() => Rendered("- a\n\n  ```\n\tb\n  ```", "• > paragraph \"a\"", "• > code \"  b\"");
   [XF] public void show_code_without_fences_where_it_is_only_read() => RenderedForReading("- a\n\n\t\tb\n\t\t\tc", "• > paragraph \"a\"", "• > code \"  b\n  \tc\"");
   [XF] public void show_an_empty_paragraph_of_an_item_in_it() => Rendered("- a\n\t\n\t\n\t\n\tb", "• > paragraph \"a\"", "• > paragraph \"\"", "• > paragraph \"b\"");
   [XF] public void show_a_quote_with_a_tab_after_its_mark() => Rendered(">\t- a\n>\t\t- b", "quote > • > paragraph \"a\"", "quote > • > • > paragraph \"b\"");
   [XF] public void show_an_item_with_a_tab_after_its_marker() => Rendered("1.\ta\n\n\tb\n\t- c", "1. > paragraph \"a\"", "1. > paragraph \"b\"", "1. > • > paragraph \"c\"");

   static readonly string[] Pieces = ["a", "\n", "- ", "-", "1.", "  ", "\t", ">", "```", "\n\n"];
   static readonly string[] Starts = ["", "- a\n", "- a\n\t- b\n"];

   ///<summary>Every sequence of four pieces that has a tab, after each of the starts.</summary>
   static IEnumerable<string> Markdowns => from start in Starts from one in Pieces from two in Pieces from three in Pieces from four in Pieces let end = one + two + three + four where end.Contains('\t', StringComparison.Ordinal) select start + end;

   ///<summary>A tab can be in the text too, such as after a marker that is the text of a paragraph, or in code.</summary>
   static IReadOnlyList<string> DescribeWithoutWhiteSpace(RenderedMarkdown rendered) => [..ExpandedTabs.Describe(rendered).Select(it => string.Concat(it.Where(character => character is not (' ' or '\t'))))];

   static IEnumerable<string> RenderedOtherwiseThanInSpaces(MarkdownDialect dialect) =>
      Markdowns.Where(it => !DescribeWithoutWhiteSpace(RenderedMarkdown.Of(it, dialect)).SequenceEqual(DescribeWithoutWhiteSpace(RenderedMarkdown.Of(ExpandedTabs.In(it), dialect))));

   [XF] public void show_the_same_as_with_spaces() => RenderedOtherwiseThanInSpaces(MarkdownDialect.ForEditing).Must().BeEmpty();
   [XF] public void show_the_same_as_with_spaces_where_they_are_only_read() => RenderedOtherwiseThanInSpaces(MarkdownDialect.ForReading).Must().BeEmpty();
}
