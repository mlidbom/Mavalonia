using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>Something that a <see cref="DiagramCaption"/> says, on one line of it.</summary>
///<param name="Text">What it says.</param>
///<param name="Link">What a click on it does. Null when it's no link.</param>
readonly record struct PartOfACaption(TextLayout Text, CaptionLink? Link);
