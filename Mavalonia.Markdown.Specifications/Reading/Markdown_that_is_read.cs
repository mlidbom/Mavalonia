using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Specifications.Reading;

public abstract class Markdown_that_is_read
{
   static MarkdownToRead Read(string markdown)
   {
      var parsed = MarkdownWithSelection.Parse(markdown);
      var read = new MarkdownToRead(parsed.Markdown, MarkdownDialect.ForReading);
      read.Select(parsed.Selection);
      return read;
   }

   public class Moving_the_caret : Markdown_that_is_read
   {
      static string Move(string markdown, CaretMovement movement)
      {
         var read = Read(markdown);
         read.Move(movement);
         return new MarkdownWithSelection(MarkdownWithSelection.Parse(markdown).Markdown, read.Selection).ToString();
      }

      [XF] public void a_character_on_from_the_end_of_code_passes_its_backticks() => Move("`a‸` b", CaretMovement.ToTheCharacterAfter).Must().Be("`a` ‸b");
      [XF] public void a_character_back_from_after_code_passes_its_backticks() => Move("`a` ‸b", CaretMovement.ToTheCharacterBefore).Must().Be("`a‸` b");
   }

   public class Selecting_with_the_caret : Markdown_that_is_read
   {
      static string Select(string markdown, CaretMovement movement, int times)
      {
         var read = Read(markdown);
         for(var time = 0; time < times; time++) read.Move(movement, extendSelection: true);
         return read.SelectedMarkdown;
      }

      [XF] public void a_character_back_over_an_image_selects_all_of_it() => Select("a ![b c](d.png)‸ e", CaretMovement.ToTheCharacterBefore, times: 1).Must().Be("![b c](d.png)");
      [XF] public void a_character_back_goes_on_before_an_image() => Select("a ![b c](d.png)‸ e", CaretMovement.ToTheCharacterBefore, times: 2).Must().Be(" ![b c](d.png)");
      [XF] public void a_word_back_over_an_image_selects_all_of_it() => Select("a ![b c](d.png)‸ e", CaretMovement.ToTheWordBefore, times: 1).Must().Be("![b c](d.png)");
      [XF] public void a_character_back_goes_on_before_a_table_on_the_next_line() => Select("a\n‸b | c\n---|---", CaretMovement.ToTheCharacterBefore, times: 2).Must().Be("a\n");
      [XF] public void a_character_on_over_an_image_selects_all_of_it() => Select("a ‸![b c](d.png) e", CaretMovement.ToTheCharacterAfter, times: 1).Must().Be("![b c](d.png)");
   }

   public class Selecting_a_word : Markdown_that_is_read
   {
      static string SelectTheWordAt(int index, string markdown)
      {
         var read = new MarkdownToRead(markdown, MarkdownDialect.ForReading);
         read.SelectTheWordAt(new RenderedPosition(read.Rendered.Blocks[0], index));
         return read.SelectedMarkdown;
      }

      [XF] public void selects_it_without_the_space_after_it() => SelectTheWordAt(3, "a **two** b").Must().Be("**two**");
      [XF] public void of_the_description_of_an_image_selects_the_image() => SelectTheWordAt(5, "a ![b cd](e.png) f").Must().Be("![b cd](e.png)");
   }

   public class Copying : Markdown_that_is_read
   {
      static string Copied(string markdown) => Read(markdown).SelectedMarkdown;

      [XF] public void nothing_copies_nothing() => Copied("a‸b").Must().Be("");
      [XF] public void formatted_text_copies_its_markup() => Copied("a **b⟦c** [d](e) `f⟧g`").Must().Be("**c** [d](e) `f`");
      [XF] public void a_bare_URL_copies_it_as_it_is_written() => Copied("a ⟦https://example.org⟧ b").Must().Be("https://example.org");
      [XF] public void an_image_copies_its_markup() => Copied("⟦a ![b c](d.png) e⟧").Must().Be("a ![b c](d.png) e");
      [XF] public void a_link_that_is_defined_elsewhere_copies_its_definition() => Copied("a ⟦[b][c]⟧ d\n\n[c]: https://e.f").Must().Be("[b][c]\n\n[c]: https://e.f");
      [XF] public void several_links_that_are_defined_elsewhere_copies_their_definitions() => Copied("⟦[b]\n\n- [c][d] [b]⟧\n\n[b]: https://e.f\n[d]: https://g.h").Must().Be("[b]\n\n- [c][d] [b]\n\n[b]: https://e.f\n[d]: https://g.h");
      [XF] public void a_link_with_its_definition_copies_that_once() => Copied("⟦[b]\n\n[b]: https://e.f\n\nc⟧").Must().Be("[b]\n\n[b]: https://e.f\n\nc");
      [XF] public void tasks_copies_their_boxes() => Copied("⟦- [ ] a\n- [x] b⟧").Must().Be("- [ ] a\n- [x] b");
      [XF] public void an_alert_copies_its_kind() => Copied("⟦> [!NOTE]\n> a⟧").Must().Be("> [!NOTE]\n> a");
      [XF] public void the_title_of_an_alert_alone_copies_its_text() => Copied("> ⟦[!NOTE]⟧\n> a").Must().Be("Note");
      [XF] public void from_the_middle_of_an_alert_copies_no_kind() => Copied("> [!NOTE]\n> a⟦b\n>\n> c⟧").Must().Be("b\n\nc");
      [XF] public void from_the_middle_of_the_title_of_an_alert_copies_its_text() => Copied("> [!NO⟦TE]\n> a⟧").Must().Be("te\na");
      [XF] public void to_the_middle_of_the_title_of_an_alert_copies_its_text() => Copied("⟦a\n\n> [!NO⟧TE]\n> b").Must().Be("a\n\n> No");
      [XF] public void one_task_copies_its_box() => Copied("- ⟦[x] a⟧").Must().Be("- [x] a");
      [XF] public void one_task_of_several_lines_copies_its_box_and_lines() => Copied("> 1. ⟦[ ] a\n>    b⟧").Must().Be("1. [ ] a\n   b");
      [XF] public void a_task_without_its_box_copies_its_text() => Copied("- [x] ⟦a⟧").Must().Be("a");
      [XF] public void up_to_the_start_of_a_block_of_code_copies_nothing_of_it() => Copied("⟦a\n\n```\n⟧b\n```").Must().Be("a\n\n");
      [XF] public void up_to_the_start_of_a_table_copies_nothing_of_it() => Copied("⟦a\n\n| ⟧b | c |\n|---|---|").Must().Be("a\n\n");
      [XF] public void up_to_the_start_of_a_table_on_the_next_line_copies_nothing_of_it() => Copied("> ⟦a\n> | ⟧b | c |\n|---|---|").Must().Be("a\n");
      [XF] public void up_to_the_start_of_a_heading_copies_nothing_of_it() => Copied("⟦a\n\n# ⟧b").Must().Be("a\n\n");
      [XF] public void up_to_the_start_of_a_list_item_copies_nothing_of_it() => Copied("⟦a\n\n- ⟧b").Must().Be("a\n\n");
      [XF] public void from_the_end_of_a_block_of_code_copies_nothing_of_it() => Copied("```\na⟦\n```\n\nb⟧").Must().Be("\n\nb");
      [XF] public void from_the_end_of_a_table_copies_nothing_of_it() => Copied("| a | b⟦ |\n|---|---|\n\nc⟧").Must().Be("\n\nc");
      [XF] public void from_one_cell_to_the_start_of_the_next_copies_the_table() => Copied("| ⟦a | ⟧b |\n|---|---|").Must().Be("| a | b |\n|---|---|");
      [XF] public void indented_code_with_text_copies_its_indentation() => Copied("⟦a\n\n    b\n    c⟧").Must().Be("a\n\n    b\n    c");
      [XF] public void a_part_of_indented_code_copies_it_without_the_indentation() => Copied("    a⟦b\n    c⟧d").Must().Be("b\nc");
      [XF] public void an_underlined_heading_copies_its_line() => Copied("⟦a\n===\nb⟧").Must().Be("a\n===\nb");
      [XF] public void a_table_copies_it() => Copied("⟦| a | b |\n|---|---|\n| 1 | 2⟧ |").Must().Be("| a | b |\n|---|---|\n| 1 | 2 |");
      [XF] public void across_an_empty_paragraph_copies_its_blank_lines() => Copied("⟦a\n\n\n\nb⟧").Must().Be("a\n\n\n\nb");
      [XF] public void from_the_middle_of_a_paragraph_across_an_empty_paragraph_copies_its_blank_lines() => Copied("a⟦b\n\n\n\nc⟧").Must().Be("b\n\n\n\nc");
      [XF] public void across_an_empty_paragraph_in_a_quote_copies_its_blank_lines() => Copied("> ⟦a\n>\n>\n>\n> b⟧").Must().Be("a\n\n\n\nb");
      [XF] public void all_copies_all() => AllCopied("# a\n\n- b\n  - c\n\n```cs\nd\n```").Must().Be("# a\n\n- b\n  - c\n\n```cs\nd\n```");

      static string AllCopied(string markdown)
      {
         var read = Read(markdown + "‸");
         read.SelectAll();
         return read.SelectedMarkdown;
      }
   }

   public class Copying_as_text : Markdown_that_is_read
   {
      static string Copied(string markdown) => Read(markdown).SelectedText;

      [XF] public void copies_code_without_its_backticks() => Copied("Look up ⟦`SomeSymbol`⟧ there").Must().Be("SomeSymbol");
      [XF] public void copies_a_link_as_its_text() => Copied("See ⟦[the docs](https://e.f)⟧ there").Must().Be("the docs");
      [XF] public void copies_a_path_as_it_is_shown_with_all_its_backslashes() => Copied(@"In ⟦C:\Dev\a\_b\*.cs⟧ there").Must().Be(@"C:\Dev\a\_b\*.cs");
      [XF] public void copies_exactly_the_chars_that_are_selected() => Copied("a **b⟦c** [d](e) `f⟧g` h").Must().Be("c d f");
      [XF] public void copies_an_image_as_its_description() => Copied("⟦a ![b c](d.png) e⟧").Must().Be("a b c e");
      [XF] public void copies_a_bare_URL_as_it_is_written() => Copied("a ⟦https://example.org⟧ b").Must().Be("https://example.org");
      [XF] public void copies_an_entity_as_the_char_it_is() => Copied("⟦a &amp; b⟧").Must().Be("a & b");
      [XF] public void copies_a_part_of_an_item_of_a_list_without_its_marker() => Copied("1. ⟦a⟧").Must().Be("a");
      [XF] public void copies_a_part_of_a_cell_of_a_table() => Copied("| A⟦B⟧ |\n|---|").Must().Be("B");
      [XF] public void copies_a_part_of_code() => Copied("```\na ⟦*b*⟧\n```").Must().Be("*b*");
      [XF] public void nothing_copies_nothing() => Copied("a‸b").Must().Be("");

      [XF] public void copies_the_lines_of_a_paragraph_on_lines_of_their_own() => Copied("⟦a\nb⟧").Must().Be("a\nb");
      [XF] public void copies_a_blank_line_between_blocks() => Copied("⟦# a\n\nb\n\nc⟧").Must().Be("a\n\nb\n\nc");
      [XF] public void copies_one_more_blank_line_for_each_empty_paragraph() => Copied("⟦a\n\n\n\nb\n\n\n\n\n\nc⟧").Must().Be("a\n\n\nb\n\n\n\nc");
      [XF] public void copies_a_code_block_as_its_code() => Copied("⟦a\n\n```cs\nb\n  c\n```⟧").Must().Be("a\n\nb\n  c");
      [XF] public void copies_what_is_selected_of_a_code_block() => Copied("⟦a\n\n```cs\nb⟧c\n```").Must().Be("a\n\nb");
      [XF] public void copies_a_quote_without_its_marks() => Copied("⟦a\n\n> b\n>\n> c⟧").Must().Be("a\n\nb\n\nc");
      [XF] public void copies_the_title_of_an_alert_as_a_line() => Copied("⟦> [!NOTE]\n> a⟧").Must().Be("Note\n\na");
      [XF] public void copies_nothing_of_a_block_that_it_ends_at_the_start_of() => Copied("⟦a\n\n- ⟧b").Must().Be("a\n\n");
      [XF] public void copies_nothing_of_a_block_that_it_starts_at_the_end_of() => Copied("a⟦\n\nb⟧").Must().Be("\n\nb");

      [XF] public void a_list_copies_its_items_one_to_a_line_after_a_bullet() => Copied("⟦- a\n- b⟧").Must().Be("• a\n• b");
      [XF] public void a_list_copies_its_items_one_to_a_line_after_their_numbers() => Copied("⟦3. a\n4. b⟧").Must().Be("3. a\n4. b");
      [XF] public void a_list_in_an_item_copies_it_indented_after_the_bullets_of_its_depth() => Copied("⟦- a\n  - b\n    - c\n- d⟧").Must().Be("• a\n  ◦ b\n    ▪ c\n• d");
      [XF] public void an_item_of_a_list_copies_its_other_lines_indented() => Copied("⟦1. a\n   b\n\n   c\n2. d⟧").Must().Be("1. a\n   b\n\n   c\n2. d");
      [XF] public void a_list_copies_a_blank_line_between_it_and_the_paragraphs_around_it() => Copied("⟦a\n\n- b\n\nc⟧").Must().Be("a\n\n• b\n\nc");
      [XF] public void tasks_copies_their_boxes_after_a_bullet() => Copied("⟦- [ ] a\n- [x] b⟧").Must().Be("• ☐ a\n• ☑ b");
      [XF] public void from_the_middle_of_an_item_of_a_list_copies_no_marker_before_it() => Copied("1. a⟦b\n2. c⟧").Must().Be("b\n2. c");
      [XF] public void blocks_inside_one_item_of_a_list_copies_no_marker_of_it() => Copied("1. ⟦a\n\n   b⟧").Must().Be("a\n\nb");
      [XF] public void items_of_a_list_inside_an_item_copies_no_indentation_for_that_item() => Copied("- a\n  - ⟦b\n  - c⟧").Must().Be("◦ b\n◦ c");

      [XF] public void a_table_copies_its_rows_one_to_a_line_and_its_cells_with_tabs_between() => Copied("⟦| A | B |\n|---|---|\n| 1 | 2 |⟧").Must().Be("A\tB\n1\t2");
      [XF] public void a_table_copies_a_line_break_in_a_cell_as_a_space() => Copied("⟦| A<br>B | C |\n|---|---|⟧").Must().Be("A B\tC");
      [XF] public void a_table_copies_a_blank_line_between_it_and_the_paragraphs_around_it() => Copied("⟦a\n\n| A |\n|---|\n| 1 |\n\nb⟧").Must().Be("a\n\nA\n1\n\nb");
      [XF] public void a_table_in_an_item_of_a_list_copies_its_rows_indented() => Copied("⟦- a\n\n  | A | B |\n  |---|---|\n  | 1 | 2 |\n- b⟧").Must().Be("• a\n\n  A\tB\n  1\t2\n• b");
   }

   public class Copying_as_HTML : Markdown_that_is_read
   {
      static string Copied(string markdown) => Read(markdown).SelectedHtml.Trim();

      [XF] public void formatted_text_copies_its_formatting() => Copied("a ⟦**b** [c](https://d.e)⟧").Must().Be("<p><strong>b</strong> <a href=\"https://d.e\">c</a></p>");
      [XF] public void a_line_break_copies_a_line_break() => Copied("⟦a\nb⟧").Must().Be("<p>a<br />\nb</p>");
      [XF] public void HTML_copies_it_as_text() => Copied("⟦a <b>c⟧").Must().Be("<p>a &lt;b&gt;c</p>");
      [XF] public void blocks_of_HTML_copies_them_as_text() => Copied("⟦<div>\n**a**\n</div>\n\nb⟧").Must().Be("<p>&lt;div&gt;<br />\n**a**<br />\n&lt;/div&gt;</p>\n<p>b</p>");
      [XF] public void a_br_tag_copies_a_line_break() => Copied("⟦a<br>b⟧").Must().Be("<p>a<br />b</p>");
      [XF] public void comments_copies_none_of_them() => Copied("⟦a\n\n<!-- b -->\n\nc <!-- d --> e⟧").Must().Be("<p>a</p>\n<p>c  e</p>");
      [XF] public void an_alert_copies_its_kind_as_text() => Copied("⟦> [!WARNING]\n> a⟧").Must().Satisfy(it => it.Contains("<strong>Warning</strong>", StringComparison.Ordinal) && !it.Contains("<svg", StringComparison.Ordinal));
      [XF] public void an_image_copies_a_link_to_it() => Copied("⟦![b](https://c.d)⟧").Must().Be("<p><a href=\"https://c.d\">b</a></p>");
      [XF] public void an_image_without_a_description_copies_a_link_to_it() => Copied("⟦![](https://c.d)⟧").Must().Be("<p><a href=\"https://c.d\">image</a></p>");
      [XF] public void an_image_in_a_link_copies_the_link() => Copied("⟦[![b](https://c.d)](https://e.f)⟧").Must().Be("<p><a href=\"https://e.f\">b</a></p>");
      [XF] public void a_link_to_a_path_that_starts_with_a_drive_letter_copies_the_path_as_written() => Copied(@"⟦[a](C:\b\.c)⟧").Must().Be("<p><a href=\"C:%5Cb%5C.c\">a</a></p>");
      [XF] public void an_image_at_a_path_that_starts_with_a_drive_letter_copies_a_link_to_the_path_as_written() => Copied(@"⟦![a](C:\b\_c.png)⟧").Must().Be("<p><a href=\"C:%5Cb%5C_c.png\">a</a></p>");
      [XF] public void code_in_a_cell_copies_an_escaped_pipe_in_it_without_its_backslash() => Copied("⟦| A |\n|---|\n| `a \\| b` |⟧").Must().Contain("<code>a | b</code>");
      ///<summary>As from the editor. The markdown that is copied with it has the blank lines.</summary>
      [XF] public void an_empty_paragraph_copies_no_space_for_it() => Copied("⟦a\n\n\n\nb⟧").Must().Be("<p>a</p>\n<p>b</p>");
      [XF] public void nothing_but_code_copies_none() => Copied("```\n⟦a⟧\n```").Must().Be("");
      [XF] public void nothing_copies_none() => Copied("a‸").Must().Be("");
      [XF] public void hundreds_of_opening_brackets_that_none_closes_copies_them() => Copied($"⟦{new string('[', 500)}⟧").Must().Be($"<p>{new string('[', 500)}</p>");
      [XF] public void formats_inside_one_another_in_quotes_as_deep_as_can_be_read_copies_none() => Copied($"⟦{new string('>', 125)}*a **b *c ~~d~~ c* b** a*⟧").Must().Be("");
      [XF] public void quotes_inside_one_another_hundreds_deep_copies_none() => Copied($"⟦{new string('>', 500)}a⟧").Must().Be("");
   }

   public class Showing_other_markdown : Markdown_that_is_read
   {
      static string Show(string markdown, string insteadOf)
      {
         var read = Read(insteadOf);
         read.Show(markdown, MarkdownDialect.ForReading);
         return new MarkdownWithSelection(read.Rendered.Source, read.Selection).ToString();
      }

      [XF] public void that_goes_on_after_what_was_there_leaves_what_is_selected_selected() => Show("a b c d", insteadOf: "a ⟦b⟧ c").Must().Be("a ⟦b⟧ c d");
      [XF] public void that_is_another_selects_nothing() => Show("x b c", insteadOf: "a ⟦b⟧ c").Must().Be("‸x b c");
      [XF] public void that_is_shorter_selects_nothing() => Show("a", insteadOf: "a ⟦b⟧ c").Must().Be("‸a");
   }
}
