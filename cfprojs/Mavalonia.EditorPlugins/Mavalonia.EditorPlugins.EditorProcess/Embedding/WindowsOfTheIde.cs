using Avalonia.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>Those of the desktop.</summary>
sealed class WindowsOfTheIde : IWindowsOfTheIde
{
   public IEmbeddedWindow Embed(Control content, nint window, Action<bool> focusChanged) => new EmbeddedWindow(content, new NativeWindow(window), focusChanged);
}
