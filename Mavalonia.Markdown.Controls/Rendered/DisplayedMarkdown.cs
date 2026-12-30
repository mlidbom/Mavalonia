using System.Collections.Immutable;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Markdown as a <see cref="MarkdownView"/> displays it: with the labels of links and the links that the application draws in place of the text that they're over, then with diagrams in place of the code that describes them, and then with the code that lines include in place of those lines.</summary>
sealed class DisplayedMarkdown
{
   readonly RenderedMarkdown _original;

   readonly LinksInPlace _links;
   readonly DiagramsInPlace _diagrams;
   readonly IncludedCodeInPlace _includedCode;

   DisplayedMarkdown(RenderedMarkdown original, LinksInPlace links, DiagramsInPlace diagrams, IncludedCodeInPlace includedCode)
   {
      _original = original;
      _links = links;
      _diagrams = diagrams;
      _includedCode = includedCode;
   }

   ///<summary>What is displayed of <paramref name="original"/> when nothing is in place of any of its text.</summary>
   internal static DisplayedMarkdown Of(RenderedMarkdown original) => new(original, new LinksInPlace(original, [], []), new DiagramsInPlace(original, _ => false), new IncludedCodeInPlace(original, _ => null));

   ///<summary>What is displayed of <paramref name="original"/>, with the labels of <paramref name="links"/>, the links of the markdown whose <see cref="Link.Target"/> is one of <paramref name="drawnLinks"/> as the application draws them, the code that <paramref name="isShownAsADiagram"/> as a diagram, and the code that <paramref name="codeOf"/> knows.</summary>
   ///<remarks>What is the same as in this is kept: text with other labels or drawn links is read from the markdown anew, and all that is another <see cref="Rendered"/> is laid out anew.</remarks>
   internal DisplayedMarkdown FollowedBy(RenderedMarkdown original, IReadOnlyList<TextLink> links, ImmutableHashSet<string> drawnLinks, Func<CodeBlock, bool> isShownAsADiagram, Func<CodeInclusion, IncludedCode?> codeOf)
   {
      var linksInPlace = new LinksInPlace(original, links, drawnLinks);
      if(linksInPlace.AreTheSameAs(_links)) linksInPlace = _links;

      var diagrams = _diagrams.IsOf(linksInPlace.Applied, isShownAsADiagram) ? _diagrams : new DiagramsInPlace(linksInPlace.Applied, isShownAsADiagram);
      return new DisplayedMarkdown(original, linksInPlace, diagrams, _includedCode.IsOf(diagrams.Applied, codeOf) ? _includedCode : new IncludedCodeInPlace(diagrams.Applied, codeOf));
   }

   internal RenderedMarkdown Rendered => _includedCode.Applied;

   ///<summary>The parts of the blocks that show <paramref name="range"/> of the original's <see cref="RenderedMarkdown.PlainText"/>, or what is displayed in place of it.</summary>
   internal IEnumerable<PartOfABlock> PartsOf(PlainTextRange range) => Rendered.PlainText.PartsOf(_includedCode.Displayed(_links.Displayed(range)));

   ///<summary>Where a link over <paramref name="range"/> is shown: as <see cref="PartsOf"/>, but without what stands for text that isn't seen, such as code in place of the line that includes it, or a diagram.</summary>
   internal IEnumerable<PartOfABlock> PartsToLink(PlainTextRange range) => PartsToHighlight(range).Where(it => it.Block is not DiagramBlock);

   ///<summary>Where a highlight over <paramref name="range"/> is shown: as <see cref="PartsToLink"/>, but also behind all of a diagram when it's over any of what describes that, so that a person who searches sees that something is found there.</summary>
   internal IEnumerable<PartOfABlock> PartsToHighlight(PlainTextRange range) =>
      PartsOf(range).Where(it => it.Block is not IncludedCodeBlock).Select(it => it.Block is DiagramBlock diagram ? PartOfABlock.AllOf(diagram) : it);

   ///<summary><paramref name="block"/> as it is in the original, without labels. Included code has none: in the original, there's only the line that includes it.</summary>
   internal CodeBlock WithoutLabels(CodeBlock block) => block is IncludedCodeBlock || Rendered == _original ? block : (CodeBlock)_original.Blocks[Rendered.NumberOf(block)];
}
