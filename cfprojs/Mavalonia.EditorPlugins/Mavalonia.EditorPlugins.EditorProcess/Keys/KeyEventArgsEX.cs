using Avalonia.Input;

namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

static class KeyEventArgsEX
{
   extension(KeyEventArgs @this)
   {
      internal bool HasControl => @this.KeyModifiers.HasFlag(KeyModifiers.Control);
      internal bool HasAlt => @this.KeyModifiers.HasFlag(KeyModifiers.Alt);
      internal bool HasShift => @this.KeyModifiers.HasFlag(KeyModifiers.Shift);

      ///<summary>Whether Windows types a character for the key press after it, unless it's handled, or an input method uses the key to make one.</summary>
      ///<remarks>Ctrl and Alt together are AltGr to Windows, which types characters such as @ in many keyboard layouts.</remarks>
      internal bool TypesText => @this.Key is Key.ImeProcessed or Key.DeadCharProcessed
                              || @this.HasControl == @this.HasAlt && @this.KeySymbol is [var character, ..] && !char.IsControl(character);

      ///<summary>Whether the key goes from one control to the next, such as in a find bar. Ctrl and Tab don't: they're for the tabs of the IDE.</summary>
      internal bool MovesTheFocus => @this is { Key: Key.Tab, KeyModifiers: KeyModifiers.None or KeyModifiers.Shift };

      ///<summary>Whether the key is one that Windows itself has a use for, such as Caps Lock, or that is pressed together with the Windows key.</summary>
      internal bool IsForWindows => @this.KeyModifiers.HasFlag(KeyModifiers.Meta)
                                 || @this.Key is Key.LWin or Key.RWin or Key.CapsLock or Key.NumLock or Key.Scroll or Key.None;
   }
}
