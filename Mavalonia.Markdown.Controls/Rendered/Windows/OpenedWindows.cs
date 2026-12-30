using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Rendered.Windows;

///<summary>The windows that are open for something in a view, such as to edit a diagram of it. Each has the icon of the window that the view is in, and the theme of the view, also when that is another later.</summary>
sealed class OpenedWindows
{
   readonly RenderedMarkdownView _view;
   readonly List<Window> _windows = [];

   internal OpenedWindows(RenderedMarkdownView view)
   {
      _view = view;
      _view.ActualThemeVariantChanged += (_, _) => FollowTheme();
      _view.AttachedToLogicalTree += (_, _) => FollowTheme();
   }

   ///<summary>Has <paramref name="show"/> show <paramref name="window"/>, which isn't shown yet, while the view is in a window. Ends once it's closed.</summary>
   internal async Task Show(Window window, Func<Window, Task> show)
   {
      LookAsWindowOfView(window);
      _windows.Add(window);
      try
      {
         await show(window);
      }
      finally
      {
         _windows.Remove(window); // Also when the application fails to show it.
      }
   }

   void LookAsWindowOfView(Window window)
   {
      var windowOfView = TopLevel.GetTopLevel(_view)!;
      window.Icon ??= (windowOfView as Window)?.Icon;
      window.RequestedThemeVariant = _view.ActualThemeVariant;
      FitOnScreen(window, windowOfView);
   }

   ///<summary>Makes <paramref name="window"/> smaller where the screen that <paramref name="other"/> is on has no room for all of it: some is left for its title bar.</summary>
   static void FitOnScreen(Window window, TopLevel other)
   {
      const double most = 0.9;
      if(other.Screens?.ScreenFromTopLevel(other) is not {} screen) return;

      var room = screen.WorkingArea.Size.ToSize(other.RenderScaling) * most;
      window.Width = Math.Min(window.Width, room.Width);
      window.Height = Math.Min(window.Height, room.Height);
   }

   void FollowTheme()
   {
      if(!_view.HasTheme) return;

      foreach(var window in _windows) window.RequestedThemeVariant = _view.ActualThemeVariant;
   }
}
