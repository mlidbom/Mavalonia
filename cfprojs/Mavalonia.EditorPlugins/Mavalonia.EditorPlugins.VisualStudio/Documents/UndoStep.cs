namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<summary>What one undo undoes.</summary>
///<param name="Editor">The number of the editor that the changes were made in.</param>
///<param name="Number">That which the editor process has given the step.</param>
sealed record UndoStep(int Editor, int Number);
