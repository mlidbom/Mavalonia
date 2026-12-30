using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>
/// Shows the handles of the table that the pointer is at, over a <see cref="RenderedEditorView"/>, and does what a person has them do:<br/>
/// a click on a dot, which is a + while the pointer is on it, inserts a row or a column there, and dragging the handle beside a row or above a column moves that.<br/>
/// It also shows the <see cref="TableTips"/>.
///</summary>
///<remarks>It covers the view, but the pointer hits it only on a handle.</remarks>
sealed class TableHandlesView : Control, ICustomHitTest
{
   static readonly Cursor RowMoveCursor = new(StandardCursorType.SizeNorthSouth);
   static readonly Cursor ColumnMoveCursor = new(StandardCursorType.SizeWestEast);

   readonly RenderedEditorView _view;
   readonly TableTips _tips;

   internal TableHandlesView(RenderedEditorView view)
   {
      _view = view;
      _tips = new TableTips(view, shownBy: this);
   }

   ///<summary>As the view does, whose points it has: Avalonia would show it as in a mirror where the direction is from right to left.</summary>
   protected override bool BypassFlowDirectionPolicies => true;

   MarkdownAppearance Appearance => _view.Appearance;

   ///<summary>Null while the pointer is at none, and no handle is pressed.</summary>
   PointedTable? PointedTable
   {
      get;
      set
      {
         if(field is null && value is null) return;

         field = value;
         Cursor = value?.Handle?.Kind switch
         {
            TableHandleKind.MoveRow => RowMoveCursor,
            TableHandleKind.MoveColumn => ColumnMoveCursor,
            _ => Cursors.OfAButton
         };
         InvalidateVisual();
      }
   }

   ///<summary>The handle that the pointer is on, or that is pressed. Null when there is none.</summary>
   internal TableHandle? PointedHandle => PointedTable?.Handle;

   ///<summary>Whether a person is moving a row or a column.</summary>
   internal bool IsDragging => PointedTable?.IsDragged == true;

   ///<summary>Whether the button is pressed on a handle of a table that is still shown. One whose text has changed since isn't.</summary>
   bool IsHandlePressedIn(DocumentLayout layout) => PointedTable is { PressedHandle: not null } pressed && pressed.IsIn(layout);

   ///<summary>To be done when the pointer is elsewhere in the view. While a handle is pressed, it's that one's table, wherever the pointer is.</summary>
   ///<param name="layout">What the view shows.</param>
   ///<param name="point">Where the pointer is.</param>
   internal void PointAt(DocumentLayout layout, Point point)
   {
      if(IsHandlePressedIn(layout)) return;

      PointedTable = PointedTable.Find(layout, point, Appearance);
      _tips.PointAt(PointedHandle, layout.HasADrawnLinkAt(point) ? null : layout.FindTableCell(point), point); // The application may have a tooltip about the link.
   }

   ///<summary>To be done when the pointer isn't over the view any more. What is dragged stays shown: it may be dragged out of the view.</summary>
   internal void PointAtNothing()
   {
      if(PointedTable is { PressedHandle: null }) PointedTable = null;
      _tips.PointAtNothing();
   }

   ///<summary>To be done when the view shows <paramref name="layout"/>, also while the pointer isn't over it, such as when what is dragged is.</summary>
   internal void FollowLayout(DocumentLayout layout)
   {
      if(PointedTable is {} table && !table.IsIn(layout)) PointedTable = PointedTable.Find(layout, table.Pointer, Appearance);
   }

   ///<inheritdoc cref="TableTips.Hide"/>
   internal void HideTip() => _tips.Hide();

   ///<summary>Ends the dragging, and moves nothing.</summary>
   internal void CancelDrag() => PointedTable = PointedTable.Find(_view.Layout, PointedTable!.Pointer, Appearance);

   public bool HitTest(Point point) => PointedTable?.Handles.Find(point) is not null;

   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      base.OnPointerPressed(e);
      if(e.Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed || PointedTable.Find(_view.Layout, e.GetPosition(this), Appearance) is not { Handle: {} handle } table) return;

      e.Handled = true;
      HideTip();
      _view.Focus(NavigationMethod.Pointer);
      e.Pointer.Capture(this);
      PointedTable = table with { PressedHandle = handle };
   }

   protected override void OnPointerMoved(PointerEventArgs e)
   {
      base.OnPointerMoved(e);
      if(!IsHandlePressedIn(_view.Layout)) return;

      e.Handled = true; // The view is told nothing of it: what is dragged may be dragged past the table.
      PointedTable = PointedTable! with { Pointer = e.GetPosition(this) };
      if(IsDragging) this.BringIntoView(new Rect(PointedTable.Pointer, default(Size)).Inflate(Appearance.Scaled(TableHandles.Margin)));
   }

   protected override void OnPointerReleased(PointerReleasedEventArgs e)
   {
      base.OnPointerReleased(e);
      if(e.InitialPressMouseButton != MouseButton.Left || !IsHandlePressedIn(_view.Layout)) return;

      e.Handled = true;
      var table = PointedTable! with { Pointer = e.GetPosition(this) };
      PointedTable = null;
      e.Pointer.Capture(null);
      Release(table);
      TellViewOfPointer(e);
   }

   ///<summary>Does what releasing the button does with the handle of <paramref name="table"/> that is pressed.</summary>
   void Release(PointedTable table)
   {
      var handle = table.PressedHandle!.Value;
      if(handle.IsForInsertion)
      {
         if(handle.HasSameEffectAs(table.Handles.Find(table.Pointer))) Insert(table.Table, handle); // Released elsewhere, as when a person regrets a click, it does nothing.
      }
      else if(table.Handles.GetDropIndex(handle, table.Pointer) is var index && index != handle.Index) Move(table.Table, handle, index);
   }

   void Insert(Table table, TableHandle handle)
   {
      var tables = _view.Editor!.Tables;
      if(handle.IsForRow) tables.InsertRows(table, handle.Index);
      else tables.InsertColumns(table, handle.Index);
      _view.BringTheCaretIntoView();
   }

   void Move(Table table, TableHandle handle, int to)
   {
      var tables = _view.Editor!.Tables;
      if(handle.IsForRow) tables.MoveRow(table, handle.Index, to);
      else tables.MoveColumn(table, handle.Index, to);
   }

   ///<summary>The view has been told nothing of the pointer while the handle was pressed, and would show what is at the place where that was done.</summary>
   void TellViewOfPointer(PointerEventArgs e)
   {
      var point = e.GetPosition(_view);
      if(new Rect(_view.Bounds.Size).Contains(point)) _view.PointAt(point, e.KeyModifiers);
   }

   ///<summary>Such as when the view is taken out of its window. The handles are shown again as the pointer moves.</summary>
   protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
   {
      base.OnPointerCaptureLost(e);
      if(PointedTable is { PressedHandle: not null }) PointedTable = null;
   }

   public override void Render(DrawingContext context)
   {
      if(PointedTable is {} table) new TableHandlesDrawing(table, Appearance).Draw(context);
   }
}
