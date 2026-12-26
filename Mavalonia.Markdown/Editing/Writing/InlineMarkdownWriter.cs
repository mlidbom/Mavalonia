using System.Text;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Writes a <see cref="FormattedText"/> as markdown.</summary>
partial class InlineMarkdownWriter
{
   static readonly TextFormats[] FormatsWithDelimiters = [TextFormats.Bold, TextFormats.Italic, TextFormats.Strikethrough];

   readonly IReadOnlyList<FormattedChar> _chars;
   readonly string _italicDelimiter;
   readonly StringBuilder _markdown = new();

   ///<summary>The markup that is open where we are writing, the outermost first.</summary>
   readonly List<OpenMarkup> _open = [];

   InlineMarkdownWriter(FormattedText text, string italicDelimiter)
   {
      _chars = WithFormattingThatDoesNotShowOnlyBetweenCharsThatHaveIt(text.Chars);
      _italicDelimiter = italicDelimiter;
   }

   ///<summary>The ways to write <paramref name="text"/>, the preferred first. Next to other markup, one may be read as intended where another isn't.</summary>
   internal static IEnumerable<string> WaysToWrite(FormattedText text) =>
      text.Chars.Any(it => it.Formatting.Has(TextFormats.Italic)) ? [Write(text, "*"), Write(text, "_")] : [Write(text, "*")];

   internal static string PreferredWayToWrite(FormattedText text) => WaysToWrite(text).First();

   static string Write(FormattedText text, string italicDelimiter) => new InlineMarkdownWriter(text, italicDelimiter).Write();

   ///<summary>Markup must start and end at a char that isn't white space: <c>**bold **</c> isn't bold. Nor is that of <c>**![a](b)**c</c>, and it would format nothing that is seen.</summary>
   static IReadOnlyList<FormattedChar> WithFormattingThatDoesNotShowOnlyBetweenCharsThatHaveIt(IReadOnlyList<FormattedChar> chars)
   {
      return [..chars.Select((it, index) => ShowsItsFormats(it) || it.IsCode ? it : FormattedAsTheCharsAroundIt(it, index))];

      static bool ShowsItsFormats(FormattedChar it) => !it.IsWhiteSpace && !it.IsAnImage;

      FormattedChar FormattedAsTheCharsAroundIt(FormattedChar formattedChar, int index) =>
         formattedChar with { Formatting = formattedChar.Formatting with { Formats = FormatsWithDelimiters.Aggregate(formattedChar.Formatting.Formats, (it, format) => IsBetweenCharsWith(format, index) ? it | format : it & ~format) } };

      bool IsBetweenCharsWith(TextFormats format, int index) =>
         chars.Take(index).LastOrDefault(ShowsItsFormats).Formatting.Has(format) && chars.Skip(index).FirstOrDefault(ShowsItsFormats).Formatting.Has(format);
   }

   string Write()
   {
      for(var index = 0; index < _chars.Count; index++)
      {
         CloseWhatDoesNotFormat(_chars[index]);
         OpenWhatFormatsFrom(index);
         //bug: A | in code is written as it is also in a cell of a table, where GitHub takes it for the end of the cell. Markdig
         //   doesn't, so the edit looks right to us: making a \| b in a cell code writes `a | b`. In a cell, it is to be \|.
         _markdown.Append(_chars[index].IsCode ? _chars[index].Value : _chars[index].Markdown);
      }

      CloseAllFrom(0);
      return _markdown.ToString();
   }

   void CloseWhatDoesNotFormat(FormattedChar formattedChar)
   {
      var firstToClose = _open.FindIndex(it => !it.Markup.Formats(formattedChar));
      if(firstToClose >= 0) CloseAllFrom(firstToClose);
   }

   void CloseAllFrom(int first)
   {
      for(var index = _open.Count - 1; index >= first; index--) _markdown.Append(_open[index].Closing);
      _open.RemoveRange(first, _open.Count - first);
   }

   void OpenWhatFormatsFrom(int index)
   {
      if(ToOpenAt(index).Count > 0) CloseCode(); // Nothing can be opened inside code.

      foreach(var markup in ToOpenAt(index).OrderBy(it => it.IsCode).ThenByDescending(it => LengthOf(it, index)).ThenByDescending(it => it.Link is not null)) Open(markup, index);
   }

   IReadOnlyList<Markup> ToOpenAt(int index) => [..Markup.Of(_chars[index]).Where(it => _open.All(open => open.Markup != it))];

   void CloseCode()
   {
      var openCode = _open.FindIndex(it => it.Markup.IsCode);
      if(openCode >= 0) CloseAllFrom(openCode);
   }

   void Open(Markup markup, int index)
   {
      var open = markup switch
      {
         { Link: {} link } => new OpenMarkup(markup, link.Opening, link.Closing),
         { Format: TextFormats.Bold } => new OpenMarkup(markup, "**", "**"),
         { Format: TextFormats.Italic } => new OpenMarkup(markup, _italicDelimiter, _italicDelimiter),
         { Format: TextFormats.Strikethrough } => new OpenMarkup(markup, "~~", "~~"),
         _ => OpenMarkup.OfCode(markup, new string([.._chars.Skip(index).Take(LengthOf(markup, index)).Select(it => it.Value)]))
      };

      _markdown.Append(open.Opening);
      _open.Add(open);
   }

   ///<summary>How many chars from <paramref name="index"/> that <paramref name="markup"/> formats.</summary>
   int LengthOf(Markup markup, int index) => _chars.Skip(index).TakeWhile(markup.Formats).Count();
}
