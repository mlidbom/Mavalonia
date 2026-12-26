namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>What was slow to work out, kept for what was asked for latest.</summary>
class LatestAskedFor<TKey, TValue> where TKey : notnull where TValue : class
{
   readonly int _mostThatAreKept;
   readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _byKey = [];

   ///<summary>The one that was asked for latest last.</summary>
   readonly LinkedList<(TKey Key, TValue Value)> _byWhenAskedFor = [];

   internal LatestAskedFor(int mostThatAreKept) => _mostThatAreKept = mostThatAreKept;

   internal IEnumerable<TValue> Values => _byWhenAskedFor.Select(it => it.Value);

   ///<summary>Null when nothing is kept for <paramref name="key"/>.</summary>
   internal TValue? Of(TKey key)
   {
      if(!_byKey.TryGetValue(key, out var kept)) return null;

      _byWhenAskedFor.Remove(kept);
      _byWhenAskedFor.AddLast(kept);
      return kept.Value.Value;
   }

   ///<summary>Keeps <paramref name="value"/> for <paramref name="key"/>, which nothing is kept for yet.</summary>
   internal void Keep(TKey key, TValue value)
   {
      _byKey.Add(key, _byWhenAskedFor.AddLast((key, value)));
      if(_byKey.Count <= _mostThatAreKept) return;

      _byKey.Remove(_byWhenAskedFor.First!.Value.Key);
      _byWhenAskedFor.RemoveFirst();
   }
}
