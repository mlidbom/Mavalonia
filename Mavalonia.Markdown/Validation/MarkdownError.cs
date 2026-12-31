using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Validation;

///<summary>An error in a markdown text, for whoever writes the text to correct it.</summary>
///<param name="Line">The line of the text that it's on. The first is 1.</param>
///<param name="Column">Where on that line it is. The first character is 1.</param>
///<param name="Message">What is wrong, and often how to write it instead. What is between backticks in it is code.</param>
public sealed record MarkdownError(int Line, int Column, string Message)
{
   ///<summary>All of it, such as <c>Line 14, column 11: Expected label text or `]`, got `(`.</c></summary>
   public override string ToString() => $"{new TextPosition(Line, Column)}: {Message}";
}
