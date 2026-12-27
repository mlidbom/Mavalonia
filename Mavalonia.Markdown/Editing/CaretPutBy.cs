namespace Mavalonia.Markdown.Editing;

///<summary>What has put the caret of a <see cref="RenderedEditor"/> where it is, and with it the other end of what is selected.</summary>
enum CaretPutBy
{
   ///<summary>Nothing that was done in the editor: it's where that was started, or where it was left in the source.</summary>
   Others,

   ///<summary>A person, or the application, has selected something, if only a place.</summary>
   ASelection,

   ///<summary>It's where an edit has left it.</summary>
   AnEdit
}
