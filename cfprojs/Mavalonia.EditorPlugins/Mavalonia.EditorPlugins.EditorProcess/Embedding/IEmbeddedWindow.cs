using Avalonia.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>What an editor is shown in while it's in a window of the IDE. Disposing it takes the editor out, for another to show.</summary>
interface IEmbeddedWindow : IDisposable
{
   ///<summary>Fills the window of the IDE, whose size, or the scale of whose monitor, may have changed.</summary>
   void Fit();

   ///<summary>Takes the keyboard focus, if the IDE's window has the focus among those of the desktop.</summary>
   void Focus();

   ///<summary>Shows <paramref name="window"/>, which isn't shown yet, over the middle of the IDE. It stays in front of that, and doesn't keep the person from using it. Ends once the window is closed.</summary>
   Task ShowInFrontOfTheIde(Window window);
}
