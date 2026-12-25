using System.ComponentModel;
using System.Runtime.InteropServices;
using Avalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>A window of the desktop, of this process or of another.</summary>
readonly partial struct NativeWindow
{
   const double DotsPerInchUnscaled = 96;

   readonly nint _handle;

   internal NativeWindow(nint handle) => _handle = handle;

   ///<summary>One of another process may be destroyed at any time, also right after this is asked.</summary>
   internal bool Exists => IsWindow(_handle);

   ///<summary>The size inside its borders, in pixels. Null when it doesn't exist.</summary>
   internal PixelSize? Size => GetClientRect(_handle, out var inside) ? new PixelSize(inside.Right, inside.Bottom) : null;

   ///<summary>The scale of the monitor that it's on, where 1 is 100%.</summary>
   internal double Scale => GetDpiForWindow(_handle) / DotsPerInchUnscaled;

   ///<summary>Whether the window that it's in, or that it is, is the one that the user works in.</summary>
   internal unsafe bool IsInTheActiveWindow
   {
      get
      {
         const uint root = 2;
         var threadInput = new ThreadInput { Size = sizeof(ThreadInput) };
         return GetGUIThreadInfo(GetWindowThreadProcessId(_handle, out _), ref threadInput)
             && threadInput.ActiveWindow != 0
             && threadInput.ActiveWindow == GetAncestor(_handle, root);
      }
   }

   ///<returns>Whether it did: it can't when <paramref name="parent"/> doesn't exist.</returns>
   internal bool BecomeAChildOf(NativeWindow parent)
   {
      if(SetParent(_handle, parent._handle) != 0) return true;

      var error = Marshal.GetLastPInvokeError();
      return parent.Exists ? throw new Win32Exception(error) : false;
   }

   internal void Focus() => SetFocus(_handle);

   ///<summary>Tells the window of the scale of the monitor, which Windows tells no child window in a way that Avalonia knows.</summary>
   internal unsafe void SetScale(double scale, PixelSize size)
   {
      var dotsPerInch = (nint)Math.Round(scale * DotsPerInchUnscaled);
      var bounds = new Bounds { Right = size.Width, Bottom = size.Height };
      SendMessage(_handle, WindowMessage.ScaleChanged, dotsPerInch | dotsPerInch << 16, (nint)(&bounds));
   }

   ///<summary>Fills a parent of <paramref name="size"/>.</summary>
   internal void Fill(PixelSize size) => SetBounds(size, WindowPosition.DoesNotActivate | WindowPosition.KeepsItsOrder);

   internal void Show() => SetBounds(default, WindowPosition.DoesNotActivate | WindowPosition.KeepsItsOrder | WindowPosition.KeepsItsSize | WindowPosition.KeepsItsPlace | WindowPosition.Shows);

   void SetBounds(PixelSize size, WindowPosition how)
   {
      if(!SetWindowPos(_handle, 0, 0, 0, size.Width, size.Height, how)) throw new Win32Exception();
   }

   [Flags]
   enum WindowPosition : uint
   {
      KeepsItsSize = 0x0001,
      KeepsItsPlace = 0x0002,
      KeepsItsOrder = 0x0004,
      DoesNotActivate = 0x0010,
      Shows = 0x0040
   }

   struct Bounds
   {
      internal int Left, Top, Right, Bottom;
   }

   struct ThreadInput
   {
      internal int Size, Flags;
      internal nint ActiveWindow, FocusedWindow, CapturingWindow, MenuOwner, MovedWindow, CaretWindow;
      internal Bounds Caret;
   }

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool IsWindow(nint window);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool GetClientRect(nint window, out Bounds bounds);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint GetDpiForWindow(nint window);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint GetWindowThreadProcessId(nint window, out uint process);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool GetGUIThreadInfo(uint thread, ref ThreadInput input);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint GetAncestor(nint window, uint which);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint SetParent(nint child, nint parent);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint SetFocus(nint window);

   [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint SendMessage(nint window, uint message, nint wParam, nint lParam);

   [LibraryImport("user32.dll", SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetWindowPos(nint window, nint after, int x, int y, int width, int height, WindowPosition how);
}
