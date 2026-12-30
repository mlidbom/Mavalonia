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
[JsonDerivedType(typeof(Words), "words")]
[JsonDerivedType(typeof(DictionariesChanged), "dictionariesChanged")]
[JsonDerivedType(typeof(Appearance), "appearance")]
[JsonDerivedType(typeof(MaxLineLength), "maxLineLength")]
[JsonDerivedType(typeof(MaxDiffLines), "maxDiffLines")]
[JsonDerivedType(typeof(FirstStrokes), "firstStrokes")]
[JsonDerivedType(typeof(AwaitSecondStroke), "awaitSecondStroke")]
abstract record MessageFromIde
{
   ///<summary>What concerns the editor in one tab of the IDE.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   internal abstract record ToAnEditor(int Editor) : MessageFromIde;

   ///<summary>Make an editor of the text of the IDE's document. It isn't seen before it's told to <see cref="Show"/> itself.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Text">The text of the document.</param>
   ///<param name="LineBreak">The line break that edits are to write: <c>\n</c> or <c>\r\n</c>. Those that the document has stay as they are, also when they're others.</param>
   ///<param name="Folder">The full path of the folder that the document's file is in, which the paths in the document go on from, such as those of the files that it includes code from. Null when the file isn't in a folder of the file system.</param>
   internal sealed record Open(int Editor, string Text, string LineBreak, string? Folder = null) : ToAnEditor(Editor);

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

   ///<summary>Answers a <see cref="MessageToIde.FindMisspelled"/> or a <see cref="MessageToIde.GetSuggestions"/>. The IDE may answer later, and in another order than it was asked in.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Question">The number of the question.</param>
   ///<param name="Answer">The misspelled words, or the suggestions, the most likely first.</param>
   internal sealed record Words(int Editor, int Question, IReadOnlyList<string> Answer) : ToAnEditor(Editor);

   ///<summary>Words that were misspelled may be right now, or the other way around, such as after a <see cref="MessageToIde.AddToDictionary"/>. The editor asks about its words anew.</summary>
   internal sealed record DictionariesChanged(int Editor) : ToAnEditor(Editor);

   ///<summary>What the text editors of the IDE look like, for the editors to look like them. Until it's told, they look like nothing in particular.</summary>
   ///<param name="IsDark">Whether text is light on a dark background.</param>
   ///<param name="Background">The colour behind text, such as <c>#1E1F22</c>.</param>
   ///<param name="Foreground">The colour of text.</param>
   ///<param name="FontSize">The size of the font, in pixels on a monitor with a scale of 100%.</param>
   internal sealed record Appearance(bool IsDark, string Background, string Foreground, double FontSize) : MessageFromIde;

   ///<summary>About how many characters long a line of text may be in the rendered view of every editor, however wide its tab is. Until it's told, there is no limit.</summary>
   ///<param name="Characters">Null when there is no limit.</param>
   internal sealed record MaxLineLength(int? Characters = null) : MessageFromIde;

   ///<summary>As many lines as a diff that is shown side by side is high at most, in every editor: one with more is scrolled. Until it's told, it's what the editor has by itself.</summary>
   ///<param name="Lines">Null when there is no limit.</param>
   internal sealed record MaxDiffLines(int? Lines = null) : MessageFromIde;

   ///<summary>The key strokes that shortcuts of two strokes start with.</summary>
   internal sealed record FirstStrokes(IReadOnlyList<KeyStroke> Strokes) : MessageFromIde;

   ///<summary>Whether the IDE waits for the second stroke of a shortcut: every key pressed meanwhile is for the IDE. It's told after each key that the IDE was given.</summary>
   internal sealed record AwaitSecondStroke(bool IsAwaited) : MessageFromIde;
}
