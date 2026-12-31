using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Diagrams;

///<summary>Why a diagram can't be drawn, for whoever describes it to correct it.</summary>
///<param name="Description">What describes the diagram.</param>
///<param name="Offset">Where the error is in the <paramref name="Description"/>. Null when it's of all of the diagram, such as when that is too large.</param>
///<param name="Message">What is wrong there, and often how to write it instead. What is between backticks in it is code.</param>
sealed record DiagramError(string Description, int? Offset, string Message)
{
   ///<summary>All that is to be shown, such as <c>Line 2, column 11: Expected `]`.</c></summary>
   internal string Text => Offset is {} offset ? $"{TextPosition.At(Description, offset)}: {Message}" : Message;

   ///<summary>The <see cref="Text"/>, divided into what is code and what isn't.</summary>
   internal IReadOnlyList<MessagePart> Parts => MessagePart.Split(Text);
}
