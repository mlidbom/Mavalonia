using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>Something in a menu that a person chooses the size of a new table with: a grid of squares, of which they click one, or go to one with the arrow keys and press Enter.</summary>
sealed class TableSizePicker : MenuItem
{
   readonly TableSizeGrid _grid = new() { HorizontalAlignment = HorizontalAlignment.Left };
   readonly TextBlock _description = new();

   ///<param name="insert">Inserts a table with the number of columns and the number of rows that are chosen. The header is one of the rows.</param>
   internal TableSizePicker(Action<int, int> insert)
   {
      Header = new StackPanel { Spacing = 6, Margin = new Thickness(0, 4), HorizontalAlignment = HorizontalAlignment.Left, Children = { _grid, _description } };
      Click += (_, _) => insert(_grid.ChosenSize.ColumnCount, _grid.ChosenSize.RowCount);
      Choose(new TableSize(ColumnCount: 2, RowCount: 2));
   }

   protected override Type StyleKeyOverride => typeof(MenuItem);

   void Choose(TableSize size)
   {
      var before = _description.Text;
      _grid.ChosenSize = size;
      _description.Text = size.Description;
      AutomationProperties.SetName(this, size.Description);
      if(size.Description != before) ControlAutomationPeer.FromElement(this)?.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, before, size.Description); // Avalonia tells screen readers of no other name of a control that has the focus already.
   }

   protected override void OnPointerMoved(PointerEventArgs e)
   {
      base.OnPointerMoved(e);
      ChooseSquareAt(e);
   }

   ///<summary>A finger comes to a square without having moved over the others.</summary>
   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      base.OnPointerPressed(e);
      ChooseSquareAt(e);
   }

   void ChooseSquareAt(PointerEventArgs e)
   {
      if(_grid.FindSize(e.GetPosition(_grid)) is {} size) Choose(size);
   }

   ///<summary>The left arrow key goes on to the menu from the first column, which closes this one, as in any menu.</summary>
   protected override void OnKeyDown(KeyEventArgs e)
   {
      if(FindSizeBeside(_grid.ChosenSize, e.Key) is {} size)
      {
         e.Handled = true;
         Choose(size.ClampTo(TableSizeGrid.LargestSize));
      }

      base.OnKeyDown(e);
   }

   ///<summary>The size that <paramref name="key"/> goes to from <paramref name="size"/>. Null when it goes to none.</summary>
   static TableSize? FindSizeBeside(TableSize size, Key key) => key switch
   {
      Key.Right => size with { ColumnCount = size.ColumnCount + 1 },
      Key.Left when size.ColumnCount > 1 => size with { ColumnCount = size.ColumnCount - 1 },
      Key.Down => size with { RowCount = size.RowCount + 1 },
      Key.Up => size with { RowCount = size.RowCount - 1 },
      _ => null
   };
}
