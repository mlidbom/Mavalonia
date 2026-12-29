using Avalonia.Input;
using Avalonia.Interactivity;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>Opens a <see cref="SpellingFixMenu"/> when a person presses the <see cref="MarkdownEditor.FixSpellingGesture"/> in either view with the caret in a misspelled word, or at an end of it.</summary>
sealed class SpellingFixKey
{
   readonly MarkdownEditor _editor;

   internal SpellingFixKey(MarkdownEditor editor)
   {
      _editor = editor;
      _editor.AddHandler(InputElement.KeyDownEvent, Press, RoutingStrategies.Tunnel); // Before the views, which would start a new block or line with some keys.
   }

   ///<summary>Where there is no word that may be misspelled, the keys go on to the application. So they do in a word that is being typed, when the spell checker says at once that it's right.</summary>
   void Press(object? sender, KeyEventArgs e)
   {
      if(_editor.FixSpellingGesture?.Matches(e) != true || _editor.SpellingCheck is not {} check || check.PossiblyMisspelledWordAtCaret is not {} word) return;

      var isMisspelled = check.CheckNow(word.Text);
      if(isMisspelled is { IsCompletedSuccessfully: true, Result: false }) return;

      e.Handled = true;
      OfferFixes(word.Text, isMisspelled, check).SurfaceExceptions();
   }

   async Task OfferFixes(string word, Task<bool> isMisspelled, SpellingCheck check)
   {
      if(!await isMisspelled) return;

      var suggestions = await check.SpellChecker.GetSuggestions(word);
      if(HasPersonMovedOn()) return;

      new SpellingFixMenu(_editor, new SpellingFixes(check, word).CreateItems(suggestions)).Show();

      // The focus is elsewhere also when a menu is open, such as this one for an earlier press of the keys.
      bool HasPersonMovedOn() => !_editor.IsKeyboardFocusWithin || _editor.SpellingCheck != check || check.MisspelledWordAtCaret?.Text != word;
   }
}
