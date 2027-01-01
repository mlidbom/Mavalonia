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

   ///<param name="rendered">What the block is in.</param>
   ///<param name="block">The block, which may be shown as a diagram.</param>
   ///<param name="code">The code to put there, whose lines end with a line feed alone.</param>
   internal ReplacingCode(RenderedMarkdown rendered, CodeBlock block, string code)
   {
      _rendered = rendered;
      _block = block;
      Change = PartOfADocument.WorkOut(rendered, block, block, part => Replace(part.Rendered, (CodeBlock)part.BlockWithNumber(rendered.NumberOf(block)), code));
   }

   static SourceChange Replace(RenderedMarkdown rendered, CodeBlock block, string code) =>
      new CodeReplacement(rendered, block is VisualizedCodeBlock visualization ? visualization.Code : block, block.Text.Source, InTheLinesOf(block, rendered, code.Split('\n'))).Change();

   internal SourceChange Change { get; }

   ///<summary>Each line is indented as the fence is: that many spaces at its start aren't read as code.</summary>
   static string InTheLinesOf(CodeBlock block, RenderedMarkdown rendered, IEnumerable<string> lines)
   {
      var indentation = rendered.Source[rendered.StartOfTheIndentationOf(block)..block.Source.Start];
      return new LineBreaksInside(rendered, block.Containers).Between(lines.Select((line, number) => number == 0 || line.Length == 0 ? line : indentation + line));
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
