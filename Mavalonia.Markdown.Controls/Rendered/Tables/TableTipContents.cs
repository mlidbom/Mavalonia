using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Mavalonia.Markdown.Controls.Help;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Editing.Tables;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>What the <see cref="TableTips"/> show, with the keys that are set on the view now.</summary>
class TableTipContents
{
   const double FaintOpacity = 0.65;

   readonly RenderedEditorView _view;
   readonly TableGestures _gestures;

   internal TableTipContents(RenderedEditorView view)
   {
      _view = view;
      _gestures = new TableGestures(view);
   }

   ///<summary>What <paramref name="handle"/> does, and the keys that do the same in the cell beside it.</summary>
   internal Control CreateFor(TableHandle handle)
   {
      var (text, gesture) = handle.Kind switch
      {
         TableHandleKind.InsertRow => ("Insert row here", _gestures.Get(handle.Index == 0 ? CellSide.Above : CellSide.Below)),
         TableHandleKind.InsertColumn => ("Insert column here", _gestures.Get(handle.Index == 0 ? CellSide.Left : CellSide.Right)),
         TableHandleKind.MoveRow => ("Drag to move row", null),
         TableHandleKind.MoveColumn => ("Drag to move column", null),
         _ => throw new ArgumentOutOfRangeException(nameof(handle), handle.Kind, null)
      };

      var tip = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Children = { new TextBlock { Text = text } } };
      if(gesture is not null) tip.Children.Add(new TextBlock { Text = gesture.ToPlatformText(), Opacity = FaintOpacity });
      return tip;
   }

   ///<summary>What a person can do in <paramref name="cell"/>, and how: a line for each.</summary>
   internal Control CreateFor(TableCell cell)
   {
      var tip = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto"), ColumnSpacing = 16, RowSpacing = 3 };
      foreach(var (row, entry) in GetEntries(cell).OfType<HelpEntry>().Index())
      {
         tip.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
         tip.Children.Add(new TextBlock { Text = entry.Action, Opacity = FaintOpacity, [Grid.RowProperty] = row });
         tip.Children.Add(new TextBlock { Text = entry.Way, [Grid.RowProperty] = row, [Grid.ColumnProperty] = 1 });
      }

      return tip;
   }

   ///<summary>Null for what there is no way to do.</summary>
   IEnumerable<HelpEntry?> GetEntries(TableCell cell)
   {
      var table = cell.Table;
      yield return new HelpEntry(cell == table.LastCell ? "Add a row" : "Next cell", new KeyGesture(Key.Tab).ToPlatformText());
      yield return HelpEntry.CreateOrNull(table.CellBelow(cell) is null ? "Leave the table" : "Cell below", _view.StartNewBlockGesture?.ToPlatformText());
      yield return HelpEntry.CreateOrNull("Insert row or column", _gestures.Description);
      if(_view.FindLogicalAncestorOfType<MarkdownEditor>()?.HasOurMenu == true) yield return new HelpEntry("All that can be done here", "Right click");
   }
}
