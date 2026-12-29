namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>A change that a person has made in a diagram.</summary>
///<param name="Source">The source of the diagram after it.</param>
///<param name="PreviousSource">The source that it was made in.</param>
///<param name="Number">Changes in a row with the same number are one edit to the person, such as those made while a label is typed.</param>
record DiagramEdit(string Source, string PreviousSource, int Number);
