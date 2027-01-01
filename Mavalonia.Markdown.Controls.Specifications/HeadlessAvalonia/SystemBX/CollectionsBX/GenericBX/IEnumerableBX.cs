namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.SystemBX.CollectionsBX.GenericBX;

static class IEnumerableBX
{
   extension<T>(IEnumerable<T> @this)
   {
      ///<summary>The items before, between and after those that <paramref name="isSeparator"/> returns true for. As with <see cref="string.Split(char[])"/>, a part without items is an empty one.</summary>
      internal IReadOnlyList<IReadOnlyList<T>> SplitAt(Func<T, bool> isSeparator)
      {
         List<List<T>> parts = [[]];
         foreach(var item in @this)
            if(isSeparator(item)) parts.Add([]);
            else parts[^1].Add(item);
         return parts;
      }
   }
}
