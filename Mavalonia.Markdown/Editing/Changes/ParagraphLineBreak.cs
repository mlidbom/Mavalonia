using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>A line break that is shown in a paragraph. It's a hard one in standard markdown when a backslash is before it. A bare one is a soft one, which many viewers show as a space.</summary>
partial class ParagraphLineBreak
{
   const char Backslash = '\\';

   readonly RenderedMarkdown _rendered;
   readonly Paragraph _paragraph;
   readonly int _index;

   ParagraphLineBreak(RenderedMarkdown rendered, Paragraph paragraph, int index)
   {
      _rendered = rendered;
      _paragraph = paragraph;
      _index = index;
      EndOfLine = rendered.Source.EndOfLineAt(Chars[index].Source.Start);
   }

   ///<summary>Null when no line break is shown for the end of the line at <paramref name="endOfLine"/>.</summary>
   internal static ParagraphLineBreak? Find(RenderedMarkdown rendered, int endOfLine)
   {
      if(rendered.PositionAt(endOfLine).Block is not Paragraph paragraph) return null;

      var index = paragraph.Text.Chars.BinarySearchForTheFirst(it => it.Source.End > endOfLine); // The chars are in the order of the markdown.
      return index < paragraph.Text.Length && paragraph.Text.Chars[index] is { IsLineBreak: true } lineBreak && lineBreak.Source.Contains(endOfLine) ? new ParagraphLineBreak(rendered, paragraph, index) : null;
   }

   ///<summary>The same line break in what is rendered <paramref name="after"/> a change of what follows it: the one in the same block with the same text before it. Null when there is none.</summary>
   internal ParagraphLineBreak? FindIn(RenderedMarkdown after) =>
      after.Blocks.ElementAtOrDefault(_rendered.NumberOf(_paragraph)) is Paragraph paragraph && paragraph.Text.Value.StartsWith(_paragraph.Text.Value[..(_index + 1)], StringComparison.Ordinal) ? new ParagraphLineBreak(after, paragraph, _index) : null;

   ///<summary>The ends of the lines that hard line breaks written with a backslash end, in the paragraphs that <paramref name="range"/> touches.</summary>
   internal static IReadOnlyList<int> FindEndsOfLinesWithBackslash(RenderedMarkdown rendered, SourceRange range) =>
   [
      ..rendered.Blocks.OfType<Paragraph>().Where(it => it.Text.Source.Start <= range.End && it.Text.Source.End >= range.Start)
                .SelectMany(it => it.Text.Chars).Where(it => it.IsLineBreak && rendered.Source[it.Source.Start] == Backslash).Select(it => it.Source.Start + 1)
   ];

   ///<summary>The line break that ends the line before the one that starts at <paramref name="offset"/>. Null when none is shown there.</summary>
   internal static ParagraphLineBreak? FindBefore(RenderedMarkdown rendered, int offset) =>
      rendered.PositionAt(offset) is { Block: Paragraph paragraph, Index: > 0 and var index } && paragraph.Text.Chars[index - 1].IsLineBreak ? new ParagraphLineBreak(rendered, paragraph, index - 1) : null;

   IReadOnlyList<RenderedChar> Chars => _paragraph.Text.Chars;

   ///<summary>The offset where the line that it ends has its last character, but for the backslash that makes a hard line break of it: where the line break itself starts.</summary>
   internal int EndOfLine { get; }

   internal bool HasBackslash => Chars[_index].Source.Start == EndOfLine - 1 && _rendered.Source[EndOfLine - 1] == Backslash;

   ///<summary>
   /// Whether a backslash before it makes a hard line break of it, here and in the viewers that read markdown as GitHub does. At the end of a paragraph, it's shown there.<br/>
   /// After a <see cref="PathOnWindows"/> or a URL, it would be a part of that. It would keep the first line of an alert from being one, and be shown in a line that is underlined to be a heading.
   ///</summary>
   ///<remarks>The line break of an empty line is one only with it: a blank line would end the paragraph.</remarks>
   internal bool CanHaveBackslash => _index < Chars.Count - 1 && (LineBefore.Length == 0 || !ChangesMeaningWithBackslash);

   bool ChangesMeaningWithBackslash => IsAfterAPath || UrlAtItsEnd().IsMatch(LineBefore) || TitleOfAnAlert().IsMatch(LineBefore) || UnderlineOfAHeading().IsMatch(LineAfter);

   ///<summary>Null when that would change what is shown.</summary>
   internal SourceChange? AddBackslash() =>
      SourceChange.Insert(_rendered, EndOfLine, @"\") is var change && change.After.Blocks.Count == _rendered.Blocks.Count && change.After.Blocks.Zip(_rendered.Blocks).All(it => it.First.LooksLike(it.Second)) ? change : null;

   internal SourceChange RemoveBackslash() => SourceChange.Remove(_rendered, new SourceRange(EndOfLine - 1, EndOfLine));

   bool IsAfterAPath => new PathsOnWindows(LineBefore).At(LineBefore.Length - 1) is not null;

   ///<summary>The text that ends with the line break, without what is code or the label of a link: a URL or path there ends before the markup does.</summary>
   string LineBefore => field ??= new string([..Chars.Take(_index).Reverse().TakeWhile(it => !it.IsLineBreak).Reverse().Select(it => it.Formatting.Link is null && !it.Formatting.Has(TextFormats.Code) ? it.Value : '`')]);

   string LineAfter => new([..Chars.Skip(_index + 1).TakeWhile(it => !it.IsLineBreak).Select(it => it.Value)]);

   [GeneratedRegex(@"(?<![\p{L}\p{N}])(https?://|ftp://|mailto:|www\.)\S*$", RegexOptions.IgnoreCase)]
   private static partial Regex UrlAtItsEnd();

   [GeneratedRegex(@"^\s*\[!\w+\]\s*$")]
   private static partial Regex TitleOfAnAlert();

   [GeneratedRegex(@"^\s*(=+|-+)\s*$")]
   private static partial Regex UnderlineOfAHeading();
}
