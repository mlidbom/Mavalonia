using Avalonia.Controls;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;

namespace Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

///<summary>Knows how large a person has made a window, and, while it's maximized or minimized, how large it was before that.</summary>
sealed class WindowSizeTracker
{
   readonly Window _window;
   readonly NativeWindow _nativeWindow;

   ///<param name="window">Isn't shown yet.</param>
   internal WindowSizeTracker(Window window)
   {
      _window = window;
      _nativeWindow = new NativeWindow(window.TryGetPlatformHandle()!.Handle);
      Size = new StoredWindowSize(window.Width, window.Height, window.WindowState == WindowState.Maximized);
      window.PropertyChanged += (_, change) =>
      {
         if(change.Property == TopLevel.ClientSizeProperty || change.Property == Window.WindowStateProperty) Update();
      };
   }

   internal StoredWindowSize Size { get; private set; }

   ///<remarks>To be done at each change, before the next one replaces the size.<br/>
   /// Avalonia tells how large a window is that is being maximized while <see cref="Window.WindowState"/> is still <see cref="WindowState.Normal"/>. Windows already has it as maximized then.</remarks>
   void Update() => Size = _window.WindowState switch
   {
      WindowState.Normal when !_nativeWindow.IsMaximized => new StoredWindowSize(_window.ClientSize.Width, _window.ClientSize.Height, IsMaximized: false),
      WindowState.Maximized => Size with { IsMaximized = true },
      _ => Size
   };
}
