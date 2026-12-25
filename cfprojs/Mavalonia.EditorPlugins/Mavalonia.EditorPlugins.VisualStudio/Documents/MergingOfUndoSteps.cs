using Microsoft.VisualStudio.Text.Operations;

namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<summary>Has Visual Studio undo together the changes next to each other that are of one <see cref="UndoStep"/>.</summary>
sealed class MergingOfUndoSteps(UndoStep undoStep) : IMergeTextUndoTransactionPolicy
{
   readonly UndoStep _undoStep = undoStep;

   public bool TestCompatiblePolicy(IMergeTextUndoTransactionPolicy other) => other is MergingOfUndoSteps merging && merging._undoStep == _undoStep;

   public bool CanMerge(ITextUndoTransaction newTransaction, ITextUndoTransaction oldTransaction) => true;

   public void PerformTransactionMerge(ITextUndoTransaction existingTransaction, ITextUndoTransaction newTransaction)
   {
      foreach(var primitive in newTransaction.UndoPrimitives) existingTransaction.UndoPrimitives.Add(primitive);
   }
}
