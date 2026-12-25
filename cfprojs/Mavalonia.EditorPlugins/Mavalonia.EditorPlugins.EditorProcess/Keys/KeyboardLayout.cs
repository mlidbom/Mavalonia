using System.Runtime.InteropServices;

namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>The keyboard layout of the user.</summary>
static partial class KeyboardLayout
{
   ///<summary>The character that a key types without a modifier key. A letter from A to Z is in upper case. Null when it types none.</summary>
   internal static char? CharacterOf(int virtualKey)
   {
      const uint virtualKeyToCharacter = 2;
      const uint isADeadKey = 0x80000000;

      var character = MapVirtualKey((uint)virtualKey, virtualKeyToCharacter) & ~isADeadKey;
      return character < ' ' ? null : (char)character;
   }

   [LibraryImport("user32.dll", EntryPoint = "MapVirtualKeyW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint MapVirtualKey(uint code, uint kind);
}
