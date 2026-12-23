using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>Writes blank lines between blocks and those beside them, where there are none.</summary>
///<remarks>Between a heading and the line after it, or before a list, markdown needs no blank line. But with nothing written on it, a line there is shown only with one between it and the block beside it.</remarks>
class BlankLinesBeside
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _first;
   readonly RenderedBlock _last;

   ///<param name="rendered">What the blocks are in.</param>
   ///<param name="first">The first of the blocks to write blank lines before and after.</param>
   ///<param name="last">The last of them.</param>
   internal BlankLinesBeside(RenderedMarkdown rendered, RenderedBlock first, RenderedBlock last)
   {
      _rendered = rendered;
      _first = first;
      _last = last;
   }

   ///<summary>The ways to put <paramref name="markdown"/> in place of <paramref name="range"/>, which is in the blocks, and ends where they do for a blank line after it: with as few blank lines as can be first, and the caret after <paramref name="markdown"/>.</summary>
   internal IEnumerable<SourceChange> WaysToReplace(SourceRange range, string markdown)
   {
      foreach(var (before, after) in new[] { (false, false), (false, true), (true, false), (true, true) })
         if((!before || PreviousOnTheLineBefore is not null) && (!after || _rendered.IsFollowedByABlockOnTheNextLine(_last)))
            yield return Replace(range, markdown, before ? PreviousOnTheLineBefore : null, after ? new LineBreaksInside(_rendered, _last.Containers).BlankLine : "");
   }

   RenderedBlock? PreviousOnTheLineBefore => _rendered.BlockBefore(_first) is {} previous && _rendered.IsFollowedByABlockOnTheNextLine(previous) ? previous : null;

   ///<param name="range">What is replaced.</param>
   ///<param name="markdown">What is written there.</param>
   ///<param name="previous">The block to write a blank line after. Null for none.</param>
   ///<param name="blankLineAfter">The blank line to write after <paramref name="markdown"/>. Empty for none.</param>
   SourceChange Replace(SourceRange range, string markdown, RenderedBlock? previous, string blankLineAfter)
   {
      var start = previous?.Source.End ?? range.Start;
      var blankLineBefore = previous is null ? "" : new LineBreaksInside(_rendered, _first.Containers.SharedWith(previous.Containers)).BlankLine;
      var upToTheCaret = blankLineBefore + _rendered.Source[start..range.Start] + markdown;

      return SourceChange.Replace(_rendered, range with { Start = start }, upToTheCaret + blankLineAfter).WithTheCaretAt(start + upToTheCaret.Length);
   }
}