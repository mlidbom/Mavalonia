namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>Why a person can't use the <see cref="DiagramEditor"/>.</summary>
///<param name="Kind">What has happened.</param>
///<param name="Details">What the system reported about it. Null when that is nothing.</param>
record DiagramEditorFailure(DiagramEditorFailureKind Kind, string? Details = null);
