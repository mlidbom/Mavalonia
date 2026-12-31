namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.SkiaDrawing.Texts;

///<summary>A part of a text of a diagram that has to be drawn by itself, in a font that has all of it.</summary>
readonly record struct TextRun(string Text, double Width);
