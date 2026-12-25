namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>What an editor is shown in while it's in a window of the IDE. Disposing it takes the editor out, for another to show.</summary>
interface IEmbeddedWindow : IDisposable
{
   ///<summary>Fills the window of the IDE, whose size, or the scale of whose monitor, may have changed.</summary>
   void Fit();

   ///<summary>Takes the keyboard focus, if the IDE's window has the focus among those of the desktop.</summary>
   void Focus();
}
