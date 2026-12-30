using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Embedding;

namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>A window of Avalonia's that is a child of a window of the IDE.</summary>
///<remarks>Windows destroys it together with the IDE's window, which the IDE may do at any time, also before the window is embedded in it. Then this shows nothing.</remarks>
sealed class EmbeddedWindow : IEmbeddedWindow
{
   const double TitleBarHeight = 32;

   readonly NativeWindow _host;
   readonly NativeWindow _window;
   readonly EmbeddableControlRoot _root;
   readonly Panel _around;
   readonly Action<bool> _focusChanged;
   bool _isClosed;

   internal EmbeddedWindow(Control content, NativeWindow host, Action<bool> focusChanged)
   {
      _host = host;
      _focusChanged = focusChanged;
      _around = new Panel { Children = { content } };
      _root = new EmbeddableControlRoot { Content = _around };
      _root.Closed += (_, _) => TakeTheContentOut();
      _window = new NativeWindow(_root.TryGetPlatformHandle()!.Handle);
      Win32Properties.AddWndProcHookCallback(_root, SeeMessage);

      if(!_window.BecomeAChildOf(_host))
      {
         Dispose();
         return;
      }

      Fit(); // Before it's laid out for the first time, which takes long for a long document.
      _root.Prepare();
      _root.StartRendering();
      _window.Show();
   }

   public void Fit()
   {
      if(_isClosed || _host.Size is not {} size || _host.Scale is not (> 0 and var scale)) return;

      if(Math.Abs(scale - _root.RenderScaling) > 0.001) _window.SetScale(scale, size);
      _window.Fill(size);
   }

   public void Focus()
   {
      if(!_isClosed && _host.IsInTheActiveWindow) _window.Focus();
   }

   ///<remarks>The IDE's window owns it, as Windows calls it: so Windows keeps it in front of that, minimizes it with that, and destroys it with that.</remarks>
   public async Task ShowInFrontOfTheIde(Window window)
   {
      var ide = _host.Outermost;
      var isClosed = new TaskCompletionSource();
      window.Closed += (_, _) =>
      {
         TakeTheFocusBack();
         isClosed.SetResult();
      };
      window.WindowStartupLocation = WindowStartupLocation.Manual;
      PlaceOverMiddleOf(ide, window);
      window.Show();
      //todo: When ide is a floating window that the person docks or closes, Windows destroys this one with it: what they have changed is lost, and they aren't asked.
      new NativeWindow(window.TryGetPlatformHandle()!.Handle).BecomeOwnedBy(ide); // Once it's shown, as Avalonia gives it an owner, or none, when it shows it.
      await isClosed.Task;
   }

   ///<summary>From a window in front of the IDE that is being closed, and is still there. Once it's gone, the IDE's window is the active one only when the IDE gets to it, which is later while it's busy.</summary>
   void TakeTheFocusBack()
   {
      if(!_isClosed) _window.Focus();
   }

   ///<summary>All of it, with its title bar, is on the screen that the middle of <paramref name="ide"/> is on: it's made smaller where that has no room for it, as it may have been on a larger one the last time.</summary>
   static void PlaceOverMiddleOf(NativeWindow ide, Window window)
   {
      var middle = ide.Bounds.Center;
      var screen = window.Screens.ScreenFromPoint(middle)?.WorkingArea;
      if(screen is {} room) ShrinkToFit(window, room.Size.ToSize(ide.Scale));

      var size = PixelSize.FromSize(new Size(window.Width, window.Height + TitleBarHeight), ide.Scale);
      var centered = new PixelRect(new PixelPoint(middle.X - size.Width / 2, middle.Y - size.Height / 2), size);
      window.Position = screen is {} bounds ? GetPositionWithin(bounds, centered) : centered.Position;
   }

   static void ShrinkToFit(Window window, Size room) =>
      (window.Width, window.Height) = (Math.Min(window.Width, room.Width), Math.Min(window.Height, room.Height - TitleBarHeight));

   ///<summary>The position nearest to that of <paramref name="window"/> with all of it on <paramref name="screen"/>, or with its upper left corner there when it's larger.</summary>
   static PixelPoint GetPositionWithin(PixelRect screen, PixelRect window) =>
      new(Math.Max(screen.X, Math.Min(window.X, screen.Right - window.Width)), Math.Max(screen.Y, Math.Min(window.Y, screen.Bottom - window.Height)));

   public void Dispose()
   {
      if(_isClosed) return;

      TakeTheContentOut();
      _root.Dispose();
   }

   void TakeTheContentOut()
   {
      _isClosed = true;
      _around.Children.Clear();
   }

   nint SeeMessage(nint window, uint message, nint wParam, nint lParam, ref bool isHandled)
   {
      switch(message)
      {
         case WindowMessage.SetFocus: _focusChanged(true); break;
         case WindowMessage.KillFocus: _focusChanged(false); break;
         case WindowMessage.ScaleOfTheParentChanged: Fit(); break;
      }

      return 0;
   }
}
