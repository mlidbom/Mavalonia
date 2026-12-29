using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications;

///<summary>An IDE with one document and one editor of it. It does with the messages what a plugin of a real one does, and gets and gives each only when it's told to, so that others can be on their way meanwhile.</summary>
sealed class SimulatedIde
{
   internal const int Editor = 7;

   readonly Queue<MessageToIde> _toIt = [];
   readonly Queue<MessageFromIde> _fromIt = [];
   int _changes;
   int _editsMade;

   internal SimulatedIde(string text) => Text = text;

   ///<summary>The text of its document.</summary>
   internal string Text { get; private set; }

   ///<summary>The words that its spell checker takes for misspelled, each with what it suggests.</summary>
   internal Dictionary<string, IReadOnlyList<string>> Misspelled { get; } = new() { ["teh"] = ["the", "ten"] };

   ///<summary>The words that it was asked about.</summary>
   internal List<string> WordsAskedAbout { get; } = [];

   ///<summary>All that it was told, but for edits and questions about words.</summary>
   internal List<MessageToIde> Heard { get; } = [];

   ///<summary>The undo step of each edit that it has made in its document.</summary>
   internal List<int> UndoSteps { get; } = [];

   internal void Send(MessageToIde message) => _toIt.Enqueue(message);

   internal bool HasMessagesToTakeIn => _toIt.Count > 0;
   internal bool HasMessagesToGive => _fromIt.Count > 0;

   internal MessageFromIde NextMessage() => _fromIt.Dequeue();

   ///<summary>Changes its document other than by an edit of the editor.</summary>
   internal void Change(Replacement replacement, bool isUndo = false)
   {
      Text = Text.With([replacement]);
      _changes++;
      _fromIt.Enqueue(new MessageFromIde.Change(Editor, _editsMade, [replacement], isUndo));
   }

   internal void TakeInTheNextMessage()
   {
      var message = _toIt.Dequeue();
      message.Editor.Must().Be(Editor);
      switch(message)
      {
         case MessageToIde.Edit edit: Make(edit); break;
         case MessageToIde.FindMisspelled question: _fromIt.Enqueue(FindMisspelled(question)); break;
         case MessageToIde.GetSuggestions question: _fromIt.Enqueue(new MessageFromIde.Words(Editor, question.Question, Misspelled[question.Word])); break;
         case MessageToIde.AddToDictionary added: AddToDictionary(added.Word); break;
         default: Heard.Add(message); break;
      }
   }

   MessageFromIde.Words FindMisspelled(MessageToIde.FindMisspelled question)
   {
      WordsAskedAbout.AddRange(question.Words);
      return new MessageFromIde.Words(Editor, question.Question, [..question.Words.Where(Misspelled.ContainsKey)]);
   }

   void AddToDictionary(string word)
   {
      Misspelled.Remove(word);
      _fromIt.Enqueue(new MessageFromIde.DictionariesChanged(Editor));
   }

   void Make(MessageToIde.Edit edit)
   {
      if(edit.ChangesBefore != _changes) return;

      Text = Text.With(edit.Replacements);
      UndoSteps.Add(edit.UndoStep);
      _editsMade++;
      _fromIt.Enqueue(new MessageFromIde.Confirm(Editor, _editsMade));
   }

   ///<summary>Refuses the next edit, such as in a file that can't be written.</summary>
   internal void RefuseTheNextEdit()
   {
      _toIt.Dequeue();
      _changes++;
      _fromIt.Enqueue(new MessageFromIde.Reset(Editor, Text));
   }
}
