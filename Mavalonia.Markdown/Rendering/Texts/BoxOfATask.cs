using JetBrains.Annotations;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>The box of a task, as the char that it's shown as. It stands for what it's written as: <c>[ ]</c>, or <c>[x]</c> once the task is done.</summary>
///<remarks>It's in the text of what is only read. Where a person writes, a task is a <see cref="Blocks.TaskParagraph"/>.</remarks>
[PublicAPI]
public static class BoxOfATask
{
   public const char Empty = '☐';
   public const char Ticked = '☑';

   ///<summary>That of what a box is written as.</summary>
   internal const int LengthOfItsMarkup = 3;

   internal static char Of(bool isTicked) => isTicked ? Ticked : Empty;

   ///<summary>Whether a box is written as <paramref name="text"/>.</summary>
   internal static bool IsWrittenAs(string text) => text is "[ ]" or "[x]" or "[X]";
}
