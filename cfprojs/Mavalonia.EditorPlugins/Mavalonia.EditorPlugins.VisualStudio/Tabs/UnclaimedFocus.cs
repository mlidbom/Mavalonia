using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>Notices when a window of Visual Studio has the keyboard focus but none of its controls has, such as after Esc in the menu bar or in the search.</summary>
///<remarks>
/// Visual Studio gives the focus back to the control that had it before. When that was the editor, there is no such control,<br/>
/// as WPF doesn't know that the window of another process had the focus.
///</remarks>
sealed class UnclaimedFocus : IDisposable
{
   readonly HwndHost _host;
   readonly Action _isUnclaimed;
   HwndSource? _window;

   ///<param name="host">What the editor is shown in. The window is the one that it's in, which changes when the user drags the tab out of it.</param>
   ///<param name="isUnclaimed">To be told.</param>
   internal UnclaimedFocus(HwndHost host, Action isUnclaimed)
   {
      _host = host;
      _isUnclaimed = isUnclaimed;
      _host.MessageHook += SeeMessage;
      PresentationSource.AddSourceChangedHandler(host, WindowChanged);
   }

   public void Dispose()
   {
      PresentationSource.RemoveSourceChangedHandler(_host, WindowChanged);
      _host.MessageHook -= SeeMessage;
      LeaveTheWindow();
   }

   void WindowChanged(object sender, SourceChangedEventArgs change)
   {
      LeaveTheWindow();
      _window = change.NewSource as HwndSource;
      _window?.AddHook(SeeMessage);
      if(_window?.RootVisual is UIElement root) Keyboard.AddLostKeyboardFocusHandler(root, FocusChanged);
   }

   void LeaveTheWindow()
   {
      _window?.RemoveHook(SeeMessage);
      if(_window?.RootVisual is UIElement root) Keyboard.RemoveLostKeyboardFocusHandler(root, FocusChanged);
      _window = null;
   }

   IntPtr SeeMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam, ref bool isHandled)
   {
      const int setFocus = 0x0007;
      if(message == setFocus) TellIfItIsUnclaimed();
      return IntPtr.Zero;
   }

   void FocusChanged(object sender, KeyboardFocusChangedEventArgs change) => TellIfItIsUnclaimed();

   ///<summary>Once WPF and Visual Studio have done what they do first, which may be to give the focus to a control.</summary>
   void TellIfItIsUnclaimed()
   {
#pragma warning disable VSTHRD001 // Await JoinableTaskFactory.SwitchToMainThreadAsync() to switch to the UI thread: this is on it, and only wants to come later.
      _ = _host.Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
      {
         if(IsUnclaimed) _isUnclaimed();
      });
#pragma warning restore VSTHRD001
   }

   bool IsUnclaimed => _window is not null && _host.IsVisible
                    && Keyboard.FocusedElement is null or Window
                    && GetFocus() is var focused && (focused == _window.Handle || focused == _host.Handle);

   [DllImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern IntPtr GetFocus();
}
