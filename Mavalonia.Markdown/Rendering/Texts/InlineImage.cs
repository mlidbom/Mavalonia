namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>An image in a markdown text.</summary>
///<remarks>
/// Where the text is only read, each char of <see cref="Description"/> is shown, refers to the image, and stands for all of its markup.<br/>
/// Where a person writes, an image that is shown is one char, <see cref="StandIn"/>, and one that isn't is shown as its markup: see <see cref="ShownImages"/>.
///</remarks>
public class InlineImage
{
   const string DescriptionOfAnImageWithoutOne = "image";

   ///<summary>The one char that an image is in a text that a person writes: U+FFFC, which Unicode has for an object that is put in a text.</summary>
   internal const char StandIn = (char)0xFFFC;

   ///<param name="source">Where the image is, as the markdown says it.</param>
   ///<param name="description">What the markdown describes it as, if anything.</param>
   ///<param name="markup">All of its markup.</param>
   ///<param name="markupOnOneLine">Its markup without line breaks.</param>
   internal InlineImage(string source, string description, SourceRange markup, string markupOnOneLine)
   {
      Source = source;
      Description = string.IsNullOrWhiteSpace(description) ? DescriptionOfAnImageWithoutOne : description;
      Markup = markup;
      MarkupOnOneLine = markupOnOneLine;
   }

   ///<summary>Where the image is, as the markdown says it.</summary>
   public string Source { get; }

   ///<summary>What the markdown describes the image as: <c>image</c> where it says nothing.</summary>
   public string Description { get; }

   ///<summary>All of its markup, such as <c>![A screenshot](shot.png)</c>.</summary>
   internal SourceRange Markup { get; }

   ///<summary>Its markup without line breaks, to be written elsewhere: what its lines start with, such as the mark of a quote, may be wrong there.</summary>
   internal string MarkupOnOneLine { get; }

   ///<summary>Where the markdown says the image is, when that's elsewhere than in <see cref="Markup"/>, as for <c>![A screenshot][shot]</c>. Null otherwise.</summary>
   internal SourceRange? DefinitionRange { get; init; }

   ///<summary>The markdown in <see cref="DefinitionRange"/>, such as <c>[shot]: shot.png</c>.</summary>
   internal string? Definition { get; init; }

   ///<summary>Whether <paramref name="selected"/> starts or ends inside the markup, as the caret does while a person writes it.</summary>
   internal bool IsWrittenAt(SourceRange selected) => IsInsideTheMarkup(selected.Start) || IsInsideTheMarkup(selected.End);

   bool IsInsideTheMarkup(int offset) => Markup.Start < offset && offset < Markup.End;

   ///<summary>Whether <paramref name="selected"/> starts or ends in the <see cref="Definition"/>, or at either end of that.</summary>
   internal bool IsDefinedAt(SourceRange selected) => DefinitionRange is {} definition && (definition.Touches(selected.Start) || definition.Touches(selected.End));
}
