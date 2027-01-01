using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>What is selected of the text that a document shows, which is that of all its blocks in a row.</summary>
sealed record SelectedText(string Before, string Selected, string After, bool IsEmpty, bool StartsItsBlock, bool EndsItsBlock)
{
   internal static SelectedText Of(RenderedMarkdown rendered, RenderedPosition start, RenderedPosition end)
   {
      var text = string.Concat(rendered.Blocks.Select(it => it.Text.Value));
      var (startInText, endInText) = (IndexInText(start), IndexInText(end));
      return new SelectedText(text[..startInText], text[startInText..endInText], text[endInText..], IsEmpty: start == end, StartsItsBlock: start.Index == 0, EndsItsBlock: end.IsAtTheEndOfItsBlock);

      int IndexInText(RenderedPosition position) => rendered.Blocks.TakeWhile(it => it != position.Block).Sum(it => it.Text.Length) + position.Index;
   }

   internal string Unchanged => Before + Selected + After;
   internal string ReplacedBy(string text) => Before + text + After;
   internal string WithoutTheCharacterBefore => IsEmpty && !StartsItsBlock ? Before[..^1] + After : ReplacedBy("");
   internal string WithoutTheCharacterAfter => IsEmpty && !EndsItsBlock ? Before + After[1..] : ReplacedBy("");
}
