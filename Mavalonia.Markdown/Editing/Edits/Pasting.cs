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
      TableCell => OfTextWithOrBesideAPath(OnOneLine(markdown).Replace("|", @"\|", StringComparison.Ordinal)) ?? new Typing(_target, _target.Formatting).Of(OnOneLine(markdown)),
      _ when IsTextOfOneParagraph(markdown) => OfTextWithOrBesideAPath(markdown) ?? _target.Insert(InTheLinesOfTheBlock(markdown)),
      _ => _target.InsertBlocks(markdown)
   };

   ///<summary>Pastes text that isn't markdown, so that it shows as it is: what would be markup in it is escaped, as little as possible. In code, nothing is.</summary>
   internal SourceChange OfText(string text) => Block switch
   {
      CodeBlock => Of(text),
      TableCell => OfTextInACell(MarkdownOfText.InACell(FormattedText.Typed(OnOneLine(text), TextFormatting.None))),
      _ => WithoutANewTask(Of(MarkdownOfText.OfLines(text)))
   };

   ///<summary>What looks like the box of a task is one only at the start of a list item, so only there is it escaped.</summary>
   SourceChange WithoutANewTask(SourceChange change) =>
      Block is not TaskParagraph && change.After.Blocks.ElementAtOrDefault(_target.Rendered.NumberOf(Block)) is TaskParagraph task
         ? change.FollowedBy(SourceChange.Insert(change.After, task.Source.Start, @"\").WithTheCaretAt(change.Caret + 1))
         : change;

   SourceChange OfTextInACell(string markdown) => OfTextWithOrBesideAPath(markdown) ?? _target.Insert(markdown);

   ///<summary>
   /// What is a <see cref="PathOnWindows"/> by itself may be none where it's pasted, such as right after a word, and an escape that is pasted into a path is none there. So what it shows by itself is verified to be shown.<br/>
   /// Null when there is no path in it or beside it, so that it's read as it is by itself.
   ///</summary>
   SourceChange? OfTextWithOrBesideAPath(string markdown)
   {
      if(!_target.Replaced.TouchesATokenWithAPath && !PathOnWindows.In(markdown).Any()) return null;

      return FormattedText.ShownBy(markdown, inACell: Block is TableCell) is {} shown ? _target.InsertText(InTheLinesOfTheBlock(shown.Inside(_target.Formatting)), InTheLinesOfTheBlock(markdown)) : null;
   }

   static bool IsTextOfOneParagraph(string markdown) => RenderedMarkdown.Of(markdown).Blocks is [Paragraph { Containers.Count: 0 }];

   static string OnOneLine(string markdown) => string.Join(' ', markdown.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries));

   ///<summary>With the prefix that each line must have to be in the block.</summary>
   string InTheLinesOfTheBlock(string markdown) => LineBreaks.Between(markdown.ReplaceLineEndings("\n").Split('\n'));
   FormattedText InTheLinesOfTheBlock(FormattedText text) => text.Select(it => it.IsLineBreak ? it with { Markdown = it.Markdown.TrimEnd('\r', '\n') + LineBreaks.NewLine } : it);
}
