namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Where the text is, on one line of <see cref="TextOfLines"/>.</summary>
///<param name="Start">Where it starts, which may be inside a tab. What is left of that is shown as spaces.</param>
///<param name="End">The offset after its last character.</param>
readonly record struct TextOfALine(LineColumn Start, int End);
