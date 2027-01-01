using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;
using Testalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.WindowSizes;

///<summary>The folder in which a <see cref="WindowSizeStore"/> stores the sizes of windows during a specification, rather than where that of the user does.</summary>
sealed class WindowSizesFolder : IDisposable
{
   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-window-sizes-");

   internal string FullName => _folder.FullName;

   ///<summary>Closes all windows, and then deletes the folder. The store would create it again for a window that is closed later, as it stores the size of each then.</summary>
   public void Dispose()
   {
      IDesktop.Current.CloseAllWindows();
      _folder.Delete(recursive: true);
   }
}
