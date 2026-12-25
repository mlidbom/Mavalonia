using Microsoft.VisualStudio;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.TextManager.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Documents;

///<summary>Waits until Visual Studio has read a file into the text buffer that it's to be in, which it does only after it has made the tab that shows it.</summary>
sealed class ReadingOfAFile : IVsTextBufferDataEvents
{
   readonly IConnectionPoint _events;
   readonly uint _subscription;
   readonly Action _whenDone;

   ///<param name="textBuffer">The text buffer, which has no text yet.</param>
   ///<param name="whenDone">Called once, on the UI thread.</param>
   internal ReadingOfAFile(IVsTextLines textBuffer, Action whenDone)
   {
      _whenDone = whenDone;
      var events = typeof(IVsTextBufferDataEvents).GUID;
      ((IConnectionPointContainer)textBuffer).FindConnectionPoint(ref events, out _events);
      _events.Advise(this, out _subscription);
   }

   int IVsTextBufferDataEvents.OnLoadCompleted(int isReload)
   {
      _events.Unadvise(_subscription);
      _whenDone();
      return VSConstants.S_OK;
   }

   void IVsTextBufferDataEvents.OnFileChanged(uint changes, uint attributes) {}
}
