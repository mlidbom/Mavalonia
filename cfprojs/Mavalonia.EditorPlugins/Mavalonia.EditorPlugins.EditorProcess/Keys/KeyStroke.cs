namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>A key pressed together with modifier keys.</summary>
///<param name="VirtualKey">The key, as Windows numbers it. Null for a key that is said by its <paramref name="Character"/> instead, since its number depends on the keyboard layout.</param>
///<param name="Character">What the key types without a modifier key in the user's keyboard layout. A letter from A to Z is in upper case. Null when it types nothing.</param>
///<param name="Control">Whether Ctrl is down.</param>
///<param name="Alt">Whether Alt is down.</param>
///<param name="Shift">Whether Shift is down.</param>
readonly record struct KeyStroke(int? VirtualKey, string? Character, bool Control, bool Alt, bool Shift)
{
   internal bool IsTheSameAs(KeyStroke other) => (Control, Alt, Shift) == (other.Control, other.Alt, other.Shift)
                                              && (VirtualKey is {} key && other.VirtualKey is {} otherKey ? key == otherKey : Character == other.Character);
}
