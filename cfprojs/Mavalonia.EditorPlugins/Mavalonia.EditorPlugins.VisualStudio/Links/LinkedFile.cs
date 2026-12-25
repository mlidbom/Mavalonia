using System.IO;
using System.Text;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Links;

///<summary>The file that a link in a document leads to.</summary>
///<remarks>
/// Anyone may have written the document, so the file is only ever shown in Visual Studio. It must be text for that:<br/>
/// when none of Visual Studio's editors can show a file, Visual Studio has Windows open it, which runs a program or a script.<br/>
/// Its text editor can't show a file that has a zero character, whatever the file is named.
///</remarks>
///<param name="link">The link.</param>
///<param name="document">The path of the document that it's in.</param>
sealed class LinkedFile(MessageToIde.OpenFile link, string document)
{
   ///<summary>In full. Null when the link isn't a path, which it needn't be, since anyone may have written it.</summary>
   internal string? Path { get; } = PathFrom(document, link.Path);

   static string? PathFrom(string document, string link)
   {
      try
      {
         return System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(document)!, link));
      }
      catch(Exception e) when(e is ArgumentException or NotSupportedException or PathTooLongException)
      {
         return null;
      }
   }

   ///<summary>Why it isn't shown, for the user. Null when it is.</summary>
   internal string? Obstacle
   {
      get
      {
         try
         {
            return !File.Exists(Path) ? $"There is no file {Path ?? link.Path}"
                 : IsText(Path!) ? null
                 : $"{Path} isn't text, so the link wasn't opened";
         }
         catch(Exception e) when(e is IOException or UnauthorizedAccessException)
         {
            return $"{Path} can't be read, so the link wasn't opened";
         }
      }
   }

   ///<summary>Whether every character is one that a text may have. It's stricter than Visual Studio's text editor, which declines only a zero character.</summary>
   static bool IsText(string path)
   {
      const int latin1 = 28591; // Has a character for each byte, so that a zero is seen as one, whatever the encoding is. Only a byte order mark says otherwise.
      using var reader = new StreamReader(path, Encoding.GetEncoding(latin1), detectEncodingFromByteOrderMarks: true);
      for(var character = reader.Read(); character != -1; character = reader.Read())
         if(character < '\t' || reader.CurrentEncoding is UTF32Encoding) // Which starts as UTF-16 does, and is full of zeros when it's read as that.
            return false;
      return true;
   }

   ///<summary>Shows it, in the text editor when the link leads to a line, which the Mavalonia editor doesn't go to. Tells the user in the status bar when it can't be shown.</summary>
   internal void Show(IServiceProvider visualStudio)
   {
      if(Obstacle is {} obstacle)
      {
         visualStudio.GetService<SVsStatusbar, IVsStatusbar>().SetText(obstacle);
         return;
      }

      var result = VsShellUtilities.TryOpenDocument(visualStudio, Path, link.Line is null ? VSConstants.LOGVIEWID.Primary_guid : VSConstants.LOGVIEWID.TextView_guid, out _, out _, out var tab);
      if(ErrorHandler.Failed(result))
      {
         visualStudio.GetService<SVsUIShell, IVsUIShell>().ReportErrorInfo(result);
         return;
      }

      ErrorHandler.ThrowOnFailure(tab.Show());
      if(link.Line is not {} line || VsShellUtilities.GetTextView(tab) is not {} view) return;

      if(link.LastLine is {} last) new LinesToSelect(line, last).SelectIn(view, visualStudio);
      else view.SetCaretPos(line - 1, 0);
   }
}
