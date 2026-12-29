using System.Runtime.InteropServices;
using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>The keyboard focus of Windows: the window that has it gets the keys. Avalonia's own is only among the controls in one of its windows.</summary>
static class NativeKeyboardFocus
{
   ///<summary>Gives it back to <paramref name="window"/> when a window of Windows inside that has it, such as the one that a web page is shown in.</summary>
   internal static void ReclaimFor(TopLevel window)
   {
      if(window.TryGetPlatformHandle() is {} handle && IsChild(handle.Handle, GetFocus())) SetFocus(handle.Handle);
   }

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern nint GetFocus();

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern nint SetFocus(nint window);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   static extern bool IsChild(nint parent, nint window);
}
