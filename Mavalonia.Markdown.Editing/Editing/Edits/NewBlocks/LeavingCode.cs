using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Goes from the last line of code, which is removed, to an empty paragraph after the code.</summary>
class LeavingCode
{
   readonly RenderedMarkdown _rendered;
   readonly CodeBlock _code;

   ///<param name="rendered">What the code is in.</param>
   ///<param name="code">The code, which has another line before the last.</param>
   internal LeavingCode(RenderedMarkdown rendered, CodeBlock code)
   {
      _rendered = rendered;
      _code = code;
   }

   ///<summary>For the third backtick on a last line that has nothing else, with which a person ends code who is used to writing markdown. The editor has written the fence that ends it already.</summary>
   ///<returns>Null when that isn't what <paramref name="typed"/> completes there.</returns>
   internal static LeavingCode? ByTyping(string typed, InsertionTarget target) =>
      target is { Block: CodeBlock code, Replaced: { IsEmpty: true, Start.IsAtTheEndOfItsBlock: true } }
   && code.Text.Value.Contains('\n', StringComparison.Ordinal)
   && target.TextBeforeItOnItsLine + typed is CodeBlock.Fence
   && !HasALongerFence(code, target.Rendered)
         ? new LeavingCode(target.Rendered, code)
         : null;

   ///<summary>Code with a longer fence has fences in it, as when it's markdown, and the one that is typed may be another.</summary>
   static bool HasALongerFence(CodeBlock code, RenderedMarkdown rendered) => new FencesOfCode(rendered, code).Opening.Length > CodeBlock.Fence.Length;

   internal SourceChange Change()
   {
      var endOfTheLineBefore = _code.Text.Chars[_code.Text.Value.LastIndexOf('\n', StringComparison.Ordinal)].Source.Start;
      return new GoingToAnEmptyParagraphAfter(_rendered, _code).AddAfterReplacing(new SourceRange(endOfTheLineBefore, _code.Source.End), by: EndOfTheBlock);
   }

   string EndOfTheBlock
   {
      get
      {
         var afterTheCode = _rendered.Source[_code.Text.Source.End.._code.Source.End];
         return string.IsNullOrWhiteSpace(afterTheCode) ? new LineBreaksInside(_rendered, _code.Containers).NewLine + CodeBlock.Fence : afterTheCode;
      }
   }
}
