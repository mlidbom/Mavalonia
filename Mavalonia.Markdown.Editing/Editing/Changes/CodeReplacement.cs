using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>Replaces a part of the code in a block with other code.</summary>
///<remarks>
/// A blank line of code in a list item usually lacks the indentation that it must have once there is code on it.<br/>
/// A line of code that is a fence would end the block there, and what follows it would be text or other code. The fences of the block are longer than that then, as <see cref="Mavalonia.Markdown.Writing.MarkdownOfCode"/> writes them.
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
      var inserted = new SourceRange(change.Caret - _code.Length, change.Caret);
      return EndsTheBlockEarlier(change) ? WithLongerFences(change, inserted) : change.WithInserted(inserted);
   }

   FencesOfCode Fences => field ??= new FencesOfCode(_rendered, _block);

   ///<summary>Whether <paramref name="change"/> makes a line of the code the fence that ends the block, though there is one after the code. Code that has none, all the way to the end of the text, may well be to end there.</summary>
   bool EndsTheBlockEarlier(SourceChange change) =>
      Fences.Closing is {} closing
   && Fences.MayBeEndedBy(RangeOfTheCode(closing, change).In(change.After.Source))
   && change.After.Blocks.OfType<CodeBlock>().FirstOrDefault(it => it.Source.Start == _block.Source.Start)?.Source.End != EndAfter(_block.Source.End, change);

   SourceChange WithLongerFences(SourceChange change, SourceRange inserted)
   {
      var closing = Fences.Closing!.Value;
      var code = RangeOfTheCode(closing, change);
      var fence = Fences.GetLongerThanAnyIn(code.In(change.After.Source));
      var withLongerFences = SourceChange.Replace(change.After, new SourceRange(Fences.Opening.Start, EndAfter(closing.End, change)), [fence, code, fence]);
      var moved = fence.Length - Fences.Opening.Length;
      return change.FollowedBy(withLongerFences).WithInserted(new SourceRange(inserted.Start + moved, inserted.End + moved));
   }

   ///<summary>What is between the fences after <paramref name="change"/>, with the rest of the line that the first is on.</summary>
   SourceRange RangeOfTheCode(SourceRange closing, SourceChange change) => new(Fences.Opening.End, EndAfter(closing.Start, change));

   ///<summary>Where <paramref name="offset"/>, which is after all of the code, is after <paramref name="change"/>.</summary>
   static int EndAfter(int offset, SourceChange change) => offset + change.Replacement.Length - change.Replaced.Length;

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
