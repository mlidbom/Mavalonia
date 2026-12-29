using Avalonia.Controls;
using Avalonia.Input;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Editing.Tables;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>What the menu of a <see cref="MarkdownEditor"/> offers to do with the table that the caret is in.</summary>
class TableMenuItems
{
   readonly MarkdownEditor _editor;
   readonly SelectedCells _cells;

   ///<param name="editor">The editor.</param>
   ///<param name="cells">Its <see cref="MarkdownEditor.SelectedCells"/>.</param>
   internal TableMenuItems(MarkdownEditor editor, SelectedCells cells)
   {
      _editor = editor;
      _cells = cells;
   }

   internal IEnumerable<Control> Create() =>
   [
      InsertionOn(CellSide.Above, $"Insert {Rows} above"),
      InsertionOn(CellSide.Below, $"Insert {Rows} below"),
      InsertionOn(CellSide.Left, $"Insert {Columns} left"),
      InsertionOn(CellSide.Right, $"Insert {Columns} right"),
      new Separator(),
      new MenuCommand($"Delete {Rows}", () => _editor.EditTable(it => it.DeleteSelectedRows())),
      new MenuCommand($"Delete {Columns}", () => _editor.EditTable(it => it.DeleteSelectedColumns())),
      new MenuCommand("Delete table", () => _editor.EditTable(it => it.Delete(it.SelectedCells!.Table)))
   ];

   string Rows => _cells.RowCount == 1 ? "row" : $"{_cells.RowCount} rows";
   string Columns => _cells.ColumnCount == 1 ? "column" : $"{_cells.ColumnCount} columns";

   MenuCommand InsertionOn(CellSide side, string header) => new(header, () => _editor.EditTable(it => it.InsertBeside(side)), GetGesture(side));

   ///<summary>None in the source view, where the keys select a rectangle, as in other text editors.</summary>
   KeyGesture? GetGesture(CellSide side) => _editor.ShowsSource ? null : new TableGestures(_editor).Get(side);
}
