using Avalonia.Controls;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>The windows in front of the IDE that a person opens from an <see cref="Editor"/>. Each is as large as they left the last one of its <see cref="WindowKind"/>.</summary>
sealed class WindowsInFrontOfIde
{
   readonly Func<IEmbeddedWindow> _getEditorWindow;
   readonly WindowSizeStore _sizes;

   ///<summary>Those that are open, in which the person reads code of the document by itself.</summary>
   readonly List<Window> _codeWindows = [];

   ///<param name="getEditorWindow">Gives what the editor is in while a person can open a window from it.</param>
   ///<param name="sizes">Has the sizes of the last ones.</param>
   internal WindowsInFrontOfIde(Func<IEmbeddedWindow> getEditorWindow, WindowSizeStore sizes) => (_getEditorWindow, _sizes) = (getEditorWindow, sizes);

   ///<summary>Shows a window to edit a diagram in. Ends once it's closed.</summary>
   internal Task ShowDiagramWindow(Window window) => Show(window, WindowKind.Diagram);

   ///<summary>Shows a window to read code in by itself. Ends once it's closed.</summary>
   internal async Task ShowCodeWindow(Window window)
   {
      EditorAppearance.Follow(window);
      _codeWindows.Add(window);
      try
      {
         await Show(window, WindowKind.Code);
      }
      finally
      {
         _codeWindows.Remove(window);
      }
   }

   ///<summary>To be done as the tab is closed: the links in them would lead nowhere.</summary>
   internal void CloseCodeWindows()
   {
      foreach(var window in _codeWindows.ToList()) window.Close();
   }

   Task Show(Window window, WindowKind kind)
   {
      _sizes.Follow(window, kind);
      return _getEditorWindow().ShowInFrontOfTheIde(window);
   }
}
