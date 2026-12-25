using Avalonia.Input;
using Avalonia.Win32.Input;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>A key that the user has pressed or released.</summary>
///<param name="Key">The key.</param>
///<param name="Modifiers">The modifier keys that are down afterwards.</param>
///<param name="IsPressed">Whether it's pressed, rather than released.</param>
readonly record struct PressedOrReleasedKey(Key Key, KeyModifiers Modifiers, bool IsPressed)
{
   internal PressedOrReleasedKey(KeyEventArgs e, bool IsPressed) : this(e.Key, e.KeyModifiers, IsPressed) {}

   internal KeyStroke Stroke => new(VirtualKey, Character, Control, Alt, Shift);

   int VirtualKey => KeyInterop.VirtualKeyFromKey(Key);
   string? Character => KeyboardLayout.CharacterOf(VirtualKey)?.ToString();
   bool Control => Modifiers.HasFlag(KeyModifiers.Control);
   bool Alt => Modifiers.HasFlag(KeyModifiers.Alt);
   bool Shift => Modifiers.HasFlag(KeyModifiers.Shift);

   internal MessageToIde InEditor(int editor) => new MessageToIde.Key(editor, IsPressed, VirtualKey, Character, Control, Alt, Shift);
}
