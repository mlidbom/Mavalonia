using Avalonia;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>A place at the left or the upper edge of a table that a person clicks to insert a row or a column there, or drags to move the one beside it.</summary>
///<param name="Kind">What it does.</param>
///<param name="Index">The number of the row or the column that it moves, or that the one that it inserts gets.</param>
///<param name="Center">The middle of it, in the view.</param>
readonly record struct TableHandle(TableHandleKind Kind, int Index, Point Center)
{
   ///<summary>Whether a click on it inserts a row or a column. Otherwise, it's dragged to move one.</summary>
   internal bool IsForInsertion => Kind is TableHandleKind.InsertRow or TableHandleKind.InsertColumn;

   ///<summary>Whether it's for a row, and not for a column.</summary>
   internal bool IsForRow => Kind is TableHandleKind.InsertRow or TableHandleKind.MoveRow;

   ///<summary>Whether <paramref name="other"/> does the same, wherever it is.</summary>
   internal bool HasSameEffectAs(TableHandle? other) => other is {} it && (it.Kind, it.Index) == (Kind, Index);
}
