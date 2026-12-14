using Avalonia.Input;
using Avalonia.Input.Platform;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Html;

namespace Mavalonia.Markdown.Controls.Clipboards;

///<summary>What is selected, to be put on the clipboard: as text, its markdown in a format of our own, and rich text for programs that take that.</summary>
class CopiedSelection
{
   readonly string _text;
   readonly string _markdown;
   readonly string _html;

   CopiedSelection(string text, SelectableMarkdown selectable)
   {
      _text = text;
      _markdown = selectable.SelectedMarkdown;
      _html = selectable.SelectedHtml;
   }

   ///<summary>Its text is the text that is seen, for programs that know nothing of markdown.</summary>
   internal static CopiedSelection AsItIsSeen(SelectableMarkdown selectable) => new(selectable.SelectedText, selectable);

   ///<summary>Its text is the markdown, for programs that take markdown as text, such as a terminal.</summary>
   internal static CopiedSelection AsMarkdown(SelectableMarkdown selectable) => new(selectable.SelectedMarkdown, selectable);

   internal async Task PutOn(IClipboard clipboard)
   {
      var item = new DataTransferItem();
      item.SetText(_text);
      item.Set(ClipboardFormats.Markdown, _markdown);
      if(_html.Length > 0) item.Set(ClipboardFormats.Html, HtmlFormatOfWindows.Write(_html));

#pragma warning disable CA2000 //review: The clipboard owns what is put on it, and disposes it once it is no longer used: IClipboard.SetDataAsync says that its caller must not dispose it.
      var content = new DataTransfer();
#pragma warning restore CA2000
      content.Add(item);
      await clipboard.SetDataAsync(content);
   }
}
