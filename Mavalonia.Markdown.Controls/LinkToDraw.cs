namespace Mavalonia.Markdown.Controls;

///<summary>A link written in the markdown, for the application to draw in place of its text: see <see cref="Rendered.RenderedMarkdownView.DrawLink"/>.</summary>
///<param name="Target">Where the link leads, as the markdown says it: the <see cref="LinkClickedEventArgs.Target"/> of a click on it.</param>
///<param name="Text">Its text in the markdown, on one line and without the markup inside it, such as to show where the application no longer knows what the link leads to.</param>
///<param name="FontSize">The font size of the text that the link is in. That of a heading is larger than that of other text.</param>
public readonly record struct LinkToDraw(string Target, string Text, double FontSize);
