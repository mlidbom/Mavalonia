using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary><see cref="PlainText.SourceOf"/>: such as to find text as it's seen, and highlight or select it in the markdown.</summary>
public class The_markdown_that_plain_text_is_shown_from
{
   const string Markdown = "# one\n\n- a **two** b\n\nx \\* y";
   readonly PlainText _text = RenderedMarkdown.Of(Markdown).PlainText;

   [XF] public void of_a_word_is_the_word() => SourceOf("one").Must().Be("one");
   [XF] public void of_a_bold_word_is_the_word_without_its_markup() => SourceOf("two").Must().Be("two");
   [XF] public void of_text_that_reaches_out_of_a_bold_word_has_the_markup_inside_it() => SourceOf("two b").Must().Be("two** b");
   [XF] public void of_text_of_two_blocks_has_the_markdown_between_them() => SourceOf("one\na").Must().Be("one\n\n- a");
   [XF] public void of_an_escaped_char_has_its_backslash() => SourceOf("*").Must().Be("\\*");
   [XF] public void of_a_line_of_the_text_of_a_document_with_Windows_line_breaks_is_that_line() => SourceIn("one\r\ntwo\r\n\r\nthree", "two\nthree").Must().Be("two\r\n\r\nthree");

   [XF] public void of_nothing_is_empty_where_text_typed_there_goes() => _text.SourceOf(new PlainTextRange(IndexOf("two"), 0)).Must().Be(EmptyAt(Markdown.IndexOf("**two", StringComparison.Ordinal)));
   [XF] public void of_the_line_break_between_two_blocks_is_empty_at_the_end_of_the_first() => _text.SourceOf(new PlainTextRange(IndexOf("\na"), 1)).Must().Be(EmptyAt("# one".Length));
   [XF] public void of_what_is_before_the_text_is_empty_at_its_start() => _text.SourceOf(new PlainTextRange(-5, 3)).Must().Be(EmptyAt("# ".Length));
   [XF] public void of_what_is_beyond_the_text_is_empty_at_its_end() => _text.SourceOf(new PlainTextRange(_text.Value.Length + 1, 3)).Must().Be(EmptyAt(Markdown.Length));
   [XF] public void of_a_range_that_reaches_beyond_the_text_ends_where_the_text_does() => _text.SourceOf(new PlainTextRange(IndexOf("y"), 10)).Must().Be(new SourceRange(Markdown.Length - 1, Markdown.Length));

   static SourceRange EmptyAt(int offset) => new(offset, offset);
   int IndexOf(string text) => _text.Value.IndexOf(text, StringComparison.Ordinal);
   string SourceOf(string text) => SourceIn(_text, Markdown, text);

   static string SourceIn(string markdown, string text) => SourceIn(RenderedMarkdown.Of(markdown).PlainText, markdown, text);

   ///<summary>The markdown that <paramref name="text"/> is shown from, where it's first in <paramref name="plainText"/>.</summary>
   static string SourceIn(PlainText plainText, string markdown, string text)
   {
      var source = plainText.SourceOf(new PlainTextRange(plainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length));
      return markdown[source.Start..source.End];
   }
}
