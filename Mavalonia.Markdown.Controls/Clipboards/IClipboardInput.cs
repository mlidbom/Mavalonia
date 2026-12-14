namespace Mavalonia.Markdown.Controls.Clipboards;

///<summary>What a person does with the clipboard in one of the views of a <see cref="MarkdownEditor"/>.</summary>
interface IClipboardInput
{
   ///<summary>Puts what is selected on the clipboard: as the text that is seen, and as its markdown for our editor. Does nothing when nothing is selected.</summary>
   Task Copy();

   ///<summary>Puts what is selected on the clipboard as <see cref="Copy"/> does, but with its markdown as the text. Does nothing when nothing is selected.</summary>
   Task CopyAsMarkdown();

   ///<summary>Puts what is selected on the clipboard, and deletes it. Does nothing when nothing is selected.</summary>
   Task Cut();

   ///<summary>Pastes what is on the clipboard in place of the selection: rich text as the markdown for it.</summary>
   Task Paste();

   ///<summary>Pastes only the text of what is on the clipboard, in place of the selection, as it is: where text is rendered, what would be markup in it is escaped.</summary>
   Task PasteText();

   ///<summary>Pastes what is on the clipboard as a quote, in place of the selection.</summary>
   Task PasteAsQuote();
}
