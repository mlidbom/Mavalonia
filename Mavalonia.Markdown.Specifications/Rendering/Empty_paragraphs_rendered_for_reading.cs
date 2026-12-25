using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>The empty paragraphs that the editor writes as blank lines, where the markdown is only read: see <see cref="Rendered_empty_paragraphs"/> for where it is written.</summary>
public class Empty_paragraphs_rendered_for_reading
{
   static IReadOnlyList<string> BlocksOf(string markdown) => RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).Described;

   [XF] public void are_there_for_the_middle_one_of_three_blank_lines_between_paragraphs() => BlocksOf("a\n\n\n\nb").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"\"", "paragraph \"b\""]);
   [XF] public void are_there_for_every_other_blank_line_after_the_first_between_paragraphs() => BlocksOf("a\n\n\n\n\n\nb").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"\"", "paragraph \"\"", "paragraph \"b\""]);
   [XF] public void are_not_there_for_the_one_blank_line_between_paragraphs() => BlocksOf("a\n\nb").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"b\""]);
   [XF] public void are_not_there_for_two_blank_lines_between_paragraphs_but_an_empty_last_line_is() => BlocksOf("a\n\n\nb").Must().SequenceEqual(["paragraph \"a\n\"", "paragraph \"b\""]);
   [XF] public void are_there_between_blocks_of_any_kind() => BlocksOf("# a\n\n\n\n```\nb\n```\n\n\n\n---").Must().SequenceEqual(["heading 1 \"a\"", "paragraph \"\"", "code \"b\"", "paragraph \"\"", "break \"\""]);
   [XF] public void are_there_for_blank_lines_with_windows_line_breaks() => BlocksOf("a\r\n\r\n\r\n\r\nb").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"\"", "paragraph \"b\""]);

   [XF] public void are_not_there_before_the_first_block() => BlocksOf("\n\n\n\na").Must().SequenceEqual(["paragraph \"a\""]);
   [XF] public void are_not_there_after_the_last_block() => BlocksOf("a\n\n\n\n").Must().SequenceEqual(["paragraph \"a\""]);
   [XF] public void are_not_there_after_a_heading_at_the_end() => BlocksOf("# a\n").Must().SequenceEqual(["heading 1 \"a\""]);
   [XF] public void are_not_there_after_code_at_the_end() => BlocksOf("```\na\n```\n").Must().SequenceEqual(["code \"a\""]);
   [XF] public void are_not_there_after_a_table_at_the_end() => BlocksOf("| A |\n|---|\n\n").Must().SequenceEqual(["header 0,0 \"A\""]);
   [XF] public void are_only_one_where_there_is_nothing_but_blank_lines() => BlocksOf("\n\n\n\n").Must().SequenceEqual(["paragraph \"\""]);

   [XF] public void are_inside_the_quote_whose_mark_is_on_their_line() => BlocksOf("> a\n>\n>\n>\n> b").Must().SequenceEqual(["quote > paragraph \"a\"", "quote > paragraph \"\"", "quote > paragraph \"b\""]);
   [XF] public void are_outside_the_quote_whose_mark_is_not_on_their_line() => BlocksOf("> a\n\n\n\nb").Must().SequenceEqual(["quote > paragraph \"a\"", "paragraph \"\"", "paragraph \"b\""]);
   [XF] public void are_inside_the_list_item_whose_indentation_is_on_their_line() => BlocksOf("- a\n\n  \n\n  b").Must().SequenceEqual(["• > paragraph \"a\"", "• > paragraph \"\"", "• > paragraph \"b\""]);
   [XF] public void are_outside_the_list_whose_indentation_is_not_on_their_line() => BlocksOf("- a\n\n\n\n- b").Must().SequenceEqual(["• > paragraph \"a\"", "paragraph \"\"", "• > paragraph \"b\""]);
   [XF] public void are_inside_a_list_item_whose_marker_is_alone_on_its_line_before_a_list_in_the_item() => BlocksOf("- a\n- \n  - b").Must().SequenceEqual(["• > paragraph \"a\"", "• > paragraph \"\"", "• > • > paragraph \"b\""]);
   [XF] public void are_inside_an_alert() => BlocksOf("> [!NOTE]\n> a\n>\n>\n>\n> b").Must().SequenceEqual(["Note > title \"Note\"", "Note > paragraph \"a\"", "Note > paragraph \"\"", "Note > paragraph \"b\""]);

   [XF] public void are_there_around_a_comment_but_it_is_not() => BlocksOf("a\n\n\n\n<!-- c -->\n\n\n\nb").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"\"", "paragraph \"\"", "paragraph \"b\""]);
   [XF] public void are_not_there_for_a_comment_between_paragraphs() => BlocksOf("a\n\n<!-- c -->\n\nb").Must().SequenceEqual(["paragraph \"a\"", "paragraph \"b\""]);
   [XF] public void are_counted_on_each_side_of_a_comment_apart() => BlocksOf("a\n\n\n<!-- c -->\n\n\nb").Must().SequenceEqual(["paragraph \"a\n\"", "paragraph \"b\""]);
   [XF] public void are_not_there_before_a_comment_at_the_start() => BlocksOf("<!-- c -->\n\n\n\na").Must().SequenceEqual(["paragraph \"a\""]);
   [XF] public void are_not_there_before_definitions_of_links_at_the_end() => BlocksOf("[a][b]\n\n\n\n[b]: c\n\n\n\n[d]: e").Must().SequenceEqual(["paragraph \"a\""]);

   [XF] public void are_empty_lines_of_the_plain_text() => RenderedMarkdown.Of("a\n\n\n\nb\n\n\n\n", MarkdownDialect.ForReading).PlainText.Value.Must().Be("a\n\nb");
   [XF] public void are_not_there_in_plain_text() => RenderedMarkdown.Of("a\n\n\n\nb", MarkdownDialect.PlainText).Described.Must().SequenceEqual(["paragraph \"a\n\n\n\nb\""]);
}
