using Mavalonia.Markdown.Editing.Comparison.Cases;

namespace Mavalonia.Markdown.Editing.Comparison.Differences;

///<summary>How the checkout differs from the last release in an edit. In the order that they are printed in: what is most likely a fault comes first.</summary>
enum DifferenceKind
{
   ///<summary>The release shows <see cref="EditCase.ExpectedText"/>, and the checkout doesn't.</summary>
   ExpectedTextLost,

   ///<summary>The checkout throws.</summary>
   ExceptionIntroduced,

   ///<summary>Neither shows <see cref="EditCase.ExpectedText"/>, but each another.</summary>
   UnexpectedTextChanged,

   ///<summary>The text is the same, but not what it's inside, or how it's formatted.</summary>
   BlocksOrFormatting,

   ///<summary>A person sees the same.</summary>
   MarkdownOrCaret,

   ///<summary>The checkout shows <see cref="EditCase.ExpectedText"/>, and the release doesn't.</summary>
   ExpectedTextGained,

   ///<summary>The release throws, and the checkout doesn't.</summary>
   ExceptionRemoved,

   ///<summary>The document isn't read the same, so that the edit begins with something else.</summary>
   InitialRendering
}
