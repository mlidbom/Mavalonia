using Avalonia;
using Avalonia.Threading;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.SpellChecking;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>
/// Checks the spelling of what is in a <see cref="MarkdownEditor"/> with its <see cref="MarkdownEditor.SpellChecker"/>, as it's written, and has both views mark the words that are misspelled, until it's disposed.<br/>
/// The word that a person is typing isn't checked before the caret leaves it.
///</summary>
///<remarks>Until it's disposed, the document and the spell checker keep the editor alive, and both may outlive it.</remarks>
sealed class SpellingCheck : IDisposable
{
   readonly MarkdownEditor _editor;
   readonly ISpellChecker _spellChecker;
   readonly TextDocument _document;
   readonly LatestEdit _latestEdit = new();
   readonly CheckableWordFinder _wordFinder = new();
   SpellingVerdicts _verdicts;

   ///<summary>The words to check in what is in the editor, as of when it was last looked at.</summary>
   IReadOnlyList<CheckableWord> _words = [];

   ///<summary>The one of <see cref="_words"/> that a person is typing. Null when they're typing none.</summary>
   CheckableWord? _wordBeingTyped;

   bool _isAboutToCheck;
   bool _isDisposed;

   internal SpellingCheck(MarkdownEditor editor, ISpellChecker spellChecker)
   {
      _editor = editor;
      _spellChecker = spellChecker;
      _document = editor.Document;
      _verdicts = new SpellingVerdicts(spellChecker);

      _document.Changed += FollowTheEdit;
      _editor.ShownOtherwise += CheckSoon;
      _editor.PropertyChanged += CheckSoonWhenOtherTextIsToBeChecked;
      _editor.SelectionChanged += CheckTheWordThatIsLeft;
      _spellChecker.Changed += AskAnew;
      CheckSoon();
   }

   ///<summary>Nothing is marked any more.</summary>
   public void Dispose()
   {
      _isDisposed = true;
      _document.Changed -= FollowTheEdit;
      _editor.ShownOtherwise -= CheckSoon;
      _editor.PropertyChanged -= CheckSoonWhenOtherTextIsToBeChecked;
      _editor.SelectionChanged -= CheckTheWordThatIsLeft;
      _spellChecker.Changed -= AskAnew;
      _editor.MisspelledWords = [];
   }

   ///<summary>The misspelled word that the caret is in or at an end of, or that is selected. Null when there is none, and when it isn't known to be misspelled, as of a word that is being typed.</summary>
   internal CheckableWord? MisspelledWordAtTheCaret => WordAtTheCaret is {} word && _verdicts.IsMisspelled(word.Text) ? word : null;

   ///<summary>The word that the caret is in or at an end of, or that is selected, unless it's known to be right. Null when there is none.</summary>
   internal CheckableWord? WordAtTheCaretThatMayBeMisspelled => WordAtTheCaret is {} word && !_verdicts.IsRight(word.Text) ? word : null;

   CheckableWord? WordAtTheCaret => FindTheWordAtTheCaretIn(FindTheWords());

   ///<summary>Checks <paramref name="word"/> now, also when a person is typing it, and marks it if it's misspelled.</summary>
   internal async Task<bool> FindOutWhetherIsMisspelled(string word)
   {
      _latestEdit.Forget();
      var isMisspelled = await _verdicts.FindOutWhetherIsMisspelled(word);
      CheckSoon();
      return isMisspelled;
   }

   ///<summary>What to offer in place of <paramref name="misspelledWord"/>, the most likely first.</summary>
   internal Task<IReadOnlyList<string>> GetSuggestions(string misspelledWord) => _spellChecker.GetSuggestions(misspelledWord);

   internal Task AddToDictionary(string word) => _spellChecker.AddToDictionary(word);

   ///<summary>Puts <paramref name="correction"/> in place of <paramref name="word"/> where the caret is. Does nothing when that isn't in that word any more, such as when somebody else has changed it meanwhile.</summary>
   internal void Correct(string word, string correction)
   {
      if(!_isDisposed && WordAtTheCaret is {} atTheCaret && atTheCaret.Text == word) _editor.Correct(atTheCaret, correction);
   }

   ///<summary>The marks move with the text until it's checked again. A word that is changed loses its own.</summary>
   void FollowTheEdit(object? sender, DocumentChangeEventArgs change)
   {
      _latestEdit.Follow(change);
      _editor.MisspelledWords = change.Replacements.Aggregate(_editor.MisspelledWords, (words, replacement) => [..words.Where(it => !it.IsChangedBy(replacement)).Select(it => it.MovedBy(replacement))]);
      CheckSoon();
   }

   void CheckSoonWhenOtherTextIsToBeChecked(object? sender, AvaloniaPropertyChangedEventArgs change)
   {
      if(change.Property == MarkdownEditor.LinksProperty || MarkdownEditor.PropertiesThatTheDialectDependsOn.Contains(change.Property)) CheckSoon();
   }

   void CheckTheWordThatIsLeft()
   {
      if(_wordBeingTyped is not null) CheckSoon();
   }

   void AskAnew(object? sender, EventArgs e) => Dispatcher.UIThread.Post(() =>
   {
      _verdicts = new SpellingVerdicts(_spellChecker);
      CheckSoon();
   });

   ///<summary>Checks once what is typed has been drawn, so that typing never waits for it, and once for all that is changed until then.</summary>
   void CheckSoon()
   {
      if(_isAboutToCheck) return;

      _isAboutToCheck = true;
      Dispatcher.UIThread.Post(() =>
      {
         _isAboutToCheck = false;
         if(!_isDisposed) Check().SurfaceExceptions();
      }, DispatcherPriority.Background);
   }

   async Task Check()
   {
      _words = FindTheWords();
      _wordBeingTyped = FindTheWordAtTheCaretIn(_words) is {} word && _latestEdit.IsIn(word.Range) ? word : null;
      if(_wordBeingTyped is null) _latestEdit.Forget();

      if(await _verdicts.AskAbout(_words.Where(it => it != _wordBeingTyped).Select(it => it.Text))) CheckSoon(); // The text may be another by now.
      else MarkTheMisspelledWords();
   }

   ///<summary>Where the same words are marked as before, nothing is drawn anew.</summary>
   void MarkTheMisspelledWords()
   {
      List<SourceRange> misspelled = [.._words.Where(it => _verdicts.IsMisspelled(it.Text) && it != _wordBeingTyped).Select(it => it.Range)];
      if(!misspelled.SequenceEqual(_editor.MisspelledWords)) _editor.MisspelledWords = misspelled;
   }

   IReadOnlyList<CheckableWord> FindTheWords() => _wordFinder.FindIn(_editor.Rendered, _editor.Links.Select(it => it.Range));

   CheckableWord? FindTheWordAtTheCaretIn(IEnumerable<CheckableWord> words)
   {
      var (selection, rendered) = (_editor.Selection, _editor.Rendered);
      var selected = new RenderedRange(rendered, rendered.PositionAt(selection.Start), rendered.PositionAt(selection.End));
      return words.Where(it => it.Holds(selected)).Select(it => (CheckableWord?)it).FirstOrDefault();
   }
}
