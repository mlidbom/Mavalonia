using Avalonia.Media.TextFormatting;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>What is drawn as one thing instead of some chars of a text: an <see cref="InlineObject"/>, or a diagram.</summary>
abstract class DrawnObject : DrawableTextRun
{
   ///<param name="start">The index of the first of those chars.</param>
   ///<param name="length">How many they are.</param>
   ///<param name="properties">How they would look.</param>
   private protected DrawnObject(int start, int length, TextRunProperties properties)
   {
      Start = start;
      Length = length;
      Properties = properties;
   }

   internal int Start { get; }
   internal int End => Start + Length;

   public sealed override int Length { get; }
   public sealed override TextRunProperties Properties { get; }
}
