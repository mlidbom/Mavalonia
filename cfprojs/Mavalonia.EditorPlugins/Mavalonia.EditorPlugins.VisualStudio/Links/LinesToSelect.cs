using Microsoft.VisualStudio;
using Microsoft.VisualStudio.ComponentModelHost;
using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Outlining;
using Microsoft.VisualStudio.TextManager.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Links;

///<summary>The lines of a file that a link leads to, to be selected in its text editor, with what is collapsed in them expanded.</summary>
///<param name="first">The number of the first line, where that of the file is 1.</param>
///<param name="last">The number of the last.</param>
sealed class LinesToSelect(int first, int last)
{
   ///<summary>The caret goes to the start, so that that is what is seen of lines that are more than fit in the window.</summary>
   internal void SelectIn(IVsTextView view, IServiceProvider visualStudio)
   {
      ErrorHandler.ThrowOnFailure(view.GetBuffer(out var text));
      ErrorHandler.ThrowOnFailure(text.GetLineCount(out var count));
      var (firstLine, lastLine) = (Math.Min(first, count) - 1, Math.Min(last, count) - 1); // The file may be shorter than when the link was written.
      ErrorHandler.ThrowOnFailure(text.GetLengthOfLine(lastLine, out var endOfTheLastLine));

      ExpandWhatIsCollapsedIn(view, firstLine, lastLine, visualStudio);
      ErrorHandler.ThrowOnFailure(view.SetSelection(lastLine, endOfTheLastLine, firstLine, 0));
      ErrorHandler.ThrowOnFailure(view.EnsureSpanVisible(new TextSpan { iStartLine = firstLine, iEndLine = lastLine })); // Up to the start of the last line, whose end may be far to the right.
      ErrorHandler.ThrowOnFailure(view.EnsureSpanVisible(new TextSpan { iStartLine = firstLine, iEndLine = firstLine }));
   }

   static void ExpandWhatIsCollapsedIn(IVsTextView view, int firstLine, int lastLine, IServiceProvider visualStudio)
   {
      var components = visualStudio.GetService<SComponentModel, IComponentModel>();
      if(components.GetService<IVsEditorAdaptersFactoryService>().GetWpfTextView(view) is not {} textView) return;

      var text = textView.TextSnapshot;
      var lines = new SnapshotSpan(text.GetLineFromLineNumber(firstLine).Start, text.GetLineFromLineNumber(lastLine).End);
      components.GetService<IOutliningManagerService>().GetOutliningManager(textView)?.ExpandAll(lines, _ => true);
   }
}
