using Avalonia;
using Avalonia.Controls;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>Tells a person what they can do with a table, in tooltips: what its handle does that the pointer is on, or which keys there are in its cell that the pointer is on.</summary>
class TableTips
{
   static readonly TimeSpan HandleDelay = TimeSpan.FromSeconds(0.4);

   ///<summary>Longer, as the pointer often lies over a table while a person reads it, and the tip hides some of that.</summary>
   static readonly TimeSpan CellDelay = TimeSpan.FromSeconds(1);

   ///<summary>A hand on a mouse isn't still.</summary>
   const double MaxDistanceInCell = 4;

   readonly RenderedEditorView _view;
   readonly TableTipContents _contents;
   readonly PointerTip _tip;

   ///<param name="view">What shows the tables.</param>
   ///<param name="shownBy">The control that has the tips. It's another than <paramref name="view"/>, which the application may give a tip of its own.</param>
   internal TableTips(RenderedEditorView view, Control shownBy)
   {
      _view = view;
      _contents = new TableTipContents(view);
      _tip = new PointerTip(shownBy);
   }

   ///<param name="handle">The handle that the pointer is on. Null when it's on none.</param>
   ///<param name="cell">The cell that the pointer is on. Null when it's on none.</param>
   ///<param name="point">Where the pointer is.</param>
   internal void PointAt(TableHandle? handle, TableCell? cell, Point point)
   {
      if(handle is {} pointed) _tip.PointAt(CreateTarget(pointed), point);
      else if(cell is not null) _tip.PointAt(CreateTarget(cell), point);
      else _tip.PointAtNothing();
   }

   ///<summary>The tip stays wherever on the handle the pointer is.</summary>
   PointerTipTarget CreateTarget(TableHandle handle) => new((handle.Kind, handle.Index), MaxDistance: 2 * _view.Appearance.Scaled(TableHandles.Radius), HandleDelay, () => _contents.CreateFor(handle));

   PointerTipTarget CreateTarget(TableCell cell) => new((cell.Row, cell.Column), MaxDistanceInCell, CellDelay, () => _contents.CreateFor(cell));

   ///<inheritdoc cref="PointerTip.PointAtNothing"/>
   internal void PointAtNothing() => _tip.PointAtNothing();

   ///<inheritdoc cref="PointerTip.Hide"/>
   internal void Hide() => _tip.Hide();
}
