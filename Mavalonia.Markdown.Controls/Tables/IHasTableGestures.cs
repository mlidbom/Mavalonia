using Avalonia.Input;
using Mavalonia.Markdown.Controls.Rendered;

namespace Mavalonia.Markdown.Controls.Tables;

///<summary>
/// What the keys that insert rows and columns in a table are set on: a <see cref="MarkdownEditor"/>, where the application sets them,<br/>
/// and its <see cref="RenderedEditorView"/>, which is bound to the editor's.
///</summary>
interface IHasTableGestures
{
   ///<inheritdoc cref="MarkdownEditor.InsertRowAboveGesture"/>
   KeyGesture? InsertRowAboveGesture { get; }

   ///<inheritdoc cref="MarkdownEditor.InsertRowBelowGesture"/>
   KeyGesture? InsertRowBelowGesture { get; }

   ///<inheritdoc cref="MarkdownEditor.InsertColumnLeftGesture"/>
   KeyGesture? InsertColumnLeftGesture { get; }

   ///<inheritdoc cref="MarkdownEditor.InsertColumnRightGesture"/>
   KeyGesture? InsertColumnRightGesture { get; }
}
