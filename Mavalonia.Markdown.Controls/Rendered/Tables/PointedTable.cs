using Avalonia;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Tables;

///<summary>The table that the pointer is at, or, while one of its handles is pressed, that the handle is of, wherever the pointer is.</summary>
///<param name="Handles">Its handles.</param>
///<param name="Pointer">Where the pointer is, in the view.</param>
///<param name="PressedHandle">The handle that the button is pressed on. Null when it isn't.</param>
sealed record PointedTable(TableHandles Handles, Point Pointer, TableHandle? PressedHandle)
{
   ///<summary>Null when there is no table at <paramref name="pointer"/> in <paramref name="layout"/>, nor one with its handles there.</summary>
   internal static PointedTable? Find(DocumentLayout layout, Point pointer, MarkdownAppearance appearance) =>
      layout.FindTable(pointer, appearance.Scaled(TableHandles.Margin)) is {} table ? new PointedTable(new TableHandles(table, appearance), pointer, PressedHandle: null) : null;

   internal Table Table => Handles.Layout.Table;

   ///<summary>The handle that is pressed, or else that the pointer is on. Null when there is none.</summary>
   internal TableHandle? Handle => PressedHandle ?? Handles.Find(Pointer);

   ///<summary>Whether a person is moving a row or a column of it.</summary>
   internal bool IsDragged => PressedHandle is { IsForInsertion: false };

   ///<summary>Whether <paramref name="layout"/> has it: where the document or its looks have changed since, it doesn't.</summary>
   internal bool IsIn(DocumentLayout layout) => layout.HasTable(Handles.Layout);
}
