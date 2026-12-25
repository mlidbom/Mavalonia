using Avalonia.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>The windows of the IDE that editors are shown in.</summary>
interface IWindowsOfTheIde
{
   ///<summary>Shows <paramref name="content"/> in the IDE's window <paramref name="window"/>, all over it.</summary>
   ///<param name="content">What to show. It's in no other window.</param>
   ///<param name="window">The window, by the number that Windows has given it.</param>
   ///<param name="focusChanged">To be told when <paramref name="content"/> gets the keyboard focus, with true, and when it loses it, with false.</param>
   IEmbeddedWindow Embed(Control content, nint window, Action<bool> focusChanged);
}
