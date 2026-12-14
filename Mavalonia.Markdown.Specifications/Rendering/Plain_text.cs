using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Specifications.Rendering;

public class Plain_text
{
   readonly PlainText _text = RenderedMarkdown.Of("# one\n\n- **two**\n\n| a | b |\n|---|---|", MarkdownDialect.ForReading).PlainText;

   [XF] public void has_the_text_of_each_block_on_lines_of_its_own() => _text.Value.Must().Be("one\ntwo\na\nb");
   [XF] public void has_the_part_of_a_block_that_a_range_is_in() => PartsOf("wo").Must().SequenceEqual(["two 1..3"]);
   [XF] public void has_the_parts_of_all_the_blocks_that_a_range_is_in() => PartsOf("ne\ntwo\na").Must().SequenceEqual(["one 1..3", "two 0..3", "a 0..1"]);
   [XF] public void has_no_part_for_the_end_of_a_block_that_a_range_ends_with() => PartsOf("e\n").Must().SequenceEqual(["one 2..3"]);

   [XF] public void has_the_range_of_each_part_of_a_block_that_a_range_is_in() => _text.PartsOf(RangeOf("ne\ntwo\na")).Select(it => TextOf(_text.RangeOf(it))).Must().SequenceEqual(["ne", "two", "a"]);

   [XF] public void has_the_range_of_a_stretch_of_a_block()
   {
      var rendered = RenderedMarkdown.Of("one\n\na **two** b", MarkdownDialect.ForReading);
      var block = rendered.Blocks[1];
      var bold = block.Text.StretchesOfTheSameFormatting.Single(it => it.Formatting.Has(TextFormats.Bold));
      rendered.PlainText.RangeOf(new PartOfABlock(block, bold.Start, bold.Start + bold.Length)).Must().Be(new PlainTextRange("one\na ".Length, "two".Length));
   }

   [XF] public void has_no_range_of_a_part_of_a_block_of_another_text() =>
      new Action(() => _text.RangeOf(new PartOfABlock(RenderedMarkdown.Of("one").Blocks[0], 0, 3))).Must().Throw<ArgumentException>();

   [XF] public void has_the_links_written_in_the_markdown_each_over_the_whole_of_its_text_whatever_formatting_is_inside_it() =>
      LinksIn("See [a **b** c](x) and [d](y)[e](z)\n\n- https://f.g").Must().SequenceEqual(["a b c → x", "d → y", "e → z", "https://f.g → https://f.g"]);

   PlainTextRange RangeOf(string text) => new(_text.Value.IndexOf(text, StringComparison.Ordinal), text.Length);
   string TextOf(PlainTextRange range) => _text.Value.Substring(range.Start, range.Length);
   IReadOnlyList<string> PartsOf(string text) => [.._text.PartsOf(RangeOf(text)).Select(it => $"{it.Block.Text.Value} {it.Start}..{it.End}")];

   static IReadOnlyList<string> LinksIn(string markdown)
   {
      var text = RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading).PlainText;
      return [..text.Links.Select(it => $"{text.Value.Substring(it.Range.Start, it.Range.Length)} → {it.Link.Target}")];
   }
}
