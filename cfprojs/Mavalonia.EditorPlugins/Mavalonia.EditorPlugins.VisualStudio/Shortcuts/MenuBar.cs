using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.VisualStudio.PlatformUI;

namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>That of Visual Studio's main window.</summary>
static class MenuBar
{
   static HwndSource Window => (HwndSource)PresentationSource.FromVisual(Application.Current.MainWindow!);

   ///<summary>Opens the menu, or whatever else there is, that Alt and <paramref name="letter"/> are for by the letter underlined in it. Does nothing when there is none.</summary>
   internal static void OpenTheMenuOf(string letter)
   {
      var window = Window;
      if(!AccessKeyManager.IsKeyRegistered(window, letter)) return;

      TakeTheFocusFromTheEditor(window);
      AccessKeyManager.ProcessKey(window, letter, isMultiple: false);
   }

   ///<summary>What Alt does when it's pressed and released alone.</summary>
   internal static void TakeTheFocus()
   {
      TakeTheFocusFromTheEditor(Window);
      var menu = Application.Current.MainWindow.FindDescendants<Menu>().First(it => AutomationProperties.GetAutomationId(it) == "MenuBar");
      Enumerable.Range(0, menu.Items.Count).Select(menu.ItemContainerGenerator.ContainerFromIndex).OfType<MenuItem>().First(it => it.IsVisible).Focus();
   }

   ///<summary>WPF can't take it from the window of another process by itself.</summary>
   static void TakeTheFocusFromTheEditor(HwndSource window) => SetFocus(window.Handle);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern IntPtr SetFocus(IntPtr window);
}
