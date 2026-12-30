namespace Mavalonia.Markdown.Differences.Versions;

///<summary>Adjacent <see cref="RenderedVersion.Lines"/>, or the place between two of them.</summary>
///<param name="Start">The index of the first line, or of the line after the place.</param>
///<param name="Count">How many lines they are. 0 for a place.</param>
readonly record struct LineSpan(int Start, int Count)
{
   ///<returns>The place before the line with the index <paramref name="start"/>.</returns>
   public static LineSpan CreateEmpty(int start) => new(start, 0);

   ///<summary>The index after that of the last line.</summary>
   public int End => Start + Count;

   public bool IsEmpty => Count == 0;

   ///<summary>The one line after these.</summary>
   public LineSpan Next => new(End, 1);

   ///<returns>These lines and the <see cref="Next"/> one.</returns>
   public LineSpan Extend() => this with { Count = Count + 1 };
}
