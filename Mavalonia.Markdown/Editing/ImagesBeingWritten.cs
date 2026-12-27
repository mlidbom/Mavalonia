using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing;

///<summary>The images whose markup a person is writing: the caret, or an end of what is selected, is in it. They're shown as they're written until the caret leaves them, and the others are shown as images once they're loaded.</summary>
class ImagesBeingWritten
{
   readonly RenderedDocument _document;

   internal ImagesBeingWritten(RenderedDocument document) => _document = document;

   ///<summary>Tells that an image is shown where its markup was, or the other way around.</summary>
   internal event Action? ShownOtherwise;

   ///<summary>What has put the caret where it is. Markup that it's in since <see cref="CaretPutBy.Others"/> have left it there isn't being written.</summary>
   internal CaretPutBy CaretPutBy { private get; set; } = CaretPutBy.Others;

   ///<summary>The images that are to be loaded: those that aren't yet, but for any whose address is being written, which may be half an address.</summary>
   ///<param name="selection">What is selected.</param>
   internal IEnumerable<InlineImage> OthersToLoad(TextSelection selection) => _document.Rendered.Images.Where(it => !_document.Images.Loaded.Contains(it.Source) && !IsTheAddressWritten(it, selection));

   ///<summary>The address is in the markup, or in the definition that the markup refers to.</summary>
   bool IsTheAddressWritten(InlineImage image, TextSelection selection) => IsTheMarkupWritten(image, selection) || IsTheDefinitionWritten(image, selection);

   bool IsTheMarkupWritten(InlineImage image, TextSelection selection) => WhereMarkupIsWritten(selection) is {} selected && image.IsWrittenAt(selected);

   ///<summary>Unlike in the markup, the caret is often there without anything being written, as at the end of a document that is opened.</summary>
   bool IsTheDefinitionWritten(InlineImage image, TextSelection selection) => CaretPutBy == CaretPutBy.AnEdit && image.IsDefinedAt(selection.Range);

   SourceRange? WhereMarkupIsWritten(TextSelection selection) => CaretPutBy == CaretPutBy.Others ? null : selection.Range;

   ///<summary>Shows the images that are loaded, but for those that are being written, where <paramref name="selection"/> is what is selected.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool ShowTheOthers(TextSelection selection) => ShowTheOthers(selection, _document.Images.Loaded);

   ///<inheritdoc cref="ShowTheOthers(TextSelection)"/>
   ///<param name="selection">What is selected.</param>
   ///<param name="loaded">The <see cref="InlineImage.Source"/> of each image that is loaded now.</param>
   internal bool ShowTheOthers(TextSelection selection, ImmutableHashSet<string> loaded)
   {
      var areShownOtherwise = _document.Show(new ShownImages { Loaded = loaded, Selected = WhereMarkupIsWritten(selection) });
      if(areShownOtherwise) ShownOtherwise?.Invoke();
      return areShownOtherwise;
   }
}
