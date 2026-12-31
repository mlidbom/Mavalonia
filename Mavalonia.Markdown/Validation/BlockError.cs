using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Validation;

///<summary>An error in a block of a markdown text.</summary>
///<param name="Offset">Where in the text it is.</param>
///<param name="Message">As <see cref="MarkdownError.Message"/>.</param>
sealed record BlockError(int Offset, string Message)
{
   internal MarkdownError In(string markdown)
   {
      var (line, column) = TextPosition.At(markdown, Offset);
      return new MarkdownError(line, column, Message);
   }
}
