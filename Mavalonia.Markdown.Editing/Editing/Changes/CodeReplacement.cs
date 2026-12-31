using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>Replaces a part of the code in a block with other code.</summary>
///<remarks>
/// A blank line of code in a list item usually lacks the indentation that it must have once there is code on it.
/// </remarks>
class CodeReplacement
{
   readonly RenderedMarkdown _rendered;
   readonly CodeBlock _block;
   readonly SourceRange _replaced;
   readonly string _code;

   internal CodeReplacement(RenderedMarkdown rendered, CodeBlock block, SourceRange replaced, string code)
   {
      _rendered = rendered;
      _block = block;
      _replaced = replaced;
      _code = code;
   }

   internal SourceChange Change()
   {
      var change = ChangeOfTheSource();
      return change.WithInserted(new SourceRange(change.Caret - _code.Length, change.Caret));
   }

   //bug: Code with a line that is a fence, such as markdown with a code block in it that is pasted into code, ends the block there, and what follows it becomes text or other code.
   //   The fences of the block have to be longer than any in its code, as MarkdownOfCode writes them.
   SourceChange ChangeOfTheSource()
   {
      if(!IsThereCodeOnTheLineAfterwards) return SourceChange.Remove(_rendered, _replaced);
      if(_block.HasNoLine) return SourceChange.Replace(_rendered, _replaced, new LineBreaksInside(_rendered, _block.Containers).NewLine + _code);

      return IsThePrefixOfTheLineMissing
                ? SourceChange.Replace(_rendered, _replaced with { Start = StartOfLine }, Prefix + _code)
                : SourceChange.Replace(_rendered, _replaced, _code);
   }

   string Prefix => _block.Containers.PrefixOfTheirLines;
   int StartOfLine => _rendered.Source.StartOfLineAt(_replaced.Start);

   bool IsThereCodeOnTheLineAfterwards => _code.Length > 0 || _replaced.End < _rendered.Source.EndOfLineAt(_replaced.End);

   bool IsThePrefixOfTheLineMissing => _replaced.Start - StartOfLine < Prefix.Length && _rendered.Source.AsSpan(StartOfLine.._replaced.Start).IsWhiteSpaceWithoutLineBreak();
}
