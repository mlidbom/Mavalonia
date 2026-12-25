extern alias Extension;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Texts;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Documents;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Documents;

///<summary>A document that isn't Visual Studio's.</summary>
sealed class DocumentInMemory(string text) : IDocument
{
   public string Text { get; private set; } = text;

   public string LineBreak { get; init; } = "\n";

   public string? Folder { get; init; }

   public event Action<DocumentChange>? Changed;

   ///<summary>Whether its file can be written.</summary>
   internal bool IsWritable { private get; set; } = true;

   ///<summary>The undo step of each time that <see cref="TryToReplace"/> has replaced something.</summary>
   internal List<UndoStep> UndoSteps { get; } = [];

   public bool TryToReplace(IReadOnlyList<Replacement> replacements, UndoStep undoStep)
   {
      if(!IsWritable) return false;

      Replace(replacements);
      UndoSteps.Add(undoStep);
      return true;
   }

   ///<summary>Changes it as a text editor does that shows it too.</summary>
   internal void Change(Replacement replacement, bool isUndo = false)
   {
      Replace([replacement]);
      Changed?.Invoke(new DocumentChange([replacement], isUndo));
   }

   void Replace(IEnumerable<Replacement> replacements) => Text = replacements.Aggregate(Text, (text, it) => text.Remove(it.Offset, it.RemovedLength).Insert(it.Offset, it.Inserted));
}
