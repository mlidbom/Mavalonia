namespace Mavalonia.Markdown.Editing.Comparison.SystemBX;

static class ReadOnlyListBX
{
   extension<TItem>(IReadOnlyList<TItem> @this)
   {
      ///<summary>The first item, and others at even distances after it: <paramref name="count"/> in all, or every item when there are no more than that.</summary>
      internal IEnumerable<TItem> TakeEvenlySpaced(int count) =>
         @this.Count <= count ? @this : Enumerable.Range(0, count).Select(it => @this[(int)((long)it * @this.Count / count)]);
   }
}
