using Avalonia.Input;

namespace Mavalonia.Markdown.Controls.Clipboards;

///<summary>The formats that we have on the clipboard besides text.</summary>
static class ClipboardFormats
{
   ///<summary>Rich text, as on the clipboard of Windows.</summary>
   internal static readonly DataFormat<byte[]> Html = DataFormat.CreateBytesPlatformFormat("HTML Format");

   ///<summary>The markdown of what is copied, which the text and the rich text beside it show. Pasting in our editor takes it as it is.</summary>
   ///<remarks>
   /// Not the format of <see cref="TextIsMarkdown"/> with a value: a Mavalonia older than 0.17.0, which knows that format only as a marker,<br/>
   /// would paste the text as markdown, without the formatting, rather than the rich text.
   ///</remarks>
   internal static readonly DataFormat<string> Markdown = DataFormat.CreateStringApplicationFormat("Mavalonia.CopiedMarkdown");

   ///<summary>What a Mavalonia older than 0.17.0 put beside what it copied, empty, to say that the text is markdown, which the rich text was made from.</summary>
   internal static readonly DataFormat<string> TextIsMarkdown = DataFormat.CreateStringApplicationFormat("Mavalonia.Markdown");
}
