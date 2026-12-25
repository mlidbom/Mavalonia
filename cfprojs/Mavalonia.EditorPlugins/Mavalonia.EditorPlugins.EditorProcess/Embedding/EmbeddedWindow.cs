using Avalonia.Controls;
using Avalonia.Controls.Embedding;

namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>A window of Avalonia's that is a child of a window of the IDE.</summary>
///<remarks>Windows destroys it together with the IDE's window, which the IDE may do at any time, also before the window is embedded in it. Then this shows nothing.</remarks>
sealed class EmbeddedWindow : IEmbeddedWindow
{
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
