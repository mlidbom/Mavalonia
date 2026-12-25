using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Synchronization;

///<summary>An edit made here that the IDE hasn't said is in its document.</summary>
///<param name="Changes">What the edit changes, each on the text that those before it have left. They're rebased onto the changes of the IDE's document that come before the edit is confirmed.</param>
///<param name="UndoStep">The same for edits next to each other that one undo is to undo together.</param>
sealed record UnconfirmedEdit(TextChange[] Changes, int UndoStep)
{
   ///<summary>What makes the edit, each on the text that those before it have left.</summary>
   internal IReadOnlyList<Replacement> Replacements => [..Changes.SelectMany(it => it.InSequence)];
}
