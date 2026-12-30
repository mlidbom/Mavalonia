using Avalonia.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

///<summary>How large a window was as a person closed it.</summary>
///<param name="Width">Without its borders, as it is while it isn't maximized.</param>
///<param name="Height">Without its title bar and borders, as it is while it isn't maximized.</param>
///<param name="IsMaximized">Whether it was maximized.</param>
sealed record StoredWindowSize(double Width, double Height, bool IsMaximized)
{
   ///<summary>Makes <paramref name="window"/>, which isn't shown yet, as large as that.</summary>
   internal void ApplyTo(Window window)
   {
      (window.Width, window.Height) = (Width, Height);
      if(IsMaximized) window.WindowState = WindowState.Maximized;
   }
}
