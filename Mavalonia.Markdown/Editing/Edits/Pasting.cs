using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Pastes markdown, or text that isn't markdown.</summary>
class Pasting
{
   readonly InsertionTarget _target;

   ///<param name="target">Where it goes.</param>
   internal Pasting(InsertionTarget target) => _target = target;

   RenderedBlock Block => _target.Block;
   LineBreaksInside LineBreaks => new(_target.Rendered, Block.Containers);

   internal SourceChange Of(string markdown) => Block switch
   {
      CodeBlock => new Typing(_target, _target.Formatting).Of(InTheLinesOfTheBlock(markdown)),
      TableCell => new Typing(_target, _target.Formatting).Of(OnOneLine(markdown)),
      _ when MakesOrTouchesAPath(markdown) && IsNothingButTextOnOneLine(markdown) => _target.InsertText(FormattedText.Typed(markdown, _target.Formatting)),
      _ when IsTextOfOneParagraph(markdown) => _target.Insert(InTheLinesOfTheBlock(markdown)),
      _ => _target.InsertBlocks(markdown)
   };

   ///<summary>Pastes text that isn't markdown, so that it shows as it is: what would be markup in it is escaped, as little as possible. In code, nothing is.</summary>
   internal SourceChange OfText(string text) => Block switch
   {
      CodeBlock => Of(text),
      TableCell => OfTextWrittenAs(MarkdownOfText.InACell(FormattedText.Typed(OnOneLine(text), TextFormatting.None)), OnOneLine(text)),
      _ when MarkdownOfText.OfLines(text) is var markdown && IsTextOfOneParagraph(markdown) => OfTextWrittenAs(InTheLinesOfTheBlock(markdown), text.ReplaceLineEndings("\n")),
      _ => Of(MarkdownOfText.OfLines(text))
   };

   ///<summary>What is a <see cref="PathOnWindows"/> by itself may be none where it's pasted, such as right after a word.</summary>
   SourceChange OfTextWrittenAs(string markdown, string text) => MakesOrTouchesAPath(text) ? _target.InsertText(InTheLinesOfTheBlock(FormattedText.Typed(text, _target.Formatting)), markdown) : _target.Insert(markdown);

   bool MakesOrTouchesAPath(string text) => _target.Replaced.TouchesATokenWithAPath || PathOnWindows.In(text).Any();

   static bool IsNothingButTextOnOneLine(string markdown) => RenderedMarkdown.Of(markdown).Blocks is [Paragraph { Containers.Count: 0, Text: { IsEmpty: false } text }] && text.Value == markdown && !markdown.Contains('\n', StringComparison.Ordinal);

   static bool IsTextOfOneParagraph(string markdown) => RenderedMarkdown.Of(markdown).Blocks is [Paragraph { Containers.Count: 0 }];

   static string OnOneLine(string markdown) => string.Join(' ', markdown.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries));

   ///<summary>With the prefix that each line must have to be in the block.</summary>
   string InTheLinesOfTheBlock(string markdown) => LineBreaks.Between(markdown.ReplaceLineEndings("\n").Split('\n'));
   FormattedText InTheLinesOfTheBlock(FormattedText text) => text.Select(it => it.IsLineBreak ? it with { Markdown = LineBreaks.NewLine } : it);
}
