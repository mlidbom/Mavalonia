using Avalonia;
using Avalonia.Threading;
using AvaloniaEdit.Document;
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
   readonly TextDocument _document;
   readonly EditorWords _words;
   readonly MisspellingMarks _marks;
   readonly RecentEdits _recentEdits = new();
   SpellingVerdicts _verdicts;

   ///<summary>The word that a person was typing when the spelling was last checked. Null when they were typing none.</summary>
   CheckableWord? _wordBeingTyped;

   bool _isCheckScheduled;
   bool _isDisposed;

   internal SpellingCheck(MarkdownEditor editor, ISpellChecker spellChecker)
   {
      _editor = editor;
      _document = editor.Document;
      _words = new EditorWords(editor);
      _marks = new MisspellingMarks(editor);
      _verdicts = new SpellingVerdicts(spellChecker);
      SpellChecker = spellChecker;

      _document.Changed += FollowEdit;
      _editor.ShownOtherwise += ScheduleCheck;
      _editor.PropertyChanged += CheckWhenOtherTextIsCheckable;
      _editor.SelectionChanged += CheckWhenWordMayBeFinished;
      SpellChecker.Changed += AskAnew;
      ScheduleCheck();
   }

   ///<summary>Nothing is marked any more.</summary>
   public void Dispose()
   {
      _isDisposed = true;
      _document.Changed -= FollowEdit;
      _editor.ShownOtherwise -= ScheduleCheck;
      _editor.PropertyChanged -= CheckWhenOtherTextIsCheckable;
      _editor.SelectionChanged -= CheckWhenWordMayBeFinished;
      SpellChecker.Changed -= AskAnew;
      _marks.Clear();
   }

   ///<summary>The one that it checks with, which the editor may have replaced by another since.</summary>
   internal ISpellChecker SpellChecker { get; }

   ///<summary>The misspelled word that the caret is in or at an end of, or that is selected. Null when there is none, and when it isn't known to be misspelled, as of a word that is being typed.</summary>
   internal CheckableWord? MisspelledWordAtCaret => _words.FindAtCaret() is {} word && _verdicts.IsMisspelled(word.Text) ? word : null;

   ///<summary>The word that the caret is in or at an end of, or that is selected, unless it's known to be right. Null when there is none.</summary>
   internal CheckableWord? PossiblyMisspelledWordAtCaret => _words.FindAtCaret() is {} word && !_verdicts.IsRight(word.Text) ? word : null;

   ///<summary>Checks <paramref name="word"/> now, also when a person is typing it, and marks it if it's misspelled.</summary>
   ///<returns>Whether it's misspelled.</returns>
   internal async Task<bool> CheckNow(string word)
   {
      _recentEdits.Clear();
      var isMisspelled = await _verdicts.Check(word);
      ScheduleCheck();
      return isMisspelled;
   }

   ///<summary>Puts <paramref name="correction"/> in place of <paramref name="word"/> where the caret is. Does nothing when that isn't in that word any more, such as when somebody else has changed it meanwhile.</summary>
   internal void Correct(string word, string correction)
   {
      if(!_isDisposed && _words.FindAtCaret() is {} atCaret && atCaret.Text == word) _editor.Correct(atCaret, correction);
   }

   void FollowEdit(object? sender, DocumentChangeEventArgs change)
   {
      _recentEdits.Follow(change);
      _marks.Follow(change);
      ScheduleCheck();
   }

   void CheckWhenOtherTextIsCheckable(object? sender, AvaloniaPropertyChangedEventArgs change)
   {
      if(change.Property == MarkdownEditor.LinksProperty || MarkdownEditor.PropertiesThatTheDialectDependsOn.Contains(change.Property)) ScheduleCheck();
   }

   void CheckWhenWordMayBeFinished()
   {
      if(_wordBeingTyped is not null) ScheduleCheck();
   }

   void AskAnew(object? sender, EventArgs e) => Dispatcher.UIThread.Post(() =>
   {
      _verdicts = new SpellingVerdicts(SpellChecker);
      ScheduleCheck();
   });

   ///<summary>Checks once what is typed has been drawn, so that typing never waits for it, and once for all that is changed until then.</summary>
   void ScheduleCheck()
   {
      if(_isCheckScheduled) return;

      _isCheckScheduled = true;
      Dispatcher.UIThread.Post(() =>
      {
         _isCheckScheduled = false;
         if(!_isDisposed) Check().SurfaceExceptions();
      }, DispatcherPriority.Background);
   }

   async Task Check()
   {
      var words = _words.FindAll();
      _wordBeingTyped = FindWordBeingTyped(words);
      _recentEdits.RetainOnlyIn(_wordBeingTyped?.Range);
      IReadOnlyList<CheckableWord> wordsToCheck = [..words.Where(it => it != _wordBeingTyped)];

      _marks.Update(wordsToCheck, _verdicts);
      if(await _verdicts.AskAbout(wordsToCheck.Select(it => it.Text))) ScheduleCheck(); // The text may be another by now.
   }

   ///<summary>The word that was edited lately, and that the caret has been in or at an end of since. Null when there is none.</summary>
   CheckableWord? FindWordBeingTyped(IEnumerable<CheckableWord> words)
   {
      var selected = _editor.Selection.Range;
      return words.Where(it => it.IsAt(selected) && _recentEdits.HasAnyIn(it.Range)).Select(it => (CheckableWord?)it).FirstOrDefault();
   }
}
