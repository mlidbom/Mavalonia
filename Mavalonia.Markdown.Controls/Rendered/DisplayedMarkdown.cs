using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Markdown as a <see cref="MarkdownView"/> displays it: with the labels of links in place of the text that they're over, and then with the code that lines include in place of those lines.</summary>
sealed class DisplayedMarkdown
{
   readonly RenderedMarkdown _original;

   ///<summary>Null when no link has a label.</summary>
   readonly LinkLabels? _labels;

   readonly IncludedCodeInPlace _includedCode;

   DisplayedMarkdown(RenderedMarkdown original, LinkLabels? labels, IncludedCodeInPlace includedCode)
   {
      _original = original;
      _labels = labels;
      _includedCode = includedCode;
   }

   ///<summary>What is displayed of <paramref name="original"/> when nothing is in place of any of its text.</summary>
   internal static DisplayedMarkdown Of(RenderedMarkdown original) => new(original, labels: null, new IncludedCodeInPlace(original, _ => null));

   ///<summary>What is displayed of <paramref name="original"/>, with the labels of <paramref name="links"/>, and the code that <paramref name="codeOf"/> knows.</summary>
   ///<remarks>What is the same as in this is kept: text with other labels is read from the markdown anew, and all that is another <see cref="Rendered"/> is laid out anew.</remarks>
   internal DisplayedMarkdown FollowedBy(RenderedMarkdown original, IReadOnlyList<TextLink> links, Func<CodeInclusion, IncludedCode?> codeOf)
   {
      var labels = links.Any(it => !string.IsNullOrEmpty(it.Label)) ? new LinkLabels(original, links) : null;
      if(labels is not null && labels.AreTheSameAs(_labels)) labels = _labels;

      var labelled = labels?.Applied ?? original;
      return new DisplayedMarkdown(original, labels, _includedCode.IsOf(labelled, codeOf) ? _includedCode : new IncludedCodeInPlace(labelled, codeOf));
   }

   internal RenderedMarkdown Rendered => _includedCode.Applied;

   ///<summary>The parts of the blocks that show <paramref name="range"/> of the original's <see cref="RenderedMarkdown.PlainText"/>, or what is displayed in place of it.</summary>
   internal IEnumerable<PartOfABlock> PartsOf(PlainTextRange range) => Rendered.PlainText.PartsOf(_includedCode.Displayed(_labels?.Displayed(range) ?? range));

   ///<summary>As <see cref="PartsOf"/>, but without code that is in place of the line that includes it: what is over a part of that line is over nothing that is seen.</summary>
   internal IEnumerable<PartOfABlock> PartsSeenOf(PlainTextRange range) => PartsOf(range).Where(it => it.Block is not IncludedCodeBlock);

   ///<summary><paramref name="block"/> as it is in the original, without labels. Included code has none: in the original, there's only the line that includes it.</summary>
   internal CodeBlock WithoutLabels(CodeBlock block) => block is IncludedCodeBlock || Rendered == _original ? block : (CodeBlock)_original.Blocks[Rendered.NumberOf(block)];
}
