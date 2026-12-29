using System.Text.Json.Serialization;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

///<summary>What the editor process tells the IDE.</summary>
///<param name="Editor">The number that the IDE has given the editor.</param>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Edit), "edit")]
[JsonDerivedType(typeof(Focused), "focused")]
[JsonDerivedType(typeof(Key), "key")]
[JsonDerivedType(typeof(MouseButton), "mouseButton")]
[JsonDerivedType(typeof(OpenFile), "openFile")]
[JsonDerivedType(typeof(OpenWebPage), "openWebPage")]
[JsonDerivedType(typeof(FindMisspelled), "findMisspelled")]
[JsonDerivedType(typeof(GetSuggestions), "getSuggestions")]
[JsonDerivedType(typeof(AddToDictionary), "addToDictionary")]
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

   ///<summary>The user has clicked with a button of the mouse that the editor doesn't use, which may be a shortcut of the IDE's.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Button">4 for the button that goes back in a browser, 5 for the one that goes forward.</param>
   internal sealed record MouseButton(int Editor, int Button) : MessageToIde(Editor);

   ///<summary>The user has asked for the file that a link leads to. The document may have been written by anyone, so the IDE must only show the file, and never have another program open it: that could run it.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Path">The path on this machine, in full or from the folder of the document. There may be no such file.</param>
   ///<param name="Line">The line to go to, where the first is 1. Null when the link doesn't say.</param>
   ///<param name="LastLine">The last of the lines to select, from <paramref name="Line"/> on, with what is folded in them unfolded. Null when the link leads to no more than a place.</param>
   internal sealed record OpenFile(int Editor, string Path, int? Line, int? LastLine) : MessageToIde(Editor);

   ///<summary>The user has asked for the web page that a link leads to.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Address">Starts with <c>http:</c> or <c>https:</c>.</param>
   internal sealed record OpenWebPage(int Editor, string Address) : MessageToIde(Editor);

   ///<summary>Asks which of <paramref name="Words"/> are misspelled. <see cref="MessageFromIde.Words"/> answers it.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Question">The number of the question, which the answer has too. Each question of an editor has another.</param>
   ///<param name="Words">The words, as they're written in the document.</param>
   internal sealed record FindMisspelled(int Editor, int Question, IReadOnlyList<string> Words) : MessageToIde(Editor);

   ///<summary>Asks what <paramref name="Word"/>, which is misspelled, may have been meant to be. <see cref="MessageFromIde.Words"/> answers it.</summary>
   ///<param name="Editor">The number that the IDE has given the editor.</param>
   ///<param name="Question">The number of the question, which the answer has too.</param>
   ///<param name="Word">The word, as it's written in the document.</param>
   internal sealed record GetSuggestions(int Editor, int Question, string Word) : MessageToIde(Editor);

   ///<summary>The user has said that <paramref name="Word"/> is right. The IDE puts it in the dictionary that it's configured to, or asks the user in which, and tells of it with <see cref="MessageFromIde.DictionariesChanged"/>.</summary>
   internal sealed record AddToDictionary(int Editor, string Word) : MessageToIde(Editor);
}
