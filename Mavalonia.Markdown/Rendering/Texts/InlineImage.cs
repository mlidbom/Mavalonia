namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>An image in a markdown text.</summary>
///<remarks>
/// Where the text is only read, each char of <see cref="Description"/> is shown, refers to the image, and stands for all of its markup.<br/>
/// Where a person writes, an image that is shown is one char, <see cref="InlineObject.StandIn"/>, and one that isn't is shown as its markup.
///</remarks>
public class InlineImage : InlineObject
{
   const string DescriptionOfAnImageWithoutOne = "image";

   ///<param name="source">Where the image is, as the markdown says it.</param>
   ///<param name="description">What the markdown describes it as, if anything.</param>
   ///<param name="markup">All of its markup.</param>
   ///<param name="markupOnOneLine">Its markup without line breaks.</param>
   internal InlineImage(string source, string description, SourceRange markup, string markupOnOneLine) : base(markup, markupOnOneLine)
   {
      Source = source;
      Description = string.IsNullOrWhiteSpace(description) ? DescriptionOfAnImageWithoutOne : description;
   }

   ///<summary>Where the image is, as the markdown says it.</summary>
   public string Source { get; }

   ///<summary>What the markdown describes the image as: <c>image</c> where it says nothing.</summary>
   public string Description { get; }

   internal override string Address => Source;
   internal override string Text => Description;
}
