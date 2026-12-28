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
   internal ReplacingCode(RenderedMarkdown rendered, CodeBlock block)
   {
      _rendered = rendered;
      _block = block;
   }

   ///<param name="code">The code, whose lines end with a line feed alone.</param>
   internal SourceChange ChangeTo(string code)
   {
      var betweenTheFences = new CodeReplacement(_rendered, _block is DiagramBlock diagram ? diagram.Code : _block, _block.Text.Source, InTheLinesOfTheBlock(code.Split('\n'))).Change();
      return IsShownAsTheCodeOfTheBlock(betweenTheFences) ? betweenTheFences : WithOtherFencesAround(code);

      bool IsShownAsTheCodeOfTheBlock(SourceChange change) =>
         change.After.Blocks.Count == _rendered.Blocks.Count && change.After.Blocks[_rendered.NumberOf(_block)] is CodeBlock after && after.Text.Value == code;
   }

   ///<summary>For code with a line that would be the fence that ends the block: the fences are longer than any in it.</summary>
   SourceChange WithOtherFencesAround(string code) => SourceChange.Replace(_rendered, _block.Source, InTheLinesOfTheBlock(MarkdownOfCode.Lines(code, _block.Language)));

   string InTheLinesOfTheBlock(IEnumerable<string> lines) => new LineBreaksInside(_rendered, _block.Containers).Between(lines);
}
