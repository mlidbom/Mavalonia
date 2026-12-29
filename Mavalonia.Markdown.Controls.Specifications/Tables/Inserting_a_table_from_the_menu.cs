using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Menus;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

public abstract class Inserting_a_table_from_the_menu
{
   readonly EditorInAWindow _editor = new("a‸");
   readonly TableSizePicker _picker;
   readonly HeadlessWindow _menuOfTheSizes;

   protected Inserting_a_table_from_the_menu()
   {
      _editor.Press(PhysicalKey.ContextMenu);
      var insertTable = ((MenuFlyout)_editor.Editor.ContextFlyout!).Items.OfType<MenuItem>().Single(it => (string?)it.Header == "Insert table");
      insertTable.IsSubMenuOpen = true;
      HeadlessWindow.DoWhatIsPending();
      _picker = (TableSizePicker)insertTable.Items.Single()!;
      _menuOfTheSizes = HeadlessWindow.Around(_picker);
      _picker.Focus();
   }

   string? ChosenSize => AutomationProperties.GetName(_picker);

   ///<summary>The square of a cell, in the grid of squares.</summary>
   Point SquareOf(int column, int row)
   {
      var grid = _picker.GetVisualDescendants().OfType<TableSizeGrid>().Single();
      return _menuOfTheSizes.PointOf(grid, new Point((column + 0.5) * grid.Bounds.Width / 8, (row + 0.5) * grid.Bounds.Height / 6));
   }

   public class with_the_pointer : Inserting_a_table_from_the_menu
   {
      [XFOnUIThread] public void tells_the_size_that_is_pointed_at()
      {
         _menuOfTheSizes.MoveThePointerTo(SquareOf(column: 3, row: 2));
         ChosenSize.Must().Be("4 columns, 3 rows with the header");
      }

      [XFOnUIThread] public void inserts_a_table_of_the_size_that_is_clicked_and_puts_the_caret_in_its_first_cell()
      {
         var square = SquareOf(column: 2, row: 1);
         _menuOfTheSizes.MoveThePointerTo(square);
         _menuOfTheSizes.Click(square);
         _editor.Markdown.Must().Be("a\n\n| ‸ |  |  |\n|---|---|---|\n|  |  |  |");
      }
   }

   ///<summary>A finger that touches a square, unlike a mouse, hasn't come there over the others.</summary>
   public class with_a_finger : Inserting_a_table_from_the_menu
   {
      [XFOnUIThread] public void inserts_a_table_of_the_size_that_is_touched()
      {
         _menuOfTheSizes.Click(SquareOf(column: 2, row: 1));
         _editor.Markdown.Must().Be("a\n\n| ‸ |  |  |\n|---|---|---|\n|  |  |  |");
      }
   }

   public class with_the_keyboard : Inserting_a_table_from_the_menu
   {
      [XFOnUIThread] public void starts_with_two_columns_and_two_rows() => ChosenSize.Must().Be("2 columns, 2 rows with the header");

      [XFOnUIThread] public void makes_it_larger_and_smaller_with_the_arrow_keys()
      {
         _menuOfTheSizes.Press(PhysicalKey.ArrowRight, times: 2);
         _menuOfTheSizes.Press(PhysicalKey.ArrowLeft);
         _menuOfTheSizes.Press(PhysicalKey.ArrowDown, times: 2);
         _menuOfTheSizes.Press(PhysicalKey.ArrowUp);
         ChosenSize.Must().Be("3 columns, 3 rows with the header");
      }

      [XFOnUIThread] public void goes_no_further_than_the_squares()
      {
         _menuOfTheSizes.Press(PhysicalKey.ArrowRight, times: 20);
         _menuOfTheSizes.Press(PhysicalKey.ArrowUp, times: 20);
         ChosenSize.Must().Be("8 columns, 1 row with the header");
      }

      [XFOnUIThread] public void tells_screen_readers_each_size_that_it_goes_to()
      {
         List<object?> names = [];
         ControlAutomationPeer.CreatePeerForElement(_picker).PropertyChanged += (_, change) =>
         {
            if(change.Property == AutomationElementIdentifiers.NameProperty) names.Add(change.NewValue);
         };
         _menuOfTheSizes.Press(PhysicalKey.ArrowRight);
         _menuOfTheSizes.Press(PhysicalKey.ArrowDown);
         names.Must().SequenceEqual(["3 columns, 2 rows with the header", "3 columns, 3 rows with the header"]);
      }

      [XFOnUIThread] public void inserts_the_table_with_Enter()
      {
         _menuOfTheSizes.Press(PhysicalKey.ArrowRight);
         _menuOfTheSizes.Press(PhysicalKey.Enter);
         _editor.Markdown.Must().Be("a\n\n| ‸ |  |  |\n|---|---|---|\n|  |  |  |");
      }
   }

   public class by_the_application : Inserting_a_table_from_the_menu
   {
      [XFOnUIThread] public void does_the_same_in_the_source_view()
      {
         var editor = new EditorInAWindow("a‸") { Editor = { ShowsSource = true } };
         editor.Editor.InsertTable(columnCount: 1, rowCount: 2);
         editor.Markdown.Must().Be("a\n\n| ‸ |\n|---|\n|  |");
      }
   }
}
