using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Formats the selected text, or, when all of it has the format already, takes the format away.</summary>
class TogglingAFormat
{
   readonly TextFormats _format;
   readonly IReadOnlyList<RenderedRange> _texts;
   readonly bool _allHaveTheFormat;

   internal TogglingAFormat(RenderedRange selected, TextFormats format)
   {
      _format = format;
      _texts = [..selected.PartInEachBlock.Where(HasTextToFormat)];
      _allHaveTheFormat = _texts.SelectMany(it => FormattedText.In(it).Chars).All(it => !it.ShowsItsFormats || it.Formatting.Has(format));
   }

   ///<summary>Whether <paramref name="part"/> is in a block whose text can be formatted, and has more in it than objects: no format shows on those.</summary>
   static bool HasTextToFormat(RenderedRange part) => part.Start.Block is Paragraph or Heading or TableCell && FormattedText.In(part).Chars.Any(it => !it.IsAnObject);

   ///<summary>Whether there is text whose format is taken away, rather than given: all of it has the format.</summary>
   internal bool TakesTheFormatAway => _texts.Count > 0 && _allHaveTheFormat;

   ///<summary>The changes to make, one after the other: each is made to what is rendered after the one before it. Null where no change looks right.</summary>
   internal IEnumerable<Func<RenderedMarkdown, SourceChange?>> Changes() =>
      _texts.Select(it => it.ByNumbers).Select<RangeByNumbers, Func<RenderedMarkdown, SourceChange?>>(text => rendered => Toggle(text.In(rendered)));

   SourceChange? Toggle(RenderedRange text) => PartOfADocument.WorkOut(text, ToggleInAPart);

   SourceChange? ToggleInAPart(RenderedRange text) => new TextReplacement(text, _allHaveTheFormat ? FormattedText.In(text).Without(_format) : FormattedText.In(text).With(_format)).ThatLooksRight();
}
