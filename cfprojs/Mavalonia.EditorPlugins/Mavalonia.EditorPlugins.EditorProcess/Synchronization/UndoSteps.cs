using AvaloniaEdit.Document;

namespace Mavalonia.EditorPlugins.EditorProcess.Synchronization;

///<summary>Numbers what one undo is to undo, for the IDE, whose document has the undo of the text.</summary>
///<remarks>The editor of the text decides what belongs together, such as text typed without a break, and marks it on the <see cref="UndoStack"/>, which itself needn't keep anything to undo.</remarks>
sealed class UndoSteps
{
   readonly UndoStack _undoStack;
   object? _typingWithoutABreak;
   int _step;

   internal UndoSteps(UndoStack undoStack) => _undoStack = undoStack;

   ///<summary>To be asked once for each edit, right after it's made.</summary>
   internal int StepOfTheLastEdit()
   {
      var typing = _undoStack.LastGroupDescriptor;
      if(typing is null || typing != _typingWithoutABreak) _step++;
      _typingWithoutABreak = typing;
      return _step;
   }
}
