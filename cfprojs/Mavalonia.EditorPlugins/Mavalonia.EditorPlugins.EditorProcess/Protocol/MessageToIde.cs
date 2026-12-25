using System.Text.Json.Serialization;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

///<summary>What the editor process tells the IDE.</summary>
///<param name="Editor">The number that the IDE has given the editor.</param>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Edit), "edit")]
[JsonDerivedType(typeof(Focused), "focused")]
[JsonDerivedType(typeof(Key), "key")]
abstract record MessageToIde(int Editor)
{
   ///<summary>The user has edited the text. The IDE makes the edit in its document, but only when <paramref name="ChangesBefore"/> is how many changes it has told the editor of. Otherwise it ignores the edit, which comes again once the editor has the change that it lacks.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="ChangesBefore">How many changes of the IDE's document the edited text had.</param>
   ///<param name="Replacements">What makes the edit, each on the text that those before it have left.</param>
   ///<param name="UndoStep">The same for edits next to each other that one undo is to undo together, such as text that is typed without a break.</param>
   internal sealed record Edit(int Editor, int ChangesBefore, IReadOnlyList<Replacement> Replacements, int UndoStep) : MessageToIde(Editor);

   ///<summary>The editor has got the keyboard focus, such as by a click in it.</summary>
   internal sealed record Focused(int Editor) : MessageToIde(Editor);

   ///<summary>The user has pressed or released a key that the editor doesn't use, which may be a shortcut of the IDE's.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="IsPressed">Whether the key is pressed, rather than released.</param>
   ///<param name="VirtualKey">The key, as Windows numbers it. For a modifier key, it says which of the two it is.</param>
   ///<param name="Character">What the key types without a modifier key in the user's keyboard layout. A letter from A to Z is in upper case. Null when it types nothing.</param>
   ///<param name="Control">Whether Ctrl is down, after a press or release of Ctrl itself.</param>
   ///<param name="Alt">Whether Alt is down, after a press or release of Alt itself.</param>
   ///<param name="Shift">Whether Shift is down, after a press or release of Shift itself.</param>
   ///<param name="Time">When the key was pressed or released, in milliseconds since 1970 in UTC. The IDE may be told later: a modifier key only once it's known to be for the IDE.</param>
   internal sealed record Key(int Editor, bool IsPressed, int VirtualKey, string? Character, bool Control, bool Alt, bool Shift, long Time) : MessageToIde(Editor);
}
