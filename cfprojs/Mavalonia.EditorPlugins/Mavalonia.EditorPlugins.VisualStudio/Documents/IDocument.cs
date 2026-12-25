using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<summary>The text of a file that is open in Visual Studio. All the tabs that the file is open in show it, text editors too.</summary>
interface IDocument
{
   string Text { get; }

   ///<summary>The line break that is to be written in it, <c>\n</c> or <c>\r\n</c>.</summary>
   string LineBreak { get; }

   ///<summary>The full path of the folder that its file is in. Null when it has none.</summary>
   string? Folder { get; }

   ///<summary>Raised right after the text has changed, other than by <see cref="TryToReplace"/>.</summary>
   event Action<DocumentChange> Changed;

   ///<summary>Makes <paramref name="replacements"/>, each on the text that those before it have left.</summary>
   ///<param name="replacements">What to change.</param>
   ///<param name="undoStep">The same for changes next to each other that one undo is to undo together.</param>
   ///<returns>Whether all are made. Visual Studio doesn't let a text change whose file can't be written, unless the user says so.</returns>
   bool TryToReplace(IReadOnlyList<Replacement> replacements, UndoStep undoStep);
}
