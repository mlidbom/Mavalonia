using Avalonia;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>Draws the handles of a <see cref="PointedTable"/>, and what the one that is pointed at or dragged does.</summary>
class TableHandlesDrawing
{
   const double UnpointedOpacity = 0.7;
   const double MovedOpacity = 0.15;

   readonly PointedTable _table;
   readonly MarkdownAppearance _appearance;

   internal TableHandlesDrawing(PointedTable table, MarkdownAppearance appearance)
   {
      _table = table;
      _appearance = appearance;
   }

   TableHandles Handles => _table.Handles;
   IBrush Accent => _appearance.LinkForeground;

   internal void Draw(DrawingContext context)
   {
      using(context.PushOpacity(UnpointedOpacity)) DrawUnpointed(context);

      if(_table.Handle is not {} pointed) return;

      if(pointed.IsForInsertion) DrawInsertion(context, pointed);
      else DrawMove(context, pointed);
   }

   void DrawUnpointed(DrawingContext context)
   {
      foreach(var handle in Handles.InsertionHandles.Where(it => !it.HasSameEffectAs(_table.Handle))) DrawDot(context, handle.Center, radius: 2.5, _appearance.FaintForeground);
      if(_table.Handle is not null) return;

      foreach(var handle in Handles.GetMoveHandlesAt(_table.Pointer)) DrawGrip(context, handle, _appearance.FaintForeground);
   }

   void DrawInsertion(DrawingContext context, TableHandle handle)
   {
      DrawEdgeLine(context, handle, handle.Index);
      DrawPlus(context, handle.Center);
   }

   void DrawMove(DrawingContext context, TableHandle handle)
   {
      using(context.PushOpacity(MovedOpacity)) context.FillRectangle(Accent, Handles.GetMovedBounds(handle));
      if(_table.IsDragged) DrawEdgeLine(context, handle, Handles.GetDropEdge(handle, _table.Pointer));
      DrawGrip(context, handle, Accent);
   }

   void DrawEdgeLine(DrawingContext context, TableHandle handle, int edge)
   {
      var (start, end) = Handles.GetEdgeLine(handle, edge);
      context.DrawLine(new Pen(Accent, _appearance.Scaled(2.5)), start, end);
   }

   void DrawPlus(DrawingContext context, Point center)
   {
      var pen = new Pen(_appearance.IsDark ? Brushes.Black : Brushes.White, _appearance.Scaled(1.6));
      var (across, down) = (new Vector(_appearance.Scaled(4), 0), new Vector(0, _appearance.Scaled(4)));
      DrawDot(context, center, TableHandles.Radius, Accent);
      context.DrawLine(pen, center - across, center + across);
      context.DrawLine(pen, center - down, center + down);
   }

   ///<summary>Two rows of three dots, along the edge that the handle is at.</summary>
   void DrawGrip(DrawingContext context, TableHandle handle, IBrush brush)
   {
      foreach(var along in new[] { -1, 0, 1 })
         foreach(var across in new[] { -0.5, 0.5 })
         {
            var fromCenter = handle.IsForRow ? new Vector(across, along) : new Vector(along, across);
            DrawDot(context, handle.Center + fromCenter * _appearance.Scaled(4), radius: 1.2, brush);
         }
   }

   ///<param name="context">What to draw it in.</param>
   ///<param name="center">The middle of it.</param>
   ///<param name="radius">How large it is where text has a font size of 14.</param>
   ///<param name="brush">Its colour.</param>
   void DrawDot(DrawingContext context, Point center, double radius, IBrush brush) => context.DrawEllipse(brush, null, center, _appearance.Scaled(radius), _appearance.Scaled(radius));
}
