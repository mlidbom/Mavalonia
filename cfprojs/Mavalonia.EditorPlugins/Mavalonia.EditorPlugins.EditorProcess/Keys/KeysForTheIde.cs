using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>Finds the keys that an editor doesn't use, which the IDE never sees by itself, and gives them to it. An editor here is all that is in the tab, a find bar too.</summary>
sealed class KeysForTheIde
{
   readonly IdeShortcuts _shortcuts;
   readonly Func<KeyEventArgs, bool> _isAlwaysForTheIde;
   readonly Action<PressedOrReleasedKey> _give;
   readonly ModifierKeys _modifierKeys;

   ///<summary>Those that are down and that the IDE was given: it's to be given their release too.</summary>
   readonly HashSet<Key> _down = [];

   ///<summary>The press that the IDE was given before the editor saw it.</summary>
   KeyEventArgs? _givenBeforeTheEditor;

   ///<param name="around">What the editor is in.</param>
   ///<param name="shortcuts">The shortcuts of the IDE.</param>
   ///<param name="isAlwaysForTheIde">Whether a key that is pressed is for the IDE though the editor has a use for it.</param>
   ///<param name="give">Gives the IDE a key.</param>
   internal KeysForTheIde(Control around, IdeShortcuts shortcuts, Func<KeyEventArgs, bool> isAlwaysForTheIde, Action<PressedOrReleasedKey> give)
   {
      _shortcuts = shortcuts;
      _isAlwaysForTheIde = isAlwaysForTheIde;
      _give = give;
      _modifierKeys = new ModifierKeys(give);
      around.AddHandler(InputElement.KeyDownEvent, PressBeforeTheEditor, RoutingStrategies.Tunnel);
      around.AddHandler(InputElement.KeyDownEvent, PressAfterTheEditor, RoutingStrategies.Bubble, handledEventsToo: true);
      around.AddHandler(InputElement.KeyUpEvent, Release, RoutingStrategies.Bubble);
      around.AddHandler(InputElement.PointerPressedEvent, (_, _) => _modifierKeys.UsedByTheEditor(), RoutingStrategies.Tunnel);
   }

   ///<summary>To be told when the keyboard focus goes elsewhere: the keys that are down are released there.</summary>
   internal void LoseTheFocus()
   {
      _down.Clear();
      _modifierKeys.LoseTheFocus();
   }

   void PressBeforeTheEditor(object? sender, KeyEventArgs e)
   {
      if(ModifierKeys.IsOne(e.Key) || !_shortcuts.AwaitsASecondStroke && !_isAlwaysForTheIde(e)) return;

      _givenBeforeTheEditor = e;
      Give(e);
   }

   void PressAfterTheEditor(object? sender, KeyEventArgs e)
   {
      if(e == _givenBeforeTheEditor) return;

      if(ModifierKeys.IsOne(e.Key))
      {
         _modifierKeys.Press(e);
         e.Handled = true; // Or Windows would open the menu of the window when Alt is released.
      }
      else if(e.Handled || e.TypesText && !IsAShortcutThatWindowsTakesForAltGr(e) || e.MovesTheFocus || e.IsForWindows)
         _modifierKeys.UsedByTheEditor();
      else
         Give(e);
   }

   ///<summary>IDEs tell Ctrl and the left Alt key, for shortcuts, from AltGr, the right one, for characters. To Windows they're the same.</summary>
   bool IsAShortcutThatWindowsTakesForAltGr(KeyEventArgs e) => e.HasControl && _modifierKeys.IsDown(Key.LeftAlt);

   void Give(KeyEventArgs e)
   {
      _modifierKeys.UsedByTheIde();
      _down.Add(e.Key);
      var pressed = PressedOrReleasedKey.Pressed(e);
      _give(pressed);
      _shortcuts.Given(pressed.Stroke);
      e.Handled = true;
   }

   void Release(object? sender, KeyEventArgs e)
   {
      if(ModifierKeys.IsOne(e.Key))
      {
         _modifierKeys.Release(e);
         e.Handled = true;
      }
      else if(_down.Remove(e.Key))
      {
         _give(PressedOrReleasedKey.Released(e));
         e.Handled = true;
      }
   }
}
