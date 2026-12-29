using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>A grid of squares, one for each cell that a new table can have. Those that it has with the size that is chosen are filled, the header darker.</summary>
sealed class TableSizeGrid : Control
{
   ///<summary>The largest that can be chosen. A table can be made larger once it's there.</summary>
   internal static readonly TableSize LargestSize = new(ColumnCount: 8, RowCount: 6);

   ///<summary>From the start of one square to the start of the next.</summary>
   const double Pitch = 23;
   const double SideOfASquare = 20;

   static readonly Color AccentColorOfOtherThemes = Color.FromRgb(0, 120, 215);

   internal TableSize ChosenSize
   {
      get;
      set
      {
         field = value;
         InvalidateVisual();
      }
   } = new(1, 1);

   ///<summary>The size of the table that has its last cell at <paramref name="point"/>. Null when that isn't in the grid.</summary>
   internal TableSize? FindSize(Point point) => new Rect(Bounds.Size).Contains(point) ? new TableSize((int)(point.X / Pitch) + 1, (int)(point.Y / Pitch) + 1).Within(LargestSize) : null;

   protected override Size MeasureOverride(Size availableSize) => new(LargestSize.ColumnCount * Pitch, LargestSize.RowCount * Pitch);

   public override void Render(DrawingContext context)
   {
      context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size)); // So that the pointer hits it between the squares too.

      var accent = this.TryFindResource("SystemAccentColor", ActualThemeVariant, out var resource) && resource is Color color ? color : AccentColorOfOtherThemes;
      var lines = TextElementForeground;
      for(var row = 0; row < LargestSize.RowCount; row++)
      for(var column = 0; column < LargestSize.ColumnCount; column++)
      {
         var isInTheTable = row < ChosenSize.RowCount && column < ChosenSize.ColumnCount;
         var square = new Rect(column * Pitch + 0.5, row * Pitch + 0.5, SideOfASquare, SideOfASquare);
         using(context.PushOpacity(isInTheTable ? 1 : 0.4)) context.DrawRectangle(null, new Pen(isInTheTable ? new SolidColorBrush(accent) : lines), square);
         if(isInTheTable) context.FillRectangle(new SolidColorBrush(accent, opacity: row == 0 ? 0.6 : 0.25), square);
      }
   }

   IBrush TextElementForeground => GetValue(Avalonia.Controls.Documents.TextElement.ForegroundProperty) ?? Brushes.Gray;
}
