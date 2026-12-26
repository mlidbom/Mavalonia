using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>Something that a <see cref="DiagramCaption"/> says, on one line of it.</summary>
///<param name="Text">What it says.</param>
///<param name="Target">Where it leads. Null when it's no link.</param>
readonly record struct PartOfACaption(TextLayout Text, string? Target);
