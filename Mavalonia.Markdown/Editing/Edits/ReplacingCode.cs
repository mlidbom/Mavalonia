using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Puts other code in place of all the code in a block.</summary>
class ReplacingCode
{
   readonly RenderedMarkdown _rendered;
   readonly CodeBlock _block;
   readonly string _code;

   ///<param name="rendered">What the block is in.</param>
   ///<param name="block">The block, which may be shown as a diagram.</param>
   ///<param name="code">The code to put there, whose lines end with a line feed alone.</param>
   internal ReplacingCode(RenderedMarkdown rendered, CodeBlock block, string code)
   {
      _rendered = rendered;
      _block = block;
      _code = code;
      Change = BetweenTheFences() is var change && IsShownAsTheCode(change) ? change : WithOtherFences();
   }

   internal SourceChange Change { get; }

   SourceChange BetweenTheFences() => new CodeReplacement(_rendered, _block is DiagramBlock diagram ? diagram.Code : _block, _block.Text.Source, InTheLinesOfTheBlock(_code.Split('\n'))).Change();

   bool IsShownAsTheCode(SourceChange change) => change.After.Blocks.Count == _rendered.Blocks.Count && BlockAfter(change) is CodeBlock after && after.Text.Value == _code;

   ///<summary>For code with a line that would be the fence that ends the block: the fences are longer than any in it.</summary>
   SourceChange WithOtherFences() => SourceChange.Replace(_rendered, _block.Source, InTheLinesOfTheBlock(MarkdownOfCode.Lines(_code, WhatTheFenceSays)));

   ///<summary>The language, and what follows it, as in <c>mermaid title="x"</c>.</summary>
   string WhatTheFenceSays => _block.EndOfTheOpeningFence is {} endOfTheFence ? _rendered.Source[endOfTheFence.._rendered.Source.EndOfLineAt(endOfTheFence)] : _block.Language;

   ///<summary>Each line is indented as the fence is: that many spaces at its start aren't read as code.</summary>
   string InTheLinesOfTheBlock(IEnumerable<string> lines)
   {
      var indentation = _rendered.Source[_rendered.StartOfTheIndentationOf(_block).._block.Source.Start];
      return new LineBreaksInside(_rendered, _block.Containers).Between(lines.Select((line, number) => number == 0 || line.Length == 0 ? line : indentation + line));
   }

   RenderedBlock BlockAfter(SourceChange change) => change.After.Blocks[_rendered.NumberOf(_block)];

   ///<summary>Where <paramref name="selection"/> is after the change. An end of it that is in the code is at the start of that, and one that is after the code stays there.</summary>
   internal TextSelection Move(TextSelection selection)
   {
      var (before, after) = (_block.Text.Source, BlockAfter(Change).Text.Source);
      return new TextSelection(MoveOffset(selection.Anchor), MoveOffset(selection.Caret));

      int MoveOffset(int offset) => !before.Touches(offset) ? Change.Move(offset) : offset == before.End ? after.End : after.Start;
   }
}
