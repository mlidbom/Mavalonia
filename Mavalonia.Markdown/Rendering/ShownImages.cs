using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering;

///<summary>Which images are shown in a text that a person writes: those that are loaded, but for one whose markup the person is writing. The others are shown as their markup.</summary>
sealed record ShownImages
{
   internal static readonly ShownImages None = new();

   ///<summary>The <see cref="InlineImage.Source"/> of each image that is loaded.</summary>
   internal ImmutableHashSet<string> Loaded { get; init; } = [];

   ///<summary>What is selected: an image is shown as its markup while this starts or ends inside that. Null for wherever it is.</summary>
   internal SourceRange? Selected { get; init; }

   internal bool AreAny => Loaded.Count > 0;

   ///<summary>Whether they are the same images, for two dialects that read the same to be equal.</summary>
   public bool Equals(ShownImages? other) => other is not null && Selected == other.Selected && Loaded.SetEquals(other.Loaded);

   public override int GetHashCode() => HashCode.Combine(Loaded.Count, Selected);

   internal bool Include(InlineImage image) => Loaded.Contains(image.Source) && !(Selected is {} selected && image.IsWrittenAt(selected));

   ///<summary>
   /// The same images of <paramref name="rendered"/>, with <see cref="Selected"/> as null unless it's in the markup of one of them.<br/>
   /// What is rendered is then the same wherever else the caret is, and what is made of it, such as its layout, is used again as the caret moves.
   ///</summary>
   internal ShownImages WithSelectedOnlyInTheMarkupOfAnImageIn(RenderedMarkdown rendered)
   {
      var isInTheMarkupOfAnImage = AreAny && Selected is {} selected && rendered.Images.Any(it => it.IsWrittenAt(selected));
      return isInTheMarkupOfAnImage ? this : this with { Selected = null };
   }

   ///<summary>
   /// Those that are shown after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says.<br/>
   /// What was selected in it is after what replaces it, as the caret is after what is typed: so the markup that a person writes in stays shown with each char that they type.
   ///</summary>
   internal ShownImages AfterReplacing(SourceRange replaced, int length)
   {
      return Selected is {} selected ? this with { Selected = new SourceRange(Move(selected.Start), Move(selected.End)) } : this;

      int Move(int offset) => offset < replaced.Start ? offset : offset <= replaced.End ? replaced.Start + length : offset + length - replaced.Length;
   }
}
