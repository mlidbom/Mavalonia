using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Mavalonia.Markdown.Controls.Help;
using Mavalonia.Markdown.Controls.Menus;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Editing.Tables;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>Tells a person what they can do with a table, in tooltips: what its handle does that the pointer is on, or which keys there are in its cell that the pointer is on.</summary>
class TableTips
{
   static readonly TimeSpan DelayAtAHandle = TimeSpan.FromSeconds(0.4);

   ///<summary>Longer, as the pointer often lies over a table while a person reads it, and the tip hides some of that.</summary>
   static readonly TimeSpan DelayAtACell = TimeSpan.FromSeconds(1);

   const double FaintOpacity = 0.65;

   readonly RenderedEditorView _view;
   readonly PointerTip _tip;
   readonly TableGestures _gestures;

   internal TableTips(RenderedEditorView view)
   {
      _view = view;
      _tip = new PointerTip(view);
      _gestures = new TableGestures(view);
   }

   ///<param name="handle">The handle that the pointer is on. Null when it's on none.</param>
   ///<param name="cell">The cell that the pointer is on. Null when it's on none.</param>
   ///<param name="point">Where the pointer is.</param>
   internal void PointAt(TableHandle? handle, TableCell? cell, Point point)
   {
      if(handle is {} pointed) _tip.PointAt((pointed.Kind, pointed.Index), point, stays: true, DelayAtAHandle, () => TipOf(pointed));
      else if(cell is not null) _tip.PointAt((cell.Row, cell.Column), point, stays: false, DelayAtACell, () => TipOf(cell));
      else _tip.PointAtNothing();
   }

   ///<inheritdoc cref="PointerTip.PointAtNothing"/>
   internal void PointAtNothing() => _tip.PointAtNothing();

   ///<inheritdoc cref="PointerTip.Hide"/>
   internal void Hide() => _tip.Hide();

   Control TipOf(TableHandle handle)
   {
      var (text, gesture) = handle.Kind switch
      {
         TableHandleKind.InsertRow => ("Insert row here", _gestures.Get(handle.Index == 0 ? CellSide.Above : CellSide.Below)),
         TableHandleKind.InsertColumn => ("Insert column here", _gestures.Get(handle.Index == 0 ? CellSide.Left : CellSide.Right)),
         TableHandleKind.MoveRow => ("Drag to move row", null),
         TableHandleKind.MoveColumn => ("Drag to move column", null),
         _ => throw new ArgumentOutOfRangeException(nameof(handle), handle.Kind, null)
      };

      var tip = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 12, Children = { new TextBlock { Text = text } } };
      if(gesture is not null) tip.Children.Add(new TextBlock { Text = gesture.ToPlatformText(), Opacity = FaintOpacity });
      return tip;
   }

   Control TipOf(TableCell cell)
   {
      var entries = EntriesOf(cell).OfType<HelpEntry>().ToList();
      var tip = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto"), ColumnSpacing = 16, RowSpacing = 3 };
      foreach(var (row, entry) in entries.Index())
      {
         tip.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
         tip.Children.Add(new TextBlock { Text = entry.Action, Opacity = FaintOpacity, [Grid.RowProperty] = row });
         tip.Children.Add(new TextBlock { Text = entry.Way, [Grid.RowProperty] = row, [Grid.ColumnProperty] = 1 });
      }

      return tip;
   }

   IEnumerable<HelpEntry?> EntriesOf(TableCell cell)
   {
      var table = cell.Table;
      yield return new HelpEntry(cell == table.LastCell ? "Add a row" : "Next cell", new KeyGesture(Key.Tab).ToPlatformText());
      yield return HelpEntry.Of(cell.Row == table.LastCell.Row ? "Leave the table" : "Cell below", _view.StartNewBlockGesture?.ToPlatformText());
      yield return HelpEntry.Of("Insert row or column", _gestures.Description);
      if(HasOurMenu) yield return new HelpEntry("All that can be done here", "Right click");
   }

   ///<summary>Whether the right button opens our menu, and not another that the application has given the editor, or none.</summary>
   bool HasOurMenu => _view.FindLogicalAncestorOfType<MarkdownEditor>()?.ContextFlyout is MenuOfAMarkdownEditor;
}
