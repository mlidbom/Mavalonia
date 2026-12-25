using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<param name="Replacements">What makes the change, each on the text that those before it have left.</param>
///<param name="IsUndo">Whether the user made it by undoing or redoing.</param>
sealed record DocumentChange(IReadOnlyList<Replacement> Replacements, bool IsUndo);
