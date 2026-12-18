using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary><see cref="PlainText.PartsOf"/> finds the blocks that a range is in without looking at the others: these pin that it finds the same parts as looking at every block would.</summary>
public class Plain_text_of_many_blocks
{
   readonly PlainText _text = RenderedMarkdown.Of(string.Join("\n\n", Enumerable.Range(0, 1000).Select(it => $"paragraph {it}")), MarkdownDialect.ForReading).PlainText;

   [XF] public void has_the_part_of_a_block_far_into_it_that_a_range_is_in() => PartsOf("graph 500").Must().SequenceEqual(["paragraph 500 4..13"]);
   [XF] public void has_the_parts_of_the_blocks_far_into_it_that_a_range_is_in() => PartsOf("500\nparagraph 501\npara").Must().SequenceEqual(["paragraph 500 10..13", "paragraph 501 0..13", "paragraph 502 0..4"]);
   [XF] public void has_the_part_of_the_last_block_that_a_range_is_in() => PartsOf("graph 999").Must().SequenceEqual(["paragraph 999 4..13"]);
   [XF] public void has_the_part_of_the_first_block_that_a_range_from_before_the_text_is_in() => PartsOf(new PlainTextRange(-5, 9)).Must().SequenceEqual(["paragraph 0 0..4"]);
   [XF] public void has_the_part_of_the_last_block_that_a_range_beyond_the_text_is_in() => PartsOf(new PlainTextRange(_text.Value.Length - 3, 10)).Must().SequenceEqual(["paragraph 999 10..13"]);
   [XF] public void has_no_part_of_a_range_after_the_text() => PartsOf(new PlainTextRange(_text.Value.Length + 1, 10)).Must().BeEmpty();
   [XF] public void has_no_part_of_the_line_break_between_two_blocks() => PartsOf(new PlainTextRange(_text.Value.IndexOf("\nparagraph 501", StringComparison.Ordinal), 1)).Must().BeEmpty();
   [XF] public void has_no_part_of_an_empty_range() => PartsOf(new PlainTextRange(_text.Value.IndexOf("graph 500", StringComparison.Ordinal), 0)).Must().BeEmpty();

   [XF] public void has_for_any_range_the_part_of_each_block_that_is_in_it()
   {
      var random = new Random(1);
      var rendered = RenderedMarkdown.Of(string.Join("\n\n", Enumerable.Range(0, 300).Select(_ => Block(random))), MarkdownDialect.ForReading);
      var text = rendered.PlainText;
      var ranges = Enumerable.Range(0, 3000).Select(_ => new PlainTextRange(random.Next(-20, text.Value.Length + 20), random.Next(0, 60)));

      ranges.Where(range => !text.PartsOf(range).SequenceEqual(InEachBlock(range))).Must().BeEmpty();

      // What of the range is in each block, as found by looking at every block, from the first to the last.
      IEnumerable<PartOfABlock> InEachBlock(PlainTextRange range) =>
         rendered.Blocks.Select(block => (Block: block, Start: text.RangeOf(new PartOfABlock(block, 0, block.Text.Length)).Start))
                 .Select(it => new PartOfABlock(it.Block, Math.Max(0, range.Start - it.Start), Math.Min(it.Block.Text.Length, range.End - it.Start)))
                 .Where(it => it.Start < it.End);
   }

   ///<summary>Blocks of many lengths, among them empty paragraphs, which are what two more blank lines after one make.</summary>
   static string Block(Random random) => random.Next(6) switch
   {
      0 => "\n\n",
      1 => "x",
      _ => string.Join(' ', Enumerable.Range(0, random.Next(1, 12)).Select(_ => "word"))
   };

   IReadOnlyList<string> PartsOf(string text) => PartsOf(new PlainTextRange(_text.Value.IndexOf(text, StringComparison.Ordinal), text.Length));
   IReadOnlyList<string> PartsOf(PlainTextRange range) => [.._text.PartsOf(range).Select(it => $"{it.Block.Text.Value} {it.Start}..{it.End}")];
}
