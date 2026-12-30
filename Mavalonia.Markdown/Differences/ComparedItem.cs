namespace Mavalonia.Markdown.Differences;

///<param name="Before">Null when the item was added.</param>
///<param name="After">Null when the item was removed.</param>
sealed record ComparedItem<TItem>(TItem? Before, TItem? After) where TItem : class
{
   public DifferenceKind Kind => After is null ? DifferenceKind.Removed : Before is null ? DifferenceKind.Added : DifferenceKind.Unchanged;

   ///<summary>What the item is now, or what it was when it was removed.</summary>
   public TItem Latest => After ?? Before!;
}
