using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>What Visual Studio has around the content of a tab.</summary>
readonly struct FrameOfATab(IVsWindowFrame frame)
{
   ///<summary>Whether Visual Studio takes the tab, among all its windows, for the one that the user works in.</summary>
   internal bool IsActive => ErrorHandler.Succeeded(((IVsMonitorSelection)Package.GetGlobalService(typeof(SVsShellMonitorSelection))).GetCurrentElementValue((uint)VSConstants.VSSELELEMID.SEID_WindowFrame, out var active)) && active == frame;

   internal void Show() => ErrorHandler.ThrowOnFailure(frame.Show());
}
