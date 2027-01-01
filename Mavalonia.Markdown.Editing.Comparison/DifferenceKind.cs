namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>How the checkout differs from the last release in an edit. In the order that they are printed in: what is most likely a fault comes first.</summary>
enum DifferenceKind
{
   ///<summary>The release shows <see cref="EditCase.ExpectedText"/>, and the checkout doesn't.</summary>
   WrongTextNow,
   ThrowsNow,

   ///<summary>Neither shows <see cref="EditCase.ExpectedText"/>, but each another.</summary>
   OtherWrongText,

   ///<summary>The text is the same, but not what it's inside, or how it's formatted.</summary>
   ShownOtherwise,

   ///<summary>A person sees the same.</summary>
   MarkdownOrCaret,
   RightTextNow,
   ThrowsNoLonger,

   ///<summary>The document isn't read the same, so that the edit begins with something else.</summary>
   ShownOtherwiseBefore
}
