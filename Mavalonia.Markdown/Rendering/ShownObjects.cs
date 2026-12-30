using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering;

///<summary>Which images and links are shown as one thing in a text that a person writes: the images that are loaded, and the links that the application draws, but for one whose markup the person is writing. The other images are shown as their markup, and the other links as their text.</summary>
sealed record ShownObjects
{
   internal static readonly ShownObjects None = new();

   ///<summary>The <see cref="InlineImage.Source"/> of each image that is loaded.</summary>
   internal ImmutableHashSet<string> LoadedImages { get; init; } = [];

   ///<summary>The <see cref="Link.Target"/> of each link that the application draws.</summary>
   internal ImmutableHashSet<string> DrawnLinks { get; init; } = [];

   ///<summary>What is selected: an object is shown as it's written while this starts or ends inside its markup. Null for wherever it is.</summary>
   internal SourceRange? Selected { get; init; }

   internal bool AreAny => LoadedImages.Count + DrawnLinks.Count > 0;

   ///<summary>Whether they are the same objects, for two dialects that read the same to be equal.</summary>
   public bool Equals(ShownObjects? other) => other is not null && Selected == other.Selected && LoadedImages.SetEquals(other.LoadedImages) && DrawnLinks.SetEquals(other.DrawnLinks);

   public override int GetHashCode() => HashCode.Combine(LoadedImages.Count, DrawnLinks.Count, Selected);

   internal bool Include(InlineObject inlineObject) => CanBeShown(inlineObject) && !(Selected is {} selected && inlineObject.IsWrittenAt(selected));

   bool CanBeShown(InlineObject inlineObject) => (inlineObject is DrawableLink ? DrawnLinks : LoadedImages).Contains(inlineObject.Address);

   ///<summary>
   /// The same objects of <paramref name="rendered"/>, with <see cref="Selected"/> as null unless it's in the markup of one of them.<br/>
   /// What is rendered is then the same wherever else the caret is, and what is made of it, such as its layout, is used again as the caret moves.
   ///</summary>
   internal ShownObjects WithSelectedOnlyInTheMarkupOfAnObjectIn(RenderedMarkdown rendered)
   {
      var isInTheMarkupOfAnObject = AreAny && Selected is {} selected && rendered.Objects.Any(it => it.IsWrittenAt(selected));
      return isInTheMarkupOfAnObject ? this : this with { Selected = null };
   }

   ///<summary>
   /// Those that are shown after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says.<br/>
   /// What was selected in it is after what replaces it, as the caret is after what is typed: so the markup that a person writes in stays shown with each char that they type.
   ///</summary>
   internal ShownObjects AfterReplacing(SourceRange replaced, int length) => Selected is {} selected ? this with { Selected = selected.After(replaced, length) } : this;
}
