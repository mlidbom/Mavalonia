using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Links;

///<summary>Markdown with what is displayed in place of the text of links: the literal labels that the application gives, and the links that it draws.</summary>
sealed partial class LinksInPlace
{
   readonly RenderedMarkdown _original;
   readonly IReadOnlyList<LinkInPlace> _links;
   readonly ReplacedRanges _replaced;

   ///<param name="original">The markdown.</param>
   ///<param name="linksOfTheApplication">Those that may have labels.</param>
   ///<param name="drawnLinks">The <see cref="Link.Target"/> of each link of the markdown that the application draws.</param>
   internal LinksInPlace(RenderedMarkdown original, IReadOnlyList<TextLink> linksOfTheApplication, ImmutableHashSet<string> drawnLinks)
   {
      _original = original;
      _links = FindLinks(original, LinkLabels.FindIn(original, linksOfTheApplication), drawnLinks);
      _replaced = new ReplacedRanges(_links.Select(it => (it.Range, it.Text.Length)));
   }

   ///<summary>A label over a link that is drawn is what that is copied as: only the whole of such a link can have one.</summary>
   static IReadOnlyList<LinkInPlace> FindLinks(RenderedMarkdown original, IReadOnlyList<TextLink> labels, ImmutableHashSet<string> drawnLinks)
   {
      var links = labels.ToDictionary(it => it.Range, it => new LinkInPlace(it.Range, it.Label!, Drawn: null));
      foreach(var (range, drawn) in FindDrawn())
         links[range] = links.TryGetValue(range, out var labelled) ? labelled with { Drawn = drawn } : new LinkInPlace(range, original.PlainText.Value.Substring(range.Start, range.Length), drawn);

      return [..links.Values.OrderBy(it => it.Range.Start)];

      IEnumerable<(PlainTextRange Range, DrawableLink Link)> FindDrawn()
      {
         if(drawnLinks.IsEmpty) return [];

         var drawn = original.Objects.OfType<DrawableLink>().Where(it => drawnLinks.Contains(it.Address));
         return original.PlainText.Links.Join(drawn, it => it.Link, it => it.Link, (written, it) => (written.Range, it));
      }
   }

   ///<summary>Whether they are the same as <paramref name="other"/>, over the same ranges of the same markdown, so that <see cref="Applied"/> of each shows the same.</summary>
   internal bool AreTheSameAs(LinksInPlace other) => other._original == _original && _links.SequenceEqual(other._links);

   ///<summary>The range on screen. Any part of a replaced range covers what stands for it.</summary>
   internal PlainTextRange Displayed(PlainTextRange range) => _replaced.Displayed(range);

   ///<summary>A reading copy of the markdown with the links applied before layout, or the markdown itself when there are none. Each character of one selects the original source range.</summary>
   ///<remarks>It's read from the markdown anew, so it's made once, when it's first needed.</remarks>
   internal RenderedMarkdown Applied => field ??= _links.Count > 0 ? WithTheLinks() : _original;

   RenderedMarkdown WithTheLinks()
   {
      var copy = RenderedMarkdown.Of(_original.Source, _original.Dialect);
      var start = 0;
      var links = new Queue<LinkInPlace>(_links);
      foreach(var block in copy.Blocks)
      {
         var end = start + block.Text.Length;
         if(links.TryPeek(out var next) && next.Range.Start < end) PutLinksIn(block, start, end, links);
         start = end + 1;
      }
      return copy;
   }

   void PutLinksIn(RenderedBlock block, int start, int end, Queue<LinkInPlace> links)
   {
      var original = block.Text;
      var chars = new List<RenderedChar>();
      var read = 0;
      while(links.TryPeek(out var link) && link.Range.Start < end)
      {
         links.Dequeue();
         var from = link.Range.Start - start;
         var until = link.Range.End - start;
         while(read < from) chars.Add(original.Chars[read++]);
         var first = original.Chars[from];
         var source = new SourceRange(first.Source.Start, original.Chars[until - 1].Source.End);
         chars.AddRange(link.Text.Select(it => new RenderedChar(it, source, first.Formatting with { InlineObject = link.Drawn })));
         read = until;
      }
      while(read < original.Length) chars.Add(original.Chars[read++]);
      var shownStart = _replaced.Displayed(start, atEnd: false);
      var markup = original.Markups.Select(it => it with { FirstIndex = _replaced.Displayed(start + it.FirstIndex, atEnd: false) - shownStart,
                                                           EndIndex = _replaced.Displayed(start + it.EndIndex, atEnd: true) - shownStart });
      block.Text = new RenderedText(chars, [..markup], original.Source, original.Objects);
   }
}
