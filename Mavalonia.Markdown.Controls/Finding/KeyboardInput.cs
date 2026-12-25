using Avalonia.Controls;
using Avalonia.Input;

namespace Mavalonia.Markdown.Controls.Finding;

///<summary>What a person does with the keyboard to find text: in a <see cref="FindBar"/>, and in its <see cref="FindBar.Editor"/>.</summary>
sealed class KeyboardInput
{
   readonly FindBar _bar;

   ///<summary>What a person types the text to find in.</summary>
   readonly TextBox _box;

   internal KeyboardInput(FindBar bar, TextBox box)
   {
      _bar = bar;
      _box = box;
   }

   internal void Press(KeyEventArgs e)
   {
      if(ActionOf(e) is not {} action) return;

      e.Handled = true;
      action();
   }

   Action? ActionOf(KeyEventArgs e)
   {
      if(_bar.OpenGesture?.Matches(e) == true) return _bar.Open;
      if(_bar.NextMatchGesture?.Matches(e) == true) return _bar.SelectNextMatch;
      if(_bar.PreviousMatchGesture?.Matches(e) == true) return _bar.SelectPreviousMatch;

      return (e.Key, e.KeyModifiers) switch
      {
         (Key.Escape, KeyModifiers.None) when _bar.IsOpen => _bar.Close,
         (Key.Enter, KeyModifiers.None) when _box.IsFocused => _bar.SelectNextMatch,
         (Key.Enter, KeyModifiers.Shift) when _box.IsFocused => _bar.SelectPreviousMatch,
         _ => null
      };
   }
}
