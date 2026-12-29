using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering;
using Mavalonia.Markdown.Controls.Rendered.Layouts;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>
/// Shows the handles of the table that the pointer is at, over a <see cref="RenderedEditorView"/>, and does what a person has them do:<br/>
/// a click on a dot, which is a + while the pointer is on it, inserts a row or a column there, and dragging the handle beside a row or above a column moves that.
///</summary>
///<remarks>It covers the view, but the pointer hits it only on a handle.</remarks>
sealed class TableHandlesView : Control, ICustomHitTest
{
   static readonly Cursor CursorOfMovingARow = new(StandardCursorType.SizeNorthSouth);
   static readonly Cursor CursorOfMovingAColumn = new(StandardCursorType.SizeWestEast);

   const double OpacityOfThoseNotPointedAt = 0.7;
   const double OpacityOverWhatMoves = 0.15;

   readonly RenderedEditorView _view;

   ///<summary>Null while the pointer is at none.</summary>
   TableLayout? _table;

   Point _pointer;

   ///<summary>The handle that the button is pressed on. Null when it isn't.</summary>
   TableHandle? _pressed;

   internal TableHandlesView(RenderedEditorView view) => _view = view;

   ///<summary>The handle that the pointer is on, or that is dragged. Null when there is none.</summary>
   internal TableHandle? Pointed { get; private set; }

   ///<summary>Whether a person is moving a row or a column.</summary>
   internal bool IsDragging => _pressed is { Inserts: false };

   MarkdownAppearance Appearance => _view.Appearance;

   TableHandles? Handles => _table is null ? null : new TableHandles(_table, Appearance);

   ///<summary>To be done when the pointer is elsewhere, and when the view is laid out anew.</summary>
   ///<param name="layout">What the view shows.</param>
   ///<param name="point">Where the pointer is.</param>
   internal void PointAt(DocumentLayout layout, Point point)
   {
      var table = layout.FindTable(point, Appearance.Scaled(TableHandles.Margin));
      if(_pressed is not null && _table is not null && layout.Shows(_table)) return; // Until the button is released, it's that table, wherever the pointer is.

      _pressed = null;
      Show(table, point);
   }

   ///<summary>To be done when the pointer isn't over the view any more. What is dragged stays shown: it may be dragged out of the view.</summary>
   internal void Hide()
   {
      if(_pressed is null) Show(null, default);
   }

   ///<summary>Ends the dragging, and moves nothing.</summary>
   internal void CancelDragging()
   {
      _pressed = null;
      Show(_table, _pointer);
   }

   void Show(TableLayout? table, Point point)
   {
      if(_table is null && table is null) return;

      (_table, _pointer) = (table, point);
      Pointed = _pressed ?? Handles?.Find(point);
      Cursor = Pointed switch
      {
         { Kind: TableHandleKind.MoveRow } => CursorOfMovingARow,
         { Kind: TableHandleKind.MoveColumn } => CursorOfMovingAColumn,
         _ => Cursors.OfAButton
      };
      InvalidateVisual();
   }

   public bool HitTest(Point point) => Handles?.Find(point) is not null;

   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      base.OnPointerPressed(e);
      if(e.Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonPressed || Handles?.Find(e.GetPosition(this)) is not {} handle) return;

      e.Handled = true;
      _view.HideTheTip();
      _view.Focus(NavigationMethod.Pointer);
      e.Pointer.Capture(this);
      _pressed = handle;
      Show(_table, e.GetPosition(this));
   }

   protected override void OnPointerMoved(PointerEventArgs e)
   {
      base.OnPointerMoved(e);
      if(_pressed is null) return;

      e.Handled = true; // The view is told nothing of it: what is dragged may be dragged past the table.
      Show(_table, e.GetPosition(this));
      if(IsDragging) this.BringIntoView(new Rect(_pointer, default(Size)).Inflate(Appearance.Scaled(TableHandles.Margin)));
   }

   protected override void OnPointerReleased(PointerReleasedEventArgs e)
   {
      base.OnPointerReleased(e);
      if(_pressed is not {} pressed || e.InitialPressMouseButton != MouseButton.Left) return;

      e.Handled = true;
      var (table, handles, point) = (_table!.Table, Handles!, e.GetPosition(this));
      _pressed = null;
      e.Pointer.Capture(null);
      if(pressed.Inserts) InsertAt(pressed);
      else Move();
      PointAt(_view.Layout, point);
      return;

      void InsertAt(TableHandle handle)
      {
         if(!handle.DoesTheSameAs(handles.Find(point))) return; // The button was released elsewhere, as when a person regrets a click.

         if(handle.IsOfARow) _view.Editor!.Tables.InsertRows(table, handle.Index);
         else _view.Editor!.Tables.InsertColumns(table, handle.Index);
         _view.BringTheCaretIntoView();
      }

      void Move()
      {
         var edge = handles.GetNearestEdge(pressed, point);
         var to = edge > pressed.Index ? edge - 1 : edge; // The edges after it are one less once it's taken away.
         if(to == pressed.Index) return;

         if(pressed.IsOfARow) _view.Editor!.Tables.MoveRow(table, pressed.Index, to);
         else _view.Editor!.Tables.MoveColumn(table, pressed.Index, to);
      }
   }

   protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
   {
      base.OnPointerCaptureLost(e);
      if(_pressed is null) return;

      _pressed = null;
      Show(_view.IsPointerOver ? _table : null, _pointer);
   }

   public override void Render(DrawingContext context)
   {
      if(Handles is not {} handles) return;

      using(context.PushOpacity(OpacityOfThoseNotPointedAt))
      {
         foreach(var handle in handles.Insertions.Where(it => !it.DoesTheSameAs(Pointed))) context.DrawEllipse(Appearance.FaintForeground, null, handle.Center, Appearance.Scaled(2.5), Appearance.Scaled(2.5));
         if(Pointed is null)
            foreach(var handle in handles.GetMovesAt(_pointer)) DrawGrip(context, handle, Appearance.FaintForeground);
      }

      if(Pointed is not {} pointed) return;

      if(pointed.Inserts)
      {
         DrawLine(context, handles, pointed, edge: pointed.Index);
         DrawPlus(context, pointed);
      }
      else
      {
         using(context.PushOpacity(OpacityOverWhatMoves)) context.FillRectangle(Accent, handles.GetBoundsOfWhatMoves(pointed));
         if(IsDragging) DrawLine(context, handles, pointed, edge: handles.GetNearestEdge(pointed, _pointer));
         DrawGrip(context, pointed, Accent);
      }
   }

   IBrush Accent => Appearance.LinkForeground;

   void DrawLine(DrawingContext context, TableHandles handles, TableHandle handle, int edge)
   {
      var (start, end) = handles.GetLineAlong(edge, handle);
      context.DrawLine(new Pen(Accent, Appearance.Scaled(2.5)), start, end);
   }

   void DrawPlus(DrawingContext context, TableHandle handle)
   {
      var pen = new Pen(Appearance.IsDark ? Brushes.Black : Brushes.White, Appearance.Scaled(1.6));
      var (across, down) = (new Vector(Appearance.Scaled(4), 0), new Vector(0, Appearance.Scaled(4)));
      context.DrawEllipse(Accent, null, handle.Center, Appearance.Scaled(TableHandles.Radius), Appearance.Scaled(TableHandles.Radius));
      context.DrawLine(pen, handle.Center - across, handle.Center + across);
      context.DrawLine(pen, handle.Center - down, handle.Center + down);
   }

   ///<summary>Two rows of three dots, along the edge that the handle is at.</summary>
   void DrawGrip(DrawingContext context, TableHandle handle, IBrush brush)
   {
      foreach(var along in new[] { -1, 0, 1 })
         foreach(var across in new[] { -0.5, 0.5 })
         {
            var fromTheCenter = handle.IsOfARow ? new Vector(across, along) : new Vector(along, across);
            context.DrawEllipse(brush, null, handle.Center + fromTheCenter * Appearance.Scaled(4), Appearance.Scaled(1.2), Appearance.Scaled(1.2));
         }
   }
}
