using System.Text.Json.Serialization;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

///<summary>What the IDE tells the editor process.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Open), "open")]
[JsonDerivedType(typeof(Show), "show")]
[JsonDerivedType(typeof(Hide), "hide")]
[JsonDerivedType(typeof(Fit), "fit")]
[JsonDerivedType(typeof(Focus), "focus")]
[JsonDerivedType(typeof(Close), "close")]
[JsonDerivedType(typeof(Change), "change")]
[JsonDerivedType(typeof(Confirm), "confirm")]
[JsonDerivedType(typeof(Reset), "reset")]
[JsonDerivedType(typeof(FirstStrokes), "firstStrokes")]
[JsonDerivedType(typeof(AwaitSecondStroke), "awaitSecondStroke")]
abstract record MessageFromIde
{
   ///<summary>What concerns the editor in one tab of the IDE.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   internal abstract record ToAnEditor(int Editor) : MessageFromIde;

   ///<summary>Make an editor of <paramref name="Text"/>, the text of the IDE's document. It isn't seen before it's told to <see cref="Show"/> itself.</summary>
   internal sealed record Open(int Editor, string Text) : ToAnEditor(Editor);

   ///<summary>Fill <paramref name="Window"/>, a window of the IDE.</summary>
   internal sealed record Show(int Editor, long Window) : ToAnEditor(Editor);

   ///<summary>Leave the window of the IDE, which is about to be destroyed. The editor may be told to <see cref="Show"/> itself in another later.</summary>
   internal sealed record Hide(int Editor) : ToAnEditor(Editor);

   ///<summary>Fill the window of the IDE again: its size has changed, or the scale of its monitor.</summary>
   internal sealed record Fit(int Editor) : ToAnEditor(Editor);

   ///<summary>Take the keyboard focus.</summary>
   internal sealed record Focus(int Editor) : ToAnEditor(Editor);

   internal sealed record Close(int Editor) : ToAnEditor(Editor);

   ///<summary>The IDE's document has changed, other than by an <see cref="MessageToIde.Edit"/> of this editor.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="EditsBefore">How many edits of this editor the document had when it changed.</param>
   ///<param name="Replacements">What makes the change, each on the text that those before it have left.</param>
   ///<param name="IsUndo">Whether the user made it by undoing or redoing, so that the caret is to go to it.</param>
   internal sealed record Change(int Editor, int EditsBefore, IReadOnlyList<Replacement> Replacements, bool IsUndo) : ToAnEditor(Editor);

   ///<summary>The IDE's document now has the first <paramref name="Edits"/> edits of this editor.</summary>
   internal sealed record Confirm(int Editor, int Edits) : ToAnEditor(Editor);

   ///<summary>The IDE can't make an edit in its document, such as in a file that can't be written. The text is to be <paramref name="Text"/>, that of the document. It counts as a <see cref="Change"/>.</summary>
   internal sealed record Reset(int Editor, string Text) : ToAnEditor(Editor);

   ///<summary>The key strokes that shortcuts of two strokes start with.</summary>
   internal sealed record FirstStrokes(IReadOnlyList<KeyStroke> Strokes) : MessageFromIde;

   ///<summary>Whether the IDE waits for the second stroke of a shortcut: every key pressed meanwhile is for the IDE. It's told after each key that the IDE was given.</summary>
   internal sealed record AwaitSecondStroke(bool IsAwaited) : MessageFromIde;
}
