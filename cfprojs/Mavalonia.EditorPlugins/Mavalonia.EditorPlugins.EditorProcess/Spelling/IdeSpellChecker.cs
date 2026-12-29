using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls.SpellChecking;

namespace Mavalonia.EditorPlugins.EditorProcess.Spelling;

///<summary>The spell checker of the IDE, for the words in one editor. The IDE is asked with a message, and answers with another once it knows.</summary>
sealed class IdeSpellChecker : ISpellChecker
{
   readonly int _editor;
   readonly Action<MessageToIde> _tellTheIde;

   ///<summary>What the IDE hasn't answered yet, by the number of the question.</summary>
   readonly Dictionary<int, TaskCompletionSource<IReadOnlyList<string>>> _awaitedAnswers = [];

   int _latestQuestion;

   ///<param name="editor">The number that the IDE has given the editor.</param>
   ///<param name="tellTheIde">Sends a message to the IDE.</param>
   internal IdeSpellChecker(int editor, Action<MessageToIde> tellTheIde)
   {
      _editor = editor;
      _tellTheIde = tellTheIde;
   }

   public event EventHandler? Changed;

   public async Task<IReadOnlyCollection<string>> FindMisspelled(IReadOnlyCollection<string> words) => await Ask(question => new MessageToIde.FindMisspelled(_editor, question, [..words]));

   public Task<IReadOnlyList<string>> GetSuggestions(string misspelledWord) => Ask(question => new MessageToIde.GetSuggestions(_editor, question, misspelledWord));

   ///<summary>The IDE tells once the word is in a dictionary, which may be after it has asked the user in which: see <see cref="TellThatTheDictionariesHaveChanged"/>.</summary>
   public Task AddToDictionary(string word)
   {
      _tellTheIde(new MessageToIde.AddToDictionary(_editor, word));
      return Task.CompletedTask;
   }

   internal void TakeIn(MessageFromIde.Words answer)
   {
      _awaitedAnswers.Remove(answer.Question, out var awaited);
      awaited!.SetResult(answer.Answer);
   }

   internal void TellThatTheDictionariesHaveChanged() => Changed?.Invoke(this, EventArgs.Empty);

   Task<IReadOnlyList<string>> Ask(Func<int, MessageToIde> createQuestion)
   {
      var question = ++_latestQuestion;
      var answer = new TaskCompletionSource<IReadOnlyList<string>>(TaskCreationOptions.RunContinuationsAsynchronously);
      _awaitedAnswers.Add(question, answer);
      _tellTheIde(createQuestion(question));
      return answer.Task;
   }
}
