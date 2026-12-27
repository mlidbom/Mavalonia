namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>One <see cref="char"/> that is shown, and the markdown it stands for.</summary>
///<param name="Value">What is shown.</param>
///<param name="Source">The markdown that the char stands for. Usually that one char, but an escaped char is preceded by its backslash, an entity such as <c>&amp;amp;</c> is several,
/// and a line break includes what precedes the text on the next line, such as a quote mark.</param>
///<param name="Formatting">How it is formatted.</param>
public readonly record struct RenderedChar(char Value, SourceRange Source, TextFormatting Formatting)
{
   internal bool IsLineBreak => Value == '\n';
   public bool IsWhiteSpace => char.IsWhiteSpace(Value);

   ///<summary>The image that the char is, where a person writes. Null when it's none, and for each of the chars that describe an image where the text is only read.</summary>
   internal InlineImage? ShownImage => Value == InlineImage.StandIn ? Formatting.Image : null;

   internal bool IsAnImage => ShownImage is not null;

   ///<summary>What it's copied as where only text can be pasted: an image as its description.</summary>
   internal string Text => ShownImage?.Description ?? Value.ToString();
}
