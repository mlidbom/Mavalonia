using Avalonia.Input;
using Avalonia.Interactivity;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>Opens a <see cref="SpellingFixMenu"/> when a person presses the <see cref="MarkdownEditor.FixSpellingGesture"/> in either view with the caret in a misspelled word, or at an end of it.</summary>
sealed class SpellingFixKey
{
   readonly MarkdownEditor _editor;

   ///<summary>The one that was opened last. Null before the first.</summary>
   SpellingFixMenu? _menu;

   internal SpellingFixKey(MarkdownEditor editor)
   {
      _editor = editor;
      _editor.AddHandler(InputElement.KeyDownEvent, Press, RoutingStrategies.Tunnel); // Before the views, which would start a new block or line with some keys.
   }

   ///<summary>Where there is no word that may be misspelled, the keys go on to the application.</summary>
   void Press(object? sender, KeyEventArgs e)
   {
      if(_editor.FixSpellingGesture?.Matches(e) != true || _editor.SpellingCheck is not {} check || check.WordAtTheCaretThatMayBeMisspelled is not {} word) return;

      e.Handled = true;
      OfferToFix(word.Text, check).SurfaceExceptions();
   }

   async Task OfferToFix(string word, SpellingCheck check)
   {
      if(!await check.FindOutWhetherIsMisspelled(word)) return;

      var suggestions = await check.GetSuggestions(word);
      if(_menu?.IsOpen == true || HasThePersonGoneOn()) return;

      _menu = new SpellingFixMenu(new SpellingFixes(check, word).ItemsOffering(suggestions));
      _menu.ShowBelowTheCaretOf(_editor);

      bool HasThePersonGoneOn() => _editor.SpellingCheck != check || check.MisspelledWordAtTheCaret?.Text != word;
   }
}
