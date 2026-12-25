namespace Mavalonia.EditorPlugins.EditorProcess.Texts;

///<summary>A stretch of a text and what is put in its place.</summary>
readonly record struct Replacement(int Offset, int RemovedLength, string Inserted)
{
   internal int End => Offset + RemovedLength;

   internal int Growth => Inserted.Length - RemovedLength;

   internal bool ChangesNothing => RemovedLength == 0 && Inserted.Length == 0;

   ///<summary>The least replacement that does the same: without what is the same at the start and at the end of <paramref name="removed"/> and <see cref="Inserted"/>.</summary>
   ///<remarks>A caret, or anything else that follows a place in the text, stays where it is in the text that isn't replaced.</remarks>
   internal Replacement Least(string removed)
   {
      var shortest = Math.Min(removed.Length, Inserted.Length);

      var start = removed.AsSpan().CommonPrefixLength(Inserted);
      if(start > 0 && char.IsHighSurrogate(removed[start - 1])) start--;

      var end = 0;
      while(end < shortest - start && removed[^(end + 1)] == Inserted[^(end + 1)]) end++;
      if(end > 0 && char.IsLowSurrogate(removed[^end])) end--;

      return new Replacement(Offset + start, RemovedLength - start - end, Inserted[start..^end]);
   }
}
