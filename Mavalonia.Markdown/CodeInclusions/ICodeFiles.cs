namespace Mavalonia.Markdown.CodeInclusions;

///<summary>The files that markdown includes code from. <see cref="LocalCodeFiles"/> are those beside a markdown file.</summary>
public interface ICodeFiles
{
   ///<summary>The text of the file at <paramref name="path"/>. Null when there is none to show.</summary>
   ///<remarks>
   /// Anyone may have written the markdown, such as an AI. So read only what whoever sees it may see, and what can be read without telling anybody of it: a file on another machine may give that machine what it takes to log in as the user.<br/>
   /// It's asked for on the UI thread, and an exception in it surfaces on the dispatcher.
   ///</remarks>
   ///<param name="path">Where the file is, as the markdown says it.</param>
   Task<string?> TextOf(string path);

   ///<summary>Tells that some of the files may be other than they were, on any thread. Those that are shown are then read anew.</summary>
   event EventHandler? Changed;
}
