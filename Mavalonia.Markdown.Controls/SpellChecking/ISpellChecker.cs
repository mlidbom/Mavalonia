namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>
/// Knows which words are misspelled, and what they may have been meant to be. It's the application's own: Mavalonia has no dictionary.<br/>
/// With one as its <see cref="MarkdownEditor.SpellChecker"/>, a <see cref="MarkdownEditor"/> marks the misspelled words in it, and offers to correct them.
///</summary>
///<remarks>
/// The editor finds the words: it leaves out code, addresses, paths, and names such as <c>GitHub</c> and <c>file.cs</c>.<br/>
/// All of its methods are called on the UI thread, and may take their time, such as to ask another process. An exception in one surfaces on the dispatcher.<br/>
/// One spell checker can be that of any number of editors.
///</remarks>
public interface ISpellChecker
{
   ///<summary>Those of <paramref name="words"/> that are misspelled.</summary>
   ///<remarks>An editor asks about each word once, until <see cref="Changed"/> tells that the answers may be others.</remarks>
   ///<param name="words">Different words, as they're written: with their capitals, and with either kind of apostrophe, <c>'</c> or <c>’</c>.</param>
   Task<IReadOnlyCollection<string>> FindMisspelled(IReadOnlyCollection<string> words);

   ///<summary>What <paramref name="misspelledWord"/> may have been meant to be, the most likely first. The editor offers the first ten. Empty when nothing is like it.</summary>
   Task<IReadOnlyList<string>> GetSuggestions(string misspelledWord);

   ///<summary>Has <paramref name="word"/> be right from now on, also the next time that the application runs. <see cref="Changed"/> is to tell of it, for the editors to stop marking the word.</summary>
   Task AddToDictionary(string word);

   ///<summary>Tells that words that were misspelled may be right now, or the other way around, on any thread. The editors then ask about all of their words anew.</summary>
   event EventHandler? Changed;
}
