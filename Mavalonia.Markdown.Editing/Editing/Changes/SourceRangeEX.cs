using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>What becomes of a <see cref="SourceRange"/> as the document that it's a part of is edited.</summary>
static class SourceRangeEX
{
   extension(SourceRange @this)
   {
      ///<summary>Whether <paramref name="replacement"/> changes the text of the range: inserts something inside it, or removes any of it. What is inserted at either end of it doesn't.</summary>
      internal bool IsChangedBy(OffsetChangeMapEntry replacement) => replacement.Offset < @this.End && replacement.Offset + replacement.RemovalLength > @this.Start;

      ///<summary>
      /// Where the text of the range is after <paramref name="replacement"/>: what is inserted inside it is part of it, and what is inserted at either end of it isn't.<br/>
      /// Empty when all of its text is removed.
      ///</summary>
      internal SourceRange MovedBy(OffsetChangeMapEntry replacement)
      {
         var (changed, inserted, removed) = (replacement.Offset, replacement.InsertionLength, replacement.RemovalLength);
         var start = @this.Start < changed ? @this.Start : @this.Start >= changed + removed ? @this.Start + inserted - removed : changed + inserted;
         var end = @this.End <= changed ? @this.End : @this.End >= changed + removed ? @this.End + inserted - removed : changed;
         return new SourceRange(start, Math.Max(start, end));
      }
   }
}
