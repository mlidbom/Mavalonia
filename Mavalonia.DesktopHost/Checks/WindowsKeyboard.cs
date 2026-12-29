using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace Mavalonia.DesktopHost.Checks;

///<summary>Sends a window what Windows sends it when a person uses the keyboard.</summary>
///<remarks>
/// What is sent goes the whole way that a person's typing does, the input method included, which what the headless platform sends doesn't.
/// </remarks>
class WindowsKeyboard
{
   const uint KeyDown = 0x0100;
   const uint KeyUp = 0x0101;
   const uint Char = 0x0102;
   const uint KeyDownWithAlt = 0x0104;
   const uint KeyUpWithAlt = 0x0105;

   const int IsDown = 1;
   const int IsReleased = 1 | (1 << 30) | (1 << 31);
   const int IsWithAlt = 1 << 29;
   const byte IsHeld = 0x80;

   readonly WindowHandle _window;

   internal WindowsKeyboard(Window window) => _window = new WindowHandle(window.TryGetPlatformHandle()!.Handle);

   ///<summary>Gives the window the focus among those of its thread. The window in front, that a person is using, stays in front.</summary>
   internal void FocusTheWindow() => SetFocus(_window.Value);

   ///<summary>Types <paramref name="typed"/>, whatever the layout of the keyboard, while a key is held down that types nothing itself.</summary>
   ///<remarks>
   /// A person's typing always has a key that goes down before the character comes. Avalonia, as of 12.1.5, counts on that: once an input method has been reset, as when a <see cref="TextBox"/> gets the focus,<br/>
   /// it ignores the characters that come (<c>Imm32InputMethod.Reset</c> sets <c>WindowImpl._ignoreWmChar</c>) until a key that it knows goes down or up.
   ///</remarks>
   internal void Type(char typed)
   {
      GoDown(KeyboardKey.Shift);
      Send(Char, typed, 0);
      GoUp(KeyboardKey.Shift);
   }

   internal void Press(KeyboardKey key)
   {
      GoDown(key);
      GoUp(key);
   }

   ///<summary>Until <see cref="LetGoOfAlt"/>.</summary>
   internal void HoldAlt()
   {
      SetWhetherAltIsHeld(IsHeld);
      Send(KeyDownWithAlt, (int)KeyboardKey.Alt, IsDown | IsWithAlt);
   }

   ///<summary>Presses <paramref name="key"/> while Alt is held.</summary>
   internal void PressWithAlt(KeyboardKey key)
   {
      Send(KeyDownWithAlt, (int)key, IsDown | IsWithAlt);
      Send(KeyUpWithAlt, (int)key, IsReleased | IsWithAlt);
   }

   internal void LetGoOfAlt()
   {
      SetWhetherAltIsHeld(0);
      Send(KeyUp, (int)KeyboardKey.Alt, IsReleased);
   }

   ///<summary>Only for this thread, which Avalonia asks which modifier keys are held on: a message doesn't say so.</summary>
   static void SetWhetherAltIsHeld(byte state)
   {
      var states = new byte[256];
      if(!GetKeyboardState(states)) throw new System.ComponentModel.Win32Exception();
      states[(int)KeyboardKey.Alt] = states[(int)KeyboardKey.LeftAlt] = state; // Windows has a state for each of the two and one for both, and Avalonia asks for that of each.
      if(!SetKeyboardState(states)) throw new System.ComponentModel.Win32Exception();
   }

   void GoDown(KeyboardKey key) => Send(KeyDown, (int)key, IsDown);
   void GoUp(KeyboardKey key) => Send(KeyUp, (int)key, IsReleased);

   void Send(uint message, int what, int details)
   {
      if(!PostMessage(_window.Value, message, what, details)) throw new System.ComponentModel.Win32Exception();
   }

   [DllImport("user32.dll", EntryPoint = "PostMessageW", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool PostMessage(nint window, uint message, nint what, nint details);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern nint SetFocus(nint window);

   [DllImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool GetKeyboardState([Out] byte[] states);

   [DllImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool SetKeyboardState(byte[] states);

   readonly record struct WindowHandle(nint Value);
}
