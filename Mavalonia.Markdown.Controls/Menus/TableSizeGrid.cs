using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>A grid of squares, one for each cell that a new table can have. Those that it has with the size that is chosen are filled, the header darker.</summary>
sealed class TableSizeGrid : Control
{
   ///<summary>The largest that can be chosen. A table can be made larger once it's there.</summary>
   internal static readonly TableSize LargestSize = new(ColumnCount: 8, RowCount: 6);

   ///<summary>From the start of one square to the start of the next.</summary>
   const double Pitch = 23;
   const double SquareSize = 20;

   ///<summary>For themes that have none.</summary>
   static readonly Color DefaultAccentColor = Color.FromRgb(0, 120, 215);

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
   internal TableSize? FindSize(Point point) => new Rect(Bounds.Size).Contains(point) ? new TableSize((int)(point.X / Pitch) + 1, (int)(point.Y / Pitch) + 1).ClampTo(LargestSize) : null;

   protected override Size MeasureOverride(Size availableSize) => new(LargestSize.ColumnCount * Pitch, LargestSize.RowCount * Pitch);

   public override void Render(DrawingContext context)
   {
      context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size)); // So that the pointer hits it between the squares too.

      var accent = AccentColor;
      for(var row = 0; row < LargestSize.RowCount; row++)
      for(var column = 0; column < LargestSize.ColumnCount; column++)
      {
         var square = new Rect(column * Pitch + 0.5, row * Pitch + 0.5, SquareSize, SquareSize);
         if(row < ChosenSize.RowCount && column < ChosenSize.ColumnCount) DrawChosen(context, square, accent, isInHeader: row == 0);
         else DrawOther(context, square);
      }
   }

   static void DrawChosen(DrawingContext context, Rect square, Color accent, bool isInHeader)
   {
      context.DrawRectangle(null, new Pen(new SolidColorBrush(accent)), square);
      context.FillRectangle(new SolidColorBrush(accent, opacity: isInHeader ? 0.6 : 0.25), square);
   }

   void DrawOther(DrawingContext context, Rect square)
   {
      using(context.PushOpacity(0.4)) context.DrawRectangle(null, new Pen(Foreground), square);
   }

   Color AccentColor => this.TryFindResource("SystemAccentColor", ActualThemeVariant, out var resource) && resource is Color color ? color : DefaultAccentColor;
   IBrush Foreground => GetValue(TextElement.ForegroundProperty) ?? Brushes.Gray;
}
