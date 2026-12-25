using Avalonia.Input;

namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>Decides when the IDE is given the modifier keys that are pressed: when it's given a key pressed together with them, or when one is pressed and released alone, which may be a shortcut too, such as pressing Shift twice.</summary>
///<remarks>So it isn't given Shift when a capital letter is typed: it would take two of them for Shift pressed twice.</remarks>
sealed class ModifierKeys
{
   readonly Action<PressedOrReleasedKey> _give;

   ///<summary>Those that are down and that neither the editor nor the IDE has used yet, in the order that they were pressed.</summary>
   readonly List<PressedOrReleasedKey> _unused = [];

   ///<summary>Those that are down and that the IDE was given.</summary>
   readonly HashSet<Key> _given = [];

   ///<summary>Those that are down and that the editor has used.</summary>
   readonly HashSet<Key> _used = [];

   internal ModifierKeys(Action<PressedOrReleasedKey> give) => _give = give;

   internal static bool IsOne(Key key) => key is Key.LeftCtrl or Key.RightCtrl or Key.LeftShift or Key.RightShift or Key.LeftAlt or Key.RightAlt;

   ///<summary>Whether <paramref name="key"/> is known to be down: one that was pressed before the editor had the keyboard focus isn't.</summary>
   internal bool IsDown(Key key) => _given.Contains(key) || _used.Contains(key) || _unused.Any(it => it.Key == key);

   internal void Press(KeyEventArgs e)
   {
      var isRepeatedByHoldingItDown = IsDown(e.Key);
      if(!isRepeatedByHoldingItDown) _unused.Add(PressedOrReleasedKey.Pressed(e));
   }

   internal void Release(KeyEventArgs e)
   {
      if(_unused.Any(it => it.Key == e.Key)) UsedByTheIde();
      if(_given.Remove(e.Key)) _give(PressedOrReleasedKey.Released(e));
      _used.Remove(e.Key);
   }

   ///<summary>Tells that the IDE is given a key pressed together with those that are down.</summary>
   internal void UsedByTheIde()
   {
      foreach(var key in _unused)
      {
         _give(key);
         _given.Add(key.Key);
      }

      _unused.Clear();
   }

   ///<summary>Tells that the editor has used a key, or a click, pressed together with those that are down.</summary>
   internal void UsedByTheEditor()
   {
      _used.UnionWith(_unused.Select(it => it.Key));
      _unused.Clear();
   }

   internal void LoseTheFocus()
   {
      _unused.Clear();
      _given.Clear();
      _used.Clear();
   }
}
