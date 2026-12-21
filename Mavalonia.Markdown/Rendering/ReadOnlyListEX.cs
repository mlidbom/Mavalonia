namespace Mavalonia.Markdown.Rendering;

static class ReadOnlyListEX
{
   extension<TItem>(IReadOnlyList<TItem> @this)
   {
      ///<summary>The index of the first item that <paramref name="condition"/> is true of, found by halving the list rather than by looking at each. The list's count when it's true of none.</summary>
      ///<param name="condition">Has to be true of every item after one that it's true of: such as ending after some offset is, of blocks in the order of the markdown.</param>
      internal int BinarySearchForTheFirst(Func<TItem, bool> condition)
      {
         var (low, high) = (0, @this.Count);
         while(low < high)
         {
            var middle = (low + high) / 2;
            if(condition(@this[middle])) high = middle;
            else low = middle + 1;
         }

         return low;
      }
   }
}
