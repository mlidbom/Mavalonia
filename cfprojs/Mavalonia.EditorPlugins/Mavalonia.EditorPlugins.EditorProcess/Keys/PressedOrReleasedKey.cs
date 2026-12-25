using Avalonia.Input;
using Avalonia.Win32.Input;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>A key that the user has just pressed or released.</summary>
sealed class PressedOrReleasedKey
{
   readonly DateTimeOffset _time = DateTimeOffset.UtcNow;
   readonly KeyModifiers _modifiers;
   readonly bool _isPressed;

   PressedOrReleasedKey(KeyEventArgs e, bool isPressed)
   {
      Key = e.Key;
      _modifiers = e.KeyModifiers;
      _isPressed = isPressed;
   }

   internal static PressedOrReleasedKey Pressed(KeyEventArgs e) => new(e, isPressed: true);
   internal static PressedOrReleasedKey Released(KeyEventArgs e) => new(e, isPressed: false);

   internal Key Key { get; }

   internal KeyStroke Stroke => new(VirtualKey, Character, Control, Alt, Shift);

   int VirtualKey => KeyInterop.VirtualKeyFromKey(Key);
   string? Character => KeyboardLayout.CharacterOf(VirtualKey)?.ToString();
   bool Control => _modifiers.HasFlag(KeyModifiers.Control);
   bool Alt => _modifiers.HasFlag(KeyModifiers.Alt);
   bool Shift => _modifiers.HasFlag(KeyModifiers.Shift);

   internal MessageToIde InEditor(int editor) => new MessageToIde.Key(editor, _isPressed, VirtualKey, Character, Control, Alt, Shift, _time.ToUnixTimeMilliseconds());
}
