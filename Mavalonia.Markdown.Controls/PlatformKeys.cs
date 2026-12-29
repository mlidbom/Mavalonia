using Avalonia.Input;

namespace Mavalonia.Markdown.Controls;

///<summary>Keys that differ between platforms, for the keys that the controls take by default.</summary>
static class PlatformKeys
{
   ///<summary>The modifier key of commands on the platform. <see cref="Avalonia.Input.Platform.PlatformHotkeyConfiguration.CommandModifiers"/> says it too, but only of a control in a window, and a default value is the same for every control.</summary>
   internal static readonly KeyModifiers ControlOrCommand = OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control;

   ///<summary>The modifier keys that insert a row or a column in a table together with an arrow key. On macOS, Option and Shift with one select a word.</summary>
   internal static readonly KeyModifiers TableInsertion = KeyModifiers.Shift | (OperatingSystem.IsMacOS() ? KeyModifiers.Control : KeyModifiers.Alt);
}
