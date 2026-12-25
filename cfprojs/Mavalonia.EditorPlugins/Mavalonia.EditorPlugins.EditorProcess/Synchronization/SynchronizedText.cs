using AvaloniaEdit.Document;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Synchronization;

///<summary>Keeps the text of an editor the same as that of the IDE's document, though both may change at once.</summary>
///<remarks>
/// The IDE makes an edit in its document only when the edit was made on the very text that is there. Otherwise, a change of the document is on its way here:<br/>
/// once it comes, the edits that the IDE hasn't confirmed are rebased onto it and sent again. So nothing that is typed is lost, and the two texts end up the same.
///</remarks>
sealed class SynchronizedText : IDisposable
{
   readonly TextDocument _text;
   readonly string _lineBreak;
   readonly Action<UnconfirmedEdit, int> _send;
   readonly UndoSteps _undoSteps;

   ///<summary>Those that the IDE may not have made in its document yet, or may have ignored, in the order that they were made.</summary>
   readonly Queue<UnconfirmedEdit> _unconfirmed = [];

   ///<summary>The text before the edit that is being made.</summary>
   ITextSource? _beforeTheEdit;

   ///<summary>What the edit that is being made has changed so far.</summary>
   readonly List<TextChange> _changesOfTheEdit = [];

   int _changesTakenIn;
   int _editsConfirmed;
   ///<summary>Whether what changes the text now is no edit of the user's, but done here.</summary>
   bool _isDoneHere;

   ///<param name="text">The text of the editor, which is that of the IDE's document at first.</param>
   ///<param name="lineBreak">The line break that edits are to write in the IDE's document.</param>
   ///<param name="send">Sends the IDE an edit, with how many of the changes of the IDE's document it was made on.</param>
   internal SynchronizedText(TextDocument text, string lineBreak, Action<UnconfirmedEdit, int> send)
   {
      _text = text;
      _lineBreak = lineBreak;
      _send = send;
      _undoSteps = new UndoSteps(text.UndoStack);
      _text.UpdateStarted += StartAnEdit;
      _text.Changed += AddToTheEdit;
      _text.UpdateFinished += FinishTheEdit;
   }

   public void Dispose()
   {
      _text.UpdateStarted -= StartAnEdit;
      _text.Changed -= AddToTheEdit;
      _text.UpdateFinished -= FinishTheEdit;
   }

   ///<summary>Tells that the first <paramref name="edits"/> edits of all that were made here are in the IDE's document.</summary>
   internal void Confirm(int edits)
   {
      for(; _editsConfirmed < edits; _editsConfirmed++) _unconfirmed.Dequeue();
   }

   ///<summary>Makes a change of the IDE's document here too.</summary>
   ///<param name="editsBefore">How many edits that were made here the document had when it changed.</param>
   ///<param name="replacements">What makes the change, each on the text that those before it have left.</param>
   ///<returns>Where the last of what changed ends.</returns>
   internal int TakeIn(int editsBefore, IReadOnlyList<Replacement> replacements)
   {
      Confirm(editsBefore);
      var end = 0;
      TakeInAChange(() => end = replacements.Select(it => Make(RebaseOntoTheUnconfirmed(TextChange.Of(it)))).LastOrDefault());
      foreach(var edit in _unconfirmed) _send(edit, _changesTakenIn);
      return end;
   }

   ///<summary>Makes the text that of the IDE's document, which can't have the edits that were made here.</summary>
   internal void Reset(string text)
   {
      _unconfirmed.Clear();
      TakeInAChange(() => Make(TextChange.Of(new Replacement(0, _text.TextLength, text))));
   }

   void TakeInAChange(Action make)
   {
      _changesTakenIn++;
      _undoSteps.EndTyping();
      ChangeHere(make);
   }

   void ChangeHere(Action make)
   {
      _isDoneHere = true;
      using(_text.RunUpdate()) make();
      _isDoneHere = false;
   }

   ///<summary>Rebases <paramref name="change"/> onto the unconfirmed edits, and each of those onto it. What is inserted at the same offset by both is first what the IDE's document has.</summary>
   TextChange RebaseOntoTheUnconfirmed(TextChange change)
   {
      foreach(var edit in _unconfirmed)
      {
         for(var at = 0; at < edit.Changes.Length; at++)
         {
            var edited = edit.Changes[at];
            edit.Changes[at] = edited.RebasedOnto(change, goesFirst: false);
            change = change.RebasedOnto(edited, goesFirst: true);
         }
      }

      return change;
   }

   ///<returns>Where the last of what changed ends.</returns>
   int Make(TextChange change)
   {
      var end = 0;
      foreach(var replacement in change.InSequence.SelectMany(it => LineDifferences.InParts(it, _text.GetText(it.Offset, it.RemovedLength)).Reverse()))
      {
         _text.Replace(replacement.Offset, replacement.RemovedLength, replacement.Inserted);
         end = Math.Max(end + replacement.Growth, replacement.Offset + replacement.Inserted.Length);
      }

      return end;
   }

   void StartAnEdit(object? sender, EventArgs e) => _beforeTheEdit = _text.CreateSnapshot();

   void AddToTheEdit(object? sender, DocumentChangeEventArgs change)
   {
      if(_isDoneHere) return;

      var replacement = new Replacement(change.Offset, change.RemovalLength, change.InsertedText.Text).Least(change.RemovedText.Text);
      if(!replacement.ChangesNothing) _changesOfTheEdit.Add(TextChange.Of(replacement));
   }

   void FinishTheEdit(object? sender, EventArgs e)
   {
      if(_isDoneHere || _changesOfTheEdit.Count == 0) return;

      var step = _undoSteps.StepOfTheLastEdit(_changesOfTheEdit);
      if(_changesOfTheEdit.Any(HasAnotherLineBreak)) WriteTheLineBreakOfTheIde();
      var edit = new UnconfirmedEdit([.._changesOfTheEdit], step);
      _changesOfTheEdit.Clear();
      _unconfirmed.Enqueue(edit);
      _send(edit, _changesTakenIn);
   }

   bool HasAnotherLineBreak(TextChange change) => change.InSequence.Any(it => WithTheLineBreakOfTheIde(it.Inserted) != it.Inserted);

   string WithTheLineBreakOfTheIde(string inserted) => inserted.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Replace("\n", _lineBreak, StringComparison.Ordinal);

   ///<summary>Has the edit write the line break that the IDE wants, in the text here too.</summary>
   ///<remarks>In a text without any, the source view of an editor writes that of Windows, and the rendered view a line feed. In one with several, it may be any of them.</remarks>
   void WriteTheLineBreakOfTheIde()
   {
      var (before, edited) = (_beforeTheEdit!.Text, _text.Text);
      var parts = LineDifferences.InParts(new Replacement(0, before.Length, edited), before)
                                 .Reverse()
                                 .Select(it => TextChange.Of(it with { Inserted = WithTheLineBreakOfTheIde(it.Inserted) }))
                                 .ToList();
      _changesOfTheEdit.Clear();
      _changesOfTheEdit.AddRange(parts);

      ChangeHere(() => Make(TextChange.Of(new Replacement(0, edited.Length, parts.SelectMany(it => it.InSequence).Aggregate(before, (text, it) => text.Remove(it.Offset, it.RemovedLength).Insert(it.Offset, it.Inserted))))));
   }
}
