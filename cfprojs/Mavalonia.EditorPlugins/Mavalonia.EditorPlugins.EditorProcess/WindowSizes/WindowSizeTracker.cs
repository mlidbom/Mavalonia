using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

///<summary>Knows how large a person has made a window, and, while it's maximized or minimized, how large it was before that.</summary>
sealed class WindowSizeTracker
{
   readonly Window _window;

   ///<param name="window">Isn't shown yet.</param>
   internal WindowSizeTracker(Window window)
   {
      _window = window;
      Size = new StoredWindowSize(window.Width, window.Height, window.WindowState == WindowState.Maximized);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == TopLevel.ClientSizeProperty || change.Property == Window.WindowStateProperty) Dispatcher.UIThread.Post(Update);
      };
      window.Closing += (_, _) => Update();
   }

   internal StoredWindowSize Size { get; private set; }

   ///<remarks>To be done once both the size and the state are known: Avalonia tells how large a window is that is being maximized before it tells that it's maximized.<br/>
   /// So it's posted when one of them changes. As the window is closing, both are known, and what is posted may come too late.</remarks>
   void Update()
   {
      if(!_window.IsVisible) return; // It's closed.

      Size = _window.WindowState switch
      {
         WindowState.Normal => new StoredWindowSize(_window.ClientSize.Width, _window.ClientSize.Height, IsMaximized: false),
         WindowState.Maximized => Size with { IsMaximized = true },
         _ => Size
      };
   }
}
