using System.ComponentModel;
using System.Runtime.InteropServices;
using Mavalonia.EditorPlugins.EditorProcess.Keys;

namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>Has the keyboard be as if just the keys of a key stroke were down, to the UI thread, until it's disposed.</summary>
///<remarks>
/// The user may have released them already when Visual Studio is told of the stroke.<br/>
/// It must be disposed before anything is done that takes long or that handles other keys: to Windows, the UI threads of Visual Studio and of the editor process have one keyboard together.
///</remarks>
readonly struct KeyboardAsIfDown : IDisposable
{
   const byte Down = 0x80;

   readonly byte[] _before = new byte[256];

   internal KeyboardAsIfDown(KeyStroke stroke)
   {
      if(!GetKeyboardState(_before)) throw new Win32Exception();

      var keys = new byte[256];
      keys[stroke.VirtualKey!.Value] = Down;
      if(stroke.Control) keys[VirtualKey.Control] = keys[VirtualKey.LeftControl] = Down;
      if(stroke.Alt) keys[VirtualKey.Alt] = keys[VirtualKey.LeftAlt] = Down;
      if(stroke.Shift) keys[VirtualKey.Shift] = keys[VirtualKey.LeftShift] = Down;
      Set(keys);
   }

   public void Dispose() => Set(_before);

   static void Set(byte[] keys)
   {
      if(!SetKeyboardState(keys)) throw new Win32Exception();
   }

   [DllImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool GetKeyboardState([Out] byte[] keys);

   [DllImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool SetKeyboardState([In] byte[] keys);
}
