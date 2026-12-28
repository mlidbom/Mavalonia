using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Rendering;

///<summary>A stretch of a markdown text: from <paramref name="Start"/> up to, and not including, <paramref name="End"/>.</summary>
public readonly record struct SourceRange(int Start, int End)
{
   internal static SourceRange EmptyAt(int offset) => new(offset, offset);

   public int Length => End - Start;

   ///<summary>What is between the delimiters that the range starts and ends with, such as the <c>**</c> of <c>**bold**</c>, each <paramref name="ofLength"/> long.</summary>
   internal SourceRange BetweenDelimiters(int ofLength) => new(Start + ofLength, End - ofLength);

   ///<summary>Whether <paramref name="offset"/> is in the range: at its start, or after that and before its end.</summary>
   internal bool Contains(int offset) => Start <= offset && offset < End;

   ///<summary>Whether <paramref name="offset"/> is in the range or at either end of it.</summary>
   internal bool Touches(int offset) => Start <= offset && offset <= End;

   ///<summary>Whether the range starts before the end of <paramref name="other"/>, and ends after its start. Two that only touch don't overlap.</summary>
   internal bool Overlaps(SourceRange other) => Start < other.End && End > other.Start;

   ///<summary>Where the range is after the text in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says. An end of it that was in what is replaced, or at an end of that, is after what replaces it, as the caret is after what is typed.</summary>
   internal SourceRange After(SourceRange replaced, int length)
   {
      return new SourceRange(Move(Start), Move(End));

      int Move(int offset) => offset < replaced.Start ? offset : offset <= replaced.End ? replaced.Start + length : offset + length - replaced.Length;
   }

   ///<summary>Whether <paramref name="replacement"/> changes the text of the range: inserts something inside it, or removes any of it. What is inserted at either end of it doesn't.</summary>
   internal bool IsChangedBy(OffsetChangeMapEntry replacement) => replacement.Offset < End && replacement.Offset + replacement.RemovalLength > Start;

   ///<summary>
   /// Where the text of the range is after <paramref name="replacement"/>: what is inserted inside it is part of it, and what is inserted at either end of it isn't.<br/>
   /// Empty when all of its text is removed.
   ///</summary>
   internal SourceRange MovedBy(OffsetChangeMapEntry replacement)
   {
      var (changed, inserted, removed) = (replacement.Offset, replacement.InsertionLength, replacement.RemovalLength);
      var start = Start < changed ? Start : Start >= changed + removed ? Start + inserted - removed : changed + inserted;
      var end = End <= changed ? End : End >= changed + removed ? End + inserted - removed : changed;
      return new SourceRange(start, Math.Max(start, end));
   }
}
