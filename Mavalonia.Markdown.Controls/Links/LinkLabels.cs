using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Links;

///<summary>Finds which of the links of the application have a <see cref="TextLink.Label"/> that can be displayed in place of the text that they're over.</summary>
static class LinkLabels
{
   ///<summary>The links whose label is displayed, in the order of the text. None overlaps another.</summary>
   ///<param name="original">The markdown.</param>
   ///<param name="links">All links of the application.</param>
   internal static IReadOnlyList<TextLink> FindIn(RenderedMarkdown original, IReadOnlyList<TextLink> links)
   {
      return
      [
         ..links.Where(it => !string.IsNullOrEmpty(it.Label) && !IsOverlapped(it) && CanBeLabelled(it.Range))
                .Distinct()
                .OrderBy(it => it.Range.Start)
      ];

      bool IsOverlapped(TextLink link) => links.Any(other => other != link && Overlap(link.Range, other.Range));

      bool CanBeLabelled(PlainTextRange range) =>
         CharsWithinOneBlock(range) is {} chars
      && chars.All(it => it.Formatting.Image is null)
      && (chars.All(it => it.Formatting.Link is null) || IsTheWholeTextOfALinkWrittenInTheMarkdown(range))
      && !IsOfVisualizableCode(range);

      IReadOnlyList<RenderedChar>? CharsWithinOneBlock(PlainTextRange range) =>
         range.Length > 0 && original.PlainText.PartsOf(range).FirstOrDefault() is { Block: {} block } part && part.End - part.Start == range.Length
            ? [..block.Text.Chars.Skip(part.Start).Take(range.Length)]
            : null;

      bool IsTheWholeTextOfALinkWrittenInTheMarkdown(PlainTextRange range) => original.PlainText.Links.Any(it => it.Range == range);

      bool IsOfVisualizableCode(PlainTextRange range) => original.PlainText.PartsOf(range).Any(it => it.Block is CodeBlock { CanBeVisualized: true }); // A label in what describes a diagram or a diff would make it another one.

      static bool Overlap(PlainTextRange first, PlainTextRange second) => first.Start < second.End && second.Start < first.End;
   }
}
