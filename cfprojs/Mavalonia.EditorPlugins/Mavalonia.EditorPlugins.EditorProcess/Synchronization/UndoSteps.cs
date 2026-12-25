using AvaloniaEdit.Document;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Synchronization;

///<summary>Numbers what one undo is to undo, for the IDE, whose document has the undo of the text.</summary>
///<remarks>
/// The rendered view of an editor decides what belongs together, such as text typed without a break, and marks it on the <see cref="UndoStack"/>, which itself needn't keep anything to undo.<br/>
/// The source view marks nothing. There, what is typed belongs to what was typed just before it.
///</remarks>
sealed class UndoSteps
{
   readonly UndoStack _undoStack;
   object? _typingWithoutABreak;
   int? _endOfWhatIsTyped;
   int _step;

   internal UndoSteps(UndoStack undoStack) => _undoStack = undoStack;

   ///<summary>To be asked once for each edit, right after it's made.</summary>
   ///<param name="changes">What the edit changes, each on the text that those before it have left.</param>
   internal int StepOfTheLastEdit(IReadOnlyList<TextChange> changes)
   {
      var typing = _undoStack.LastGroupDescriptor;
      var typed = CharacterTypedBy(changes);
      var goesOnTyping = typing is not null ? typing == _typingWithoutABreak : typed is not null && typed.Value.Offset == _endOfWhatIsTyped;
      if(!goesOnTyping) _step++;

      _typingWithoutABreak = typing;
      _endOfWhatIsTyped = typed is {} character ? character.Offset + character.Inserted.Length : null;
      return _step;
   }

   ///<summary>Has what is typed next undone apart from what was typed until now, such as after a change of the IDE's document.</summary>
   internal void EndTyping() => _endOfWhatIsTyped = null;

   ///<summary>Null when they do anything else than insert one character that isn't a line break.</summary>
   static Replacement? CharacterTypedBy(IReadOnlyList<TextChange> changes)
   {
      var replacements = changes.SelectMany(it => it.InSequence).Take(2).ToList();
      return replacements is [{ RemovedLength: 0, Inserted: [not ('\r' or '\n')] } typed] ? typed : null;
   }
}
