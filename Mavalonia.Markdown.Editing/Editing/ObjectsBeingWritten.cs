using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing;

///<summary>The images and links whose markup a person is writing: the caret, or an end of what is selected, is in it. They're shown as they're written until the caret leaves them. The other images are shown as images once they're loaded, and the application draws the other links that it can.</summary>
class ObjectsBeingWritten
{
   readonly RenderedDocument _document;

   internal ObjectsBeingWritten(RenderedDocument document)
   {
      _document = document;
      LoadedImages = document.Objects.LoadedImages;
      DrawnLinks = document.Objects.DrawnLinks;
   }

   ///<summary>Tells that an object is shown where it was shown as it's written, or the other way around.</summary>
   internal event Action? ShownOtherwise;

   ///<summary>See <see cref="ShownObjects.LoadedImages"/>.</summary>
   internal ImmutableHashSet<string> LoadedImages { private get; set; }

   ///<summary>See <see cref="ShownObjects.DrawnLinks"/>.</summary>
   internal ImmutableHashSet<string> DrawnLinks { private get; set; }

   ///<summary>What has put the caret where it is. Markup that it's in since <see cref="CaretPutBy.Others"/> have left it there isn't being written.</summary>
   internal CaretPutBy CaretPutBy { private get; set; } = CaretPutBy.Others;

   ///<summary>The images that are to be loaded: those that aren't yet, but for any whose address is being written, which may be half an address.</summary>
   ///<param name="selection">What is selected.</param>
   internal IEnumerable<InlineImage> OtherImagesToLoad(TextSelection selection) =>
      _document.Rendered.Objects.OfType<InlineImage>().Where(it => !LoadedImages.Contains(it.Source) && !IsTheAddressWritten(it, selection));

   ///<summary>The address is in the markup, or in the definition that the markup refers to.</summary>
   bool IsTheAddressWritten(InlineImage image, TextSelection selection) => IsTheMarkupWritten(image, selection) || IsTheDefinitionWritten(image, selection);

   bool IsTheMarkupWritten(InlineImage image, TextSelection selection) => WhereMarkupIsWritten(selection) is {} selected && image.IsWrittenAt(selected);

   ///<summary>Unlike in the markup, the caret is often there without anything being written, as at the end of a document that is opened.</summary>
   bool IsTheDefinitionWritten(InlineImage image, TextSelection selection) => CaretPutBy == CaretPutBy.AnEdit && image.IsDefinedAt(selection.Range);

   SourceRange? WhereMarkupIsWritten(TextSelection selection) => CaretPutBy == CaretPutBy.Others ? null : selection.Range;

   ///<summary>Shows the images that are loaded, and the links that the application draws, but for those that are being written, where <paramref name="selection"/> is what is selected.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool ShowTheOthers(TextSelection selection)
   {
      var areShownOtherwise = _document.Show(new ShownObjects { LoadedImages = LoadedImages, DrawnLinks = DrawnLinks, Selected = WhereMarkupIsWritten(selection) });
      if(areShownOtherwise) ShownOtherwise?.Invoke();
      return areShownOtherwise;
   }
}
