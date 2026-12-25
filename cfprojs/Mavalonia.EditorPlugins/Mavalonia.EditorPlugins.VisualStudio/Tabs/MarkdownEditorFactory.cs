using System.Runtime.InteropServices;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.ComponentModelHost;
using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.TextManager.Interop;
using IOleServiceProvider = Microsoft.VisualStudio.OLE.Interop.IServiceProvider;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>Makes the tabs in which Visual Studio opens Markdown files with Mavalonia.</summary>
[Guid("0b8f1ac7-0f0e-4c5c-8e0a-3f3c4e0f9d21")]
sealed class MarkdownEditorFactory(Editors editors) : IVsEditorFactory
{
   IOleServiceProvider? _visualStudio;

   int IVsEditorFactory.SetSite(IOleServiceProvider visualStudio)
   {
      _visualStudio = visualStudio;
      return VSConstants.S_OK;
   }

   int IVsEditorFactory.Close() => VSConstants.S_OK;

   ///<summary>Only for the view that a file is opened in when no other is asked for. So a click on a search result, View Code and the like open the text editor.</summary>
   int IVsEditorFactory.MapLogicalView(ref Guid logicalView, out string? physicalView)
   {
      physicalView = null;
      return logicalView == VSConstants.LOGVIEWID.Primary_guid ? VSConstants.S_OK : VSConstants.E_NOTIMPL;
   }

   int IVsEditorFactory.CreateEditorInstance(uint how, string path, string physicalView, IVsHierarchy hierarchy, uint item, IntPtr existingDocument, out IntPtr view, out IntPtr document, out string caption, out Guid commandScope, out int windowFlags)
   {
      view = IntPtr.Zero;
      document = IntPtr.Zero;
      caption = "";
      commandScope = typeof(MarkdownEditorFactory).GUID;
      windowFlags = 0;

      if(!MarkdownFile.IsAt(path)) return VSConstants.VS_E_UNSUPPORTEDFORMAT; // Then Visual Studio goes on to the editor that has the next highest priority.
      if(TextBufferOf(existingDocument) is not {} textBuffer) return VSConstants.VS_E_INCOMPATIBLEDOCDATA;

#pragma warning disable CA2000 // Dispose objects before losing scope: Visual Studio disposes of the tab when it closes it.
      view = Marshal.GetIUnknownForObject(new MarkdownTab(textBuffer, editors));
#pragma warning restore CA2000
      document = Marshal.GetIUnknownForObject(textBuffer);
      return VSConstants.S_OK;
   }

   ///<summary>The text buffer that the file is open in already, such as in the text editor. A new one, which Visual Studio then reads the file into, when it isn't open. Null when it's open as something other than text.</summary>
   IVsTextLines? TextBufferOf(IntPtr existingDocument) => existingDocument == IntPtr.Zero
                                                             ? (IVsTextLines)Adapters.CreateVsTextBufferAdapter(_visualStudio!)
                                                             : Marshal.GetObjectForIUnknown(existingDocument) as IVsTextLines;

   static IVsEditorAdaptersFactoryService Adapters => ((IComponentModel)Package.GetGlobalService(typeof(SComponentModel))).GetService<IVsEditorAdaptersFactoryService>();
}
