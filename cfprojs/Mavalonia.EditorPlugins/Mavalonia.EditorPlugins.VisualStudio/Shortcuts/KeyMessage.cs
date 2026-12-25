using System.Runtime.InteropServices;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Microsoft.VisualStudio.OLE.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>The messages that Windows has for keys.</summary>
static class KeyMessage
{
   ///<summary>That for pressing the key of <paramref name="stroke"/>, whose key is said by its number.</summary>
   internal static MSG ForPressing(KeyStroke stroke)
   {
      const uint keyDown = 0x0100, keyDownWithAltAlone = 0x0104, virtualKeyToScanCode = 0;
      const int once = 1, altIsDown = 0x20000000;

      var isWithAltAlone = stroke is { Alt: true, Control: false };
      var key = stroke.VirtualKey!.Value;
      return new MSG
             {
                hwnd = GetFocus(),
                message = isWithAltAlone ? keyDownWithAltAlone : keyDown,
                wParam = new IntPtr(key),
                lParam = new IntPtr(once | (int)MapVirtualKey((uint)key, virtualKeyToScanCode) << 16 | (isWithAltAlone ? altIsDown : 0))
             };
   }

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern IntPtr GetFocus();

   [DllImport("user32.dll", EntryPoint = "MapVirtualKeyW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern uint MapVirtualKey(uint code, uint kind);
}
