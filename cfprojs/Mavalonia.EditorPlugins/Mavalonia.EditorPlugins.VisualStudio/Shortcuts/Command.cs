using Microsoft.VisualStudio;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>A command of Visual Studio, or of an extension of it.</summary>
///<param name="Group">The group of commands that it's in.</param>
///<param name="Number">Its number in the group.</param>
sealed record Command(Guid Group, uint Number)
{
   ///<summary>Has the active window, or else Visual Studio, execute it. Returns when it's done, also when it opens a dialog. Does nothing when it's disabled now, as for a key that is bound to it.</summary>
   internal void Execute()
   {
      var visualStudio = (IOleCommandTarget)Package.GetGlobalService(typeof(SUIHostCommandDispatcher));
      var group = Group;
      OLECMD[] state = [new() { cmdID = Number }];
      if(ErrorHandler.Failed(visualStudio.QueryStatus(ref group, 1, state, IntPtr.Zero)) || (state[0].cmdf & (uint)OLECMDF.OLECMDF_ENABLED) == 0) return;

      visualStudio.Exec(ref group, Number, (uint)OLECMDEXECOPT.OLECMDEXECOPT_DODEFAULT, IntPtr.Zero, IntPtr.Zero); // It tells the user itself when it fails.
   }
}
