namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>A link written in the markdown, and where its text is in the <see cref="PlainText"/>.</summary>
///<param name="Range">The whole of its text, whatever formatting is inside it, as in <c>[a **b** c](d)</c>.</param>
///<param name="Link">The link, such as where it leads.</param>
public readonly record struct LinkInPlainText(PlainTextRange Range, Link Link);
