using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Tables;

///<summary>The rows and columns that a table is to have, in their order: each by its number in the table as it is now, or null for a new one, whose cells are empty.</summary>
///<param name="Rows">The rows. The first is the header.</param>
///<param name="Columns">The columns.</param>
sealed record TableArrangement(ImmutableList<int?> Rows, ImmutableList<int?> Columns)
{
   ///<summary>As <paramref name="table"/> is now.</summary>
   internal static TableArrangement From(Table table) => new(NumbersBelow(table.RowCount), NumbersBelow(table.ColumnCount));

   ///<summary>Whether it leaves no cell, and so no table.</summary>
   internal bool IsEmpty => Rows.IsEmpty || Columns.IsEmpty;

   internal TableArrangement InsertRows(int index, int count) => this with { Rows = InsertNew(Rows, index, count) };
   internal TableArrangement InsertColumns(int index, int count) => this with { Columns = InsertNew(Columns, index, count) };
   internal TableArrangement DeleteRows(int index, int count) => this with { Rows = Rows.RemoveRange(index, count) };
   internal TableArrangement DeleteColumns(int index, int count) => this with { Columns = Columns.RemoveRange(index, count) };

   ///<summary>Has row number <paramref name="from"/> be number <paramref name="to"/> instead.</summary>
   internal TableArrangement MoveRow(int from, int to) => this with { Rows = Move(Rows, from, to) };

   ///<summary>Has column number <paramref name="from"/> be number <paramref name="to"/> instead.</summary>
   internal TableArrangement MoveColumn(int from, int to) => this with { Columns = Move(Columns, from, to) };

   ///<summary>Whether <paramref name="table"/> has the same columns, in the same order.</summary>
   internal bool HasSameColumnsAs(Table table) => Columns.SequenceEqual(NumbersBelow(table.ColumnCount));

   static ImmutableList<int?> NumbersBelow(int count) => [..Enumerable.Range(0, count).Select(it => (int?)it)];
   static ImmutableList<int?> InsertNew(ImmutableList<int?> numbers, int index, int count) => numbers.InsertRange(index, Enumerable.Repeat<int?>(null, count));
   static ImmutableList<int?> Move(ImmutableList<int?> numbers, int from, int to) => numbers.RemoveAt(from).Insert(to, numbers[from]);
}
