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

   ///<summary>The object that the char is, where a person writes. Null when it's none, and for each of the chars that an object is shown in place of where the text is only read.</summary>
   internal InlineObject? ShownObject => Value == InlineObject.StandIn ? Formatting.InlineObject : null;

   internal bool IsAnObject => ShownObject is not null;

   ///<summary>What it's copied as where only text can be pasted: an image as its description, and a link as its text.</summary>
   internal string Text => ShownObject?.Text ?? Value.ToString();

   ///<summary>What it is in the <see cref="PlainText"/>, for a person to find it by: a link that the application draws is the text that the markdown has for it.</summary>
   internal string TextToFindItBy => ShownObject is DrawableLink link ? link.Text : Value.ToString();
}
