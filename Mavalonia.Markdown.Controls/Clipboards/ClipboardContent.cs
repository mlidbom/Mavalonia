using Avalonia.Input;
using Avalonia.Input.Platform;
using Mavalonia.Markdown.Html;

namespace Mavalonia.Markdown.Controls.Clipboards;

///<summary>What there is on the clipboard to paste: text, and the markdown for it.</summary>
class ClipboardContent
{
   ClipboardContent(string text, string markdown)
   {
      Text = text;
      Markdown = markdown;
   }

   internal static async Task<ClipboardContent> ReadFrom(IClipboard clipboard)
   {
      using var data = await clipboard.TryGetDataAsync();
      if(data is null) return new ClipboardContent("", "");

      var text = await data.TryGetTextAsync() ?? "";
      return new ClipboardContent(text, await MarkdownIn(data, text));
   }

   ///<summary>The markdown that a Mavalonia copied, or else that of the rich text, or else the text, which may be markdown already.</summary>
   static async Task<string> MarkdownIn(IAsyncDataTransfer data, string text)
   {
      if(await data.TryGetValueAsync(ClipboardFormats.Markdown) is {} markdown) return markdown;
      if(data.Contains(ClipboardFormats.TextIsMarkdown)) return text;
      return await data.TryGetValueAsync(ClipboardFormats.Html) is {} html ? MarkdownOf(CopiedHtml.ParseHtmlFormatOfWindows(html), text) : text;
   }

   static string MarkdownOf(CopiedHtml html, string text) => TellsMoreThan(html, text) ? html.Markdown : text;

   ///<summary>Whether the rich text <paramref name="html"/> tells more than <paramref name="text"/>: not when it's empty, nor when it's nothing but code, as a code editor copies it, beside text, which is that code.</summary>
   static bool TellsMoreThan(CopiedHtml html, string text) => !html.IsEmpty && (!html.IsNothingButCode || text.Length == 0);

   ///<summary>The text alone. Empty when there is none.</summary>
   internal string Text { get; }

   ///<summary>The markdown for what is on the clipboard. Empty when there is none.</summary>
   internal string Markdown { get; }
}
