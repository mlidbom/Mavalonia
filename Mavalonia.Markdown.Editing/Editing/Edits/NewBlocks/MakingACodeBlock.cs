using System.Text.RegularExpressions;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Writing;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Makes a <see cref="CodeBlock"/> where a fence is typed at the start of a line of a paragraph. The text after it, up to the end of the paragraph, becomes its code.</summary>
///<remarks>
/// To markdown, what follows a fence on its line is the language of the code, and isn't shown, and all that is on the lines after it is code, up to another fence.<br/>
/// So the text after a fence goes on lines of its own, and the fence that ends the code comes with it.
///</remarks>
partial class MakingACodeBlock
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _first;
   readonly RenderedBlock _last;

   ///<summary>The text of the paragraph on the lines before the fence.</summary>
   readonly FormattedText _textBefore;
   readonly string _code;
   readonly int _endOfSource;

   MakingACodeBlock(RenderedRange replaced)
   {
      _rendered = replaced.Rendered;
      (_first, _last) = (replaced.Start.Block, replaced.End.Block);

      var linesBefore = FormattedText.Of(_rendered, _first)[..replaced.Start.StartOfItsLine.Index];
      _textBefore = linesBefore[..linesBefore.LengthWithoutLineBreaksAtItsEnd];
      _code = TextAfter(replaced).TrimEnd('\n');
      _endOfSource = _last.Text.EndOfSourceUpTo(replaced.End.Index + _code.Length);
   }

   ///<summary>Null when <paramref name="typed"/> doesn't complete a fence that is all there is before it on its line of a paragraph.</summary>
   internal static MakingACodeBlock? ByTyping(string typed, InsertionTarget target) =>
      target.Block is Paragraph && Fence().IsMatch(target.TextBeforeItOnItsLine + typed) && !HasABacktickAfterItOnItsLine(target.Replaced) ? new MakingACodeBlock(target.Replaced) : null;

   ///<summary>With backticks after them on their line, those that are typed may be the start of code in a line of text.</summary>
   static bool HasABacktickAfterItOnItsLine(RenderedRange replaced) => TextAfter(replaced).Split('\n')[0].Contains('`', StringComparison.Ordinal);

   static string TextAfter(RenderedRange replaced) => replaced.End.Block.Text.Value[replaced.End.Index..];

   internal SourceChange Change()
   {
      var changes = Changes().ToList();
      var change = changes.FirstOrDefault(it => it.After.Text == TextAfterwards) ?? changes[^1];
      return change.WithTheCaretAt(PositionByNumbers.AtTheStartOf(_rendered.NumberOf(_first) + (IsTheFirstLine ? 0 : 1)));
   }

   bool IsTheFirstLine => _textBefore.Length == 0;

   ///<summary>The ways to write it, the one that changes least first. Markup that goes on from the lines before into the code has to be written anew.</summary>
   IEnumerable<SourceChange> Changes()
   {
      var lineBreaks = new LineBreaksInside(_rendered, _first.Containers);
      var lines = MarkdownOfCode.Lines(_code);
      var code = (IsTheFirstLine ? "" : lineBreaks.NewLine) + lines[0] + lineBreaks.NewLine + lineBreaks.Between(lines.Skip(1)); // The first line of the code is where text is typed next, also when it's empty.

      yield return Replace(from: _first.Text.EndOfSourceUpTo(_textBefore.Length), code);
      foreach(var textBefore in InlineMarkdownWriter.WaysToWrite(_textBefore)) yield return Replace(from: _first.Text.Source.Start, textBefore + code);

      SourceChange Replace(int from, string by) => SourceChange.Replace(_rendered, new SourceRange(from, _endOfSource), by);
   }

   ///<summary>All the text that is to be shown afterwards. Markup that is split without being written anew is shown as text.</summary>
   string TextAfterwards =>
      RenderedMarkdown.TextOf(_rendered.Blocks.Take(_rendered.NumberOf(_first))) + _textBefore.Value + _code + RenderedMarkdown.TextOf(_rendered.Blocks.Skip(_rendered.NumberOf(_last) + 1));

   [GeneratedRegex("^(`{3,}|~{3,})$")]
   private static partial Regex Fence();
}