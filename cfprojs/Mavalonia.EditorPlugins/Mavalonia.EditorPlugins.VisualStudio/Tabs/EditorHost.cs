using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>The part of a tab that the editor process shows an editor in. It has a window of its own, which the window of the editor is embedded in.</summary>
///<remarks>Visual Studio keeps the window when it shows another tab, and when it moves the tab into another of its own windows.</remarks>
sealed class EditorHost(int editor, Action<MessageFromIde> send) : HwndHost
{
   ///<summary>What is seen before the editor is.</summary>
   internal Color Background { private get; set; }

   protected override HandleRef BuildWindowCore(HandleRef parent)
   {
      const int isAChild = 0x40000000, leavesItsChildrenAlone = 0x02000000;
      var window = CreateWindowEx(0, "static", "", isAChild | leavesItsChildrenAlone, 0, 0, 0, 0, parent.Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
      if(window == IntPtr.Zero) throw new Win32Exception();

      ShowTheEditorIn(window);
      return new HandleRef(this, window);
   }

   protected override void DestroyWindowCore(HandleRef window)
   {
      send(new MessageFromIde.Hide(editor));
      DestroyWindow(window.Handle);
   }

   ///<summary>Shows it again, in another editor process. Does nothing before the tab is shown: the editor is shown when it is.</summary>
   internal void ShowTheEditor()
   {
      if(Handle != IntPtr.Zero) ShowTheEditorIn(Handle);
   }

   void ShowTheEditorIn(IntPtr window) => send(new MessageFromIde.Show(editor, window.ToInt64()));

   internal void GiveTheEditorTheFocus() => send(new MessageFromIde.Focus(editor));

   protected override void OnWindowPositionChanged(Rect bounds)
   {
      base.OnWindowPositionChanged(bounds);
      send(new MessageFromIde.Fit(editor));
   }

   protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
   {
      base.OnGotKeyboardFocus(e);
      GiveTheEditorTheFocus();
   }

   protected override bool TabIntoCore(TraversalRequest request)
   {
      GiveTheEditorTheFocus();
      return true;
   }

   protected override IntPtr WndProc(IntPtr window, int message, IntPtr wParam, IntPtr lParam, ref bool isHandled)
   {
      const int eraseBackground = 0x0014, paint = 0x000F;
      switch(message)
      {
         case eraseBackground:
            Fill(window, deviceContext: wParam);
            isHandled = true;
            return new IntPtr(1);
         case paint:
            ValidateRect(window, IntPtr.Zero); // All there is to paint is the background.
            isHandled = true;
            return IntPtr.Zero;
         default: return base.WndProc(window, message, wParam, lParam, ref isHandled);
      }
   }

   void Fill(IntPtr window, IntPtr deviceContext)
   {
      GetClientRect(window, out var inside);
      var brush = CreateSolidBrush(Background.R | Background.G << 8 | Background.B << 16);
      _ = FillRect(deviceContext, ref inside, brush);
      DeleteObject(brush);
   }

   struct Bounds
   {
#pragma warning disable CS0649 // Windows sets them.
      internal int Left, Top, Right, Bottom;
#pragma warning restore CS0649
   }

   [DllImport("user32.dll", EntryPoint = "CreateWindowExW", CharSet = CharSet.Unicode, SetLastError = true)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern IntPtr CreateWindowEx(int extendedStyle, string windowClass, string text, int style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr module, IntPtr parameter);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool DestroyWindow(IntPtr window);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool ValidateRect(IntPtr window, IntPtr part);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool GetClientRect(IntPtr window, out Bounds bounds);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern int FillRect(IntPtr deviceContext, ref Bounds bounds, IntPtr brush);

   [DllImport("gdi32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern IntPtr CreateSolidBrush(int color);

   [DllImport("gdi32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool DeleteObject(IntPtr brush);
}
