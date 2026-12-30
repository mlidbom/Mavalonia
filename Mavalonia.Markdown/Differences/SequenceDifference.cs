namespace Mavalonia.Markdown.Differences;

static class SequenceDifference
{
   const int MaxComparedItems = 3000;

   ///<returns>The items of both sequences in their order. One that both have is there once. Of a change, what is removed comes first.<br/>
   /// When either has more than <see cref="MaxComparedItems"/>, all of <paramref name="before"/> is removed and all of <paramref name="after"/> is added.</returns>
   public static IReadOnlyList<ComparedItem<TItem>> Find<TItem>(IReadOnlyList<TItem> before, IReadOnlyList<TItem> after, Func<TItem, TItem, bool> areEqual) where TItem : class
   {
      if(before.Count > MaxComparedItems || after.Count > MaxComparedItems) return [..before.Select(it => new ComparedItem<TItem>(it, After: null)), .. after.Select(it => new ComparedItem<TItem>(Before: null, it))];

      var common = CountCommonItems();
      var items = new List<ComparedItem<TItem>>();
      int removedIndex = 0, addedIndex = 0;
      while(removedIndex < before.Count || addedIndex < after.Count)
         if(removedIndex < before.Count && addedIndex < after.Count && areEqual(before[removedIndex], after[addedIndex]))
            items.Add(new ComparedItem<TItem>(before[removedIndex++], after[addedIndex++]));
         else if(addedIndex == after.Count || removedIndex < before.Count && common[removedIndex + 1, addedIndex] >= common[removedIndex, addedIndex + 1])
            items.Add(new ComparedItem<TItem>(before[removedIndex++], After: null));
         else
            items.Add(new ComparedItem<TItem>(Before: null, after[addedIndex++]));
      return items;

      // The number at [i, j] is that of the common items in the suffixes starting at before[i] and after[j].
#pragma warning disable CA1814 // Rows have equal length. A rectangular array avoids the extra allocations of a jagged array.
      int[,] CountCommonItems()
      {
         var counts = new int[before.Count + 1, after.Count + 1];
         for(var i = before.Count - 1; i >= 0; i--)
            for(var j = after.Count - 1; j >= 0; j--)
               counts[i, j] = areEqual(before[i], after[j]) ? counts[i + 1, j + 1] + 1 : Math.Max(counts[i + 1, j], counts[i, j + 1]);
         return counts;
      }
#pragma warning restore CA1814
   }
}
