using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Task = System.Threading.Tasks.Task;

namespace Mavalonia.EditorPlugins.VisualStudio.Spelling;

///<summary>Answers what the editor process asks about the words of one document. For use on the UI thread, where the answers are sent too: none may follow once the editor is closed, or another process has it.</summary>
sealed class SpellingResponder
{
   readonly SpellChecker _spellChecker;
   readonly int _editor;
   readonly Action<MessageFromIde> _send;

   ///<summary>Whoever waits for the answers now: another object once nobody waits for those to the questions before.</summary>
   object _asker = new();

   ///<param name="spellChecker">The spell checker.</param>
   ///<param name="editor">The number of the editor.</param>
   ///<param name="send">Sends a message to the editor process.</param>
   internal SpellingResponder(SpellChecker spellChecker, int editor, Action<MessageFromIde> send)
   {
      _spellChecker = spellChecker;
      _editor = editor;
      _send = send;
   }

   ///<summary>To be done when the editor is closed, or is shown by another process than the one that has asked.</summary>
   internal void DropPendingQuestions() => _asker = new object();

   internal Task RespondAsync(MessageToIde.FindMisspelled question) => RespondAsync(question.Question, () => [..question.Words.Where(_spellChecker.IsMisspelled)]);
   internal Task RespondAsync(MessageToIde.GetSuggestions question) => RespondAsync(question.Question, () => _spellChecker.GetSuggestions(question.Word));

   ///<summary>Finds the answer off the UI thread: the first has to wait until the dictionaries are loaded.</summary>
   async Task RespondAsync(int question, Func<IReadOnlyList<string>> find)
   {
      var asker = _asker;
      var answer = await Task.Run(find);
      if(asker == _asker) _send(new MessageFromIde.Words(_editor, question, answer));
   }

   internal void AddToDictionary(string word) => _spellChecker.AddToDictionary(word);

   internal void NotifyDictionariesChanged() => _send(new MessageFromIde.DictionariesChanged(_editor));
}
