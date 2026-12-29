using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<summary>Visual Studio's end of what keeps the text of an editor the same as that of the document, though both may change at once.</summary>
///<remarks>
/// It makes an edit of the editor only when the edit was made on the very text that the document has. Otherwise, it ignores the edit:<br/>
/// the editor process has yet to take in a change of the document, and sends the edit again after that, rebased onto it.
///</remarks>
sealed class SynchronizedDocument : IDisposable
{
   readonly IDocument _document;
   readonly int _editor;
   readonly Action<MessageFromIde> _send;

   ///<summary>How many changes of the document the editor was told of.</summary>
   int _changes;

   ///<summary>How many edits of the editor were made in the document.</summary>
   int _edits;

   internal SynchronizedDocument(IDocument document, int editor, Action<MessageFromIde> send)
   {
      _document = document;
      _editor = editor;
      _send = send;
      _document.Changed += TellOf;
   }

   public void Dispose() => _document.Changed -= TellOf;

   ///<summary>Has the editor process make an editor of the text that the document has now, such as after the process has ended and another was started.</summary>
   internal void Open()
   {
      _changes = 0;
      _edits = 0;
      _send(new MessageFromIde.Open(_editor, _document.Text, _document.LineBreak, _document.Folder, ChecksSpelling: true));
   }

   void TellOf(DocumentChange change)
   {
      _changes++;
      _send(new MessageFromIde.Change(_editor, _edits, change.Replacements, change.IsUndo));
   }

   internal void Make(MessageToIde.Edit edit)
   {
      if(edit.ChangesBefore != _changes) return;

      if(_document.TryToReplace(edit.Replacements, new UndoStep(_editor, edit.UndoStep)))
      {
         _edits++;
         _send(new MessageFromIde.Confirm(_editor, _edits));
      }
      else
      {
         _changes++;
         _send(new MessageFromIde.Reset(_editor, _document.Text));
      }
   }
}
