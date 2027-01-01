using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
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
      CodeBlock code => _target.InsertCode(code, InTheLinesOfTheBlock(markdown)),
      TableCell => OfTextThatMayBeReadOtherwiseThere(OnOneLine(markdown).Replace("|", @"\|", StringComparison.Ordinal)) ?? new Typing(_target, _target.Formatting).Of(OnOneLine(markdown)),
      _ when IsTextOfOneParagraph(markdown) => OfTextThatMayBeReadOtherwiseThere(markdown) ?? OfTextThatMayEndInALineBreak(markdown),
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

   SourceChange OfTextInACell(string markdown) => OfTextThatMayBeReadOtherwiseThere(markdown) ?? _target.Insert(markdown);

   ///<summary>What <paramref name="markdown"/> shows by itself, verified to be shown there. Null when it's read there as it is by itself, or shows something else than text.</summary>
   SourceChange? OfTextThatMayBeReadOtherwiseThere(string markdown) => MayBeReadOtherwiseThere(markdown) ? OfWhatIsShownBy(markdown) : null;

   ///<summary>
   /// Whether what is there may make something else of <paramref name="markdown"/> than it is by itself.<br/>
   /// What is a <see cref="PathOnWindows"/> by itself may be none where it's pasted, such as right after a word, and an escape that is pasted into a path is none there.<br/>
   /// Where bold or the like starts or ends, a letter may make text of the asterisks, as in <c>x**(a)**</c>. Beside an object, a backslash may escape that, and letters may keep markup around it from being any, such as the asterisks of <c>**![a](b)**</c>. An exclamation mark would make an image of a link that is pasted after it.
   ///</summary>
   bool MayBeReadOtherwiseThere(string markdown) =>
      _target.Replaced.TouchesATokenWithAPath || PathOnWindows.In(markdown).Any() || _target.IsInAPathWith(markdown) || _target.IsBesideDelimitersOfAFormat || _target.IsBesideAnObject || _target.MakesAnImageOf(markdown);

   ///<summary>After a line break that is pasted, there may be nothing left on the line that the caret is on, so that the line isn't shown. Then it's written so that it is.</summary>
   SourceChange OfTextThatMayEndInALineBreak(string markdown)
   {
      var insertion = _target.Insert(InTheLinesOfTheBlock(markdown));
      if(insertion.PutsTheCaretOnALineThatIsShown) return insertion;

      return Block is Paragraph && OfWhatIsShownBy(markdown) is { PutsTheCaretOnALineThatIsShown: true } withTheLineShown ? withTheLineShown : OfTextBeforeANewBlock(markdown.TrimEnd());
   }

   ///<summary>Where a line break would not be shown, such as at the end of a heading, it starts a new block, as when a person breaks the line there: see <see cref="BreakingTheLine"/>.</summary>
   SourceChange OfTextBeforeANewBlock(string markdown)
   {
      var insertion = _target.Insert(InTheLinesOfTheBlock(markdown));
      return insertion.FollowedBy(new StartingANewBlock(new Caret(insertion.After, insertion.Caret)).Change());
   }

   ///<summary>Null when <paramref name="markdown"/> shows something else than text by itself.</summary>
   SourceChange? OfWhatIsShownBy(string markdown) =>
      FormattedText.ShownBy(markdown.ReplaceLineEndings("\n"), inACell: Block is TableCell, _target.Rendered.Dialect.OfAPart) is {} shown ? _target.InsertText(InTheLinesOfTheBlock(shown.Inside(_target.Formatting)), InTheLinesOfTheBlock(markdown)) : null;

   static bool IsTextOfOneParagraph(string markdown) => RenderedMarkdown.Of(markdown).Blocks is [Paragraph { Containers.Count: 0 }];

   static string OnOneLine(string markdown) => string.Join(' ', markdown.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries));

   ///<summary>With the prefix that each line must have to be in the block.</summary>
   string InTheLinesOfTheBlock(string markdown) => LineBreaks.Between(markdown.ReplaceLineEndings("\n").Split('\n'));
   FormattedText InTheLinesOfTheBlock(FormattedText text) => text.WithItsLinesInside(_target.Rendered, Block.Containers);
}
