using JetBrains.Annotations;

namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>How a char is formatted.</summary>
///<param name="Formats">Such as bold.</param>
///<param name="Link">The link whose label the char is in, if any.</param>
///<param name="InlineObject">The image that the char describes, or the link that the application draws in place of the char, or either of them that the char is where a person writes. Null when it's none of these.</param>
///<param name="IsShownAsSource">Whether the char belongs to markdown that isn't rendered but shown as it is written, such as inline HTML.</param>
public readonly record struct TextFormatting(TextFormats Formats, Link? Link = null, bool IsShownAsSource = false, InlineObject? InlineObject = null)
{
   public static readonly TextFormatting None = new(TextFormats.None);

   ///<summary>The image that the char describes, or that it is where a person writes, if any.</summary>
   public InlineImage? Image => InlineObject as InlineImage;

   ///<summary>Where a click on the char leads: to where the link does that it's in, or else to the image. Null when it's in neither.</summary>
   internal string? Target => Link?.Target ?? InlineObject?.Address;

   ///<summary>Whether text formatted so looks the same as text formatted as <paramref name="other"/>.</summary>
   internal bool LooksLike(TextFormatting other) => Formats == other.Formats && Link?.Target == other.Link?.Target && IsShownAsSource == other.IsShownAsSource && HasAnObjectThatLooksLikeThatOf(other);

   bool HasAnObjectThatLooksLikeThatOf(TextFormatting other) => InlineObject is null ? other.InlineObject is null : other.InlineObject is {} others && InlineObject.LooksLike(others);

   ///<summary>Whether white space formatted so looks the same as white space formatted as <paramref name="other"/>: whether both are code, or neither is.</summary>
   ///<remarks>
   /// Code shows on white space, in its background and in the width of a space of its font. Bold and italic don't show on it.<br/>
   /// Strikethrough shows on it too, but markdown can't start or end strikethrough at white space, so a change written anew moves it on white space to fit the chars around it: counting it would make some changes look wrong that are right.<br/>
   /// The underline of a link shows on white space as well, and isn't counted either.
   ///</remarks>
   internal bool LooksTheSameOnWhiteSpaceAs(TextFormatting other) => Has(TextFormats.Code) == other.Has(TextFormats.Code);

   ///<summary>Whether an object formatted so looks the same as one formatted as <paramref name="other"/>: whether it's the same image, in the same link or in none, or the same link. No <see cref="Formats"/> show on an object.</summary>
   internal bool LooksTheSameOnAnObjectAs(TextFormatting other) => LooksLike(other with { Formats = Formats });

   [PublicAPI]
   public bool Has(TextFormats format) => Formats.HasFlag(format);

   internal TextFormatting With(TextFormats format) => this with { Formats = Formats | format };
   internal TextFormatting Without(TextFormats format) => this with { Formats = Formats & ~format };
   internal TextFormatting WithToggled(TextFormats format) => Has(format) ? Without(format) : With(format);
}
