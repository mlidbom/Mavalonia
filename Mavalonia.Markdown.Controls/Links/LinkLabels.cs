using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Links;

///<summary>The literal labels displayed in place of ranges of the original plain text.</summary>
sealed class LinkLabels
{
   readonly RenderedMarkdown _original;
   readonly List<TextLink> _labels = [];

   internal LinkLabels(RenderedMarkdown original, IReadOnlyList<TextLink> links)
   {
      _original = original;
      var labelled = links.Where(it => !string.IsNullOrEmpty(it.Label)).OrderBy(it => it.Range.Start);
      foreach(var link in labelled)
      {
         if(IsOverlapped(link) || !CanBeLabelled(link.Range)) continue;
         if(_labels.Count == 0 || _labels[^1] != link) _labels.Add(link);
      }

      bool IsOverlapped(TextLink link) => links.Any(other => other != link && Overlap(link.Range, other.Range));

      bool CanBeLabelled(PlainTextRange range) =>
         CharsWithinOneBlock(range) is {} chars
      && chars.All(it => it.Formatting.Image is null)
      && (chars.All(it => it.Formatting.Link is null) || IsTheWholeTextOfALinkWrittenInTheMarkdown(range));

      IReadOnlyList<RenderedChar>? CharsWithinOneBlock(PlainTextRange range) =>
         range.Length > 0 && original.PlainText.PartsOf(range).FirstOrDefault() is { Block: {} block } part && part.End - part.Start == range.Length
            ? [..block.Text.Chars.Skip(part.Start).Take(range.Length)]
            : null;

      bool IsTheWholeTextOfALinkWrittenInTheMarkdown(PlainTextRange range) => original.PlainText.Links.Any(it => it.Range == range);

      static bool Overlap(PlainTextRange first, PlainTextRange second) => first.Start < second.End && second.Start < first.End;
   }

   internal bool HasLabels => _labels.Count > 0;

   ///<summary>Whether they are the same labels as <paramref name="other"/>, over the same ranges of the same markdown, so that <see cref="Applied"/> of each shows the same.</summary>
   internal bool AreTheSameAs(LinkLabels? other) => other is not null && other._original == _original && _labels.Select(LabelOver).SequenceEqual(other._labels.Select(LabelOver));

   static (PlainTextRange Range, string? Label) LabelOver(TextLink link) => (link.Range, link.Label);

   ///<summary>The range on screen. Any part of a replaced range covers the label that stands for it.</summary>
   internal PlainTextRange Displayed(PlainTextRange range)
   {
      var start = Position(range.Start, atEnd: false);
      return new PlainTextRange(start, range.Length == 0 ? 0 : Position(range.End, atEnd: true) - start);
   }

   int Position(int index, bool atEnd)
   {
      var difference = 0;
      foreach(var link in _labels)
      {
         if(index <= link.Range.Start) break;
         if(index < link.Range.End) return link.Range.Start + difference + (atEnd ? link.Label!.Length : 0);
         difference += link.Label!.Length - link.Range.Length;
      }
      return index + difference;
   }

   ///<summary>A reading copy of the markdown with the labels applied before layout, or the markdown itself when there are none. Each character of a label selects the original source range.</summary>
   ///<remarks>It's read from the markdown anew, so it's made once, when it's first needed.</remarks>
   internal RenderedMarkdown Applied => field ??= HasLabels ? WithTheLabels() : _original;

   RenderedMarkdown WithTheLabels()
   {
      var copy = RenderedMarkdown.Of(_original.Source, _original.Dialect);
      var start = 0;
      var labels = new Queue<TextLink>(_labels);
      foreach(var block in copy.Blocks)
      {
         var end = start + block.Text.Length;
         if(labels.TryPeek(out var next) && next.Range.Start < end) LabelBlock(block, start, end, labels);
         start = end + 1;
      }
      return copy;
   }

   void LabelBlock(RenderedBlock block, int start, int end, Queue<TextLink> labels)
   {
      var original = block.Text;
      var chars = new List<RenderedChar>();
      var read = 0;
      while(labels.TryPeek(out var link) && link.Range.Start < end)
      {
         labels.Dequeue();
         var from = link.Range.Start - start;
         var until = link.Range.End - start;
         while(read < from) chars.Add(original.Chars[read++]);
         var first = original.Chars[from];
         var source = new SourceRange(first.Source.Start, original.Chars[until - 1].Source.End);
         chars.AddRange(link.Label!.Select(it => new RenderedChar(it, source, first.Formatting)));
         read = until;
      }
      while(read < original.Length) chars.Add(original.Chars[read++]);
      var shownStart = Position(start, atEnd: false);
      var markup = original.Markups.Select(it => it with { FirstIndex = Position(start + it.FirstIndex, atEnd: false) - shownStart,
                                                           EndIndex = Position(start + it.EndIndex, atEnd: true) - shownStart });
      block.Text = new RenderedText(chars, [..markup], original.Source);
   }
}
