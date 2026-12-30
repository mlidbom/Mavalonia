using Markdig.Extensions.TaskLists;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>Reads the text of one block.</summary>
class TextReader
{
   readonly string _markdown;
   readonly BlockContainers _containers;
   readonly int _shift;
   readonly RenderedTextBuilder _text;

   ///<param name="markdown">All of the markdown that the block is in.</param>
   ///<param name="containers">The containers that the block is inside.</param>
   ///<param name="shift">How much further on everything is than Markdig says.</param>
   ///<param name="start">Where the text starts. What is before that isn't read, such as the box of a task.</param>
   internal TextReader(string markdown, BlockContainers containers, int shift = 0, int start = 0)
   {
      _markdown = markdown;
      _containers = containers;
      _shift = shift;
      _text = new RenderedTextBuilder(markdown, containers, start);
   }

   internal required MarkdownDialect Dialect { private get; init; }

   bool IsForReading => Dialect.IsForReading;

   ///<summary>The text of <paramref name="inlines"/>, or null when there is none.</summary>
   internal RenderedText? Read(ContainerInline? inlines, bool includeTrailingSpaces = true)
   {
      if(inlines is not null) ReadAll(inlines, TextFormatting.None);
      if(_text.IsEmpty) return null;

      if(includeTrailingSpaces && !IsForReading) _text.AddSpacesBeforeTheEndOfTheLine(_text.End);
      return _text.Text;
   }

   ///<summary>The markdown in <paramref name="range"/>, as ordinary text.</summary>
   internal RenderedText ReadAsText(SourceRange range)
   {
      _text.AddSource(range, TextFormatting.None);
      return _text.Text;
   }

   ///<summary>The markdown in <paramref name="range"/>, shown as the source it is.</summary>
   internal RenderedText ReadAsSource(SourceRange range)
   {
      _text.AddSource(range, TextFormatting.None with { IsShownAsSource = true });
      return _text.Text;
   }

   SourceRange RangeOf(MarkdownObject it) => new(it.Span.Start + _shift, it.Span.End + 1 + _shift);

   void ReadAll(ContainerInline inlines, TextFormatting formatting)
   {
      foreach(var inline in inlines) Read(inline, formatting);
   }

   void Read(Inline inline, TextFormatting formatting)
   {
      switch(inline)
      {
         case LiteralInline literal: ReadLiteral(literal, formatting); break;
         case EmphasisInline emphasis: ReadEmphasis(emphasis, formatting); break;
         case CodeInline code: ReadCode(code, formatting); break;
         case LinkInline { IsImage: true } image: ReadImage(ImageOf(image), formatting); break;
         case LinkInline { IsImage: false, FirstChild: not null } link: ReadLink(link, formatting); break;
         case AutolinkInline link: ReadAutolink(link, formatting); break;
         case TaskList task when IsForReading: _text.Add(BoxOfATask.Of(task.Checked), RangeOf(task), formatting); break;
         case TaskList task: ReadCharactersAlong(RangeOf(task), _markdown[task.Span.Start..(task.Span.End + 1)], formatting); break; // In what has become a cell of a table. That of a task is before the start of its text.
         case HtmlInline { IsALineBreak: true } lineBreak when IsForReading: _text.Add('\n', RangeOf(lineBreak), formatting); break;
         case HtmlInline { IsAComment: true } when IsForReading: break;
         case HtmlEntityInline entity: ReadEntity(entity, formatting); break;
         case LineBreakInline { NextSibling: null, Parent.Parent: null } when IsForReading: break; // What is on the next line is another block, such as a table.
         case LineBreakInline lineBreak: ReadLineBreak(lineBreak, formatting); break;
         case DelimiterInline delimiter: ReadCharactersAlong(RangeOf(delimiter), delimiter.ToLiteral(), formatting); break;
         case ContainerInline container and not LinkInline: ReadAll(container, formatting); break;
         default: _text.AddSource(RangeOf(inline), formatting with { IsShownAsSource = true }); break;
      }
   }

   void ReadLiteral(LiteralInline literal, TextFormatting formatting)
   {
      var range = RangeOf(literal);
      var text = literal.Content.ToString();
      if(literal.IsFirstCharacterEscaped)
      {
         var escaped = range with { End = range.Start + 2 };
         _text.Add(text[0], escaped, formatting);
         (range, text) = (range with { Start = escaped.End }, text[1..]);
      }

      ReadCharactersAlong(range, text, formatting);
   }

   void ReadEmphasis(EmphasisInline emphasis, TextFormatting formatting)
   {
      var format = emphasis.DelimiterChar == '~' ? TextFormats.Strikethrough : emphasis.DelimiterCount == 2 ? TextFormats.Bold : TextFormats.Italic;
      var range = RangeOf(emphasis);
      _text.AddMarkup(range, range.BetweenDelimiters(ofLength: emphasis.DelimiterCount), new TextFormatting(format), () => ReadAll(emphasis, formatting.With(format)));
   }

   void ReadCode(CodeInline code, TextFormatting formatting)
   {
      var range = RangeOf(code);
      var content = range.BetweenDelimiters(ofLength: code.DelimiterCount);
      _text.AddMarkup(range, content, new TextFormatting(TextFormats.Code), () => ReadCharactersAlong(content, code.Content, formatting.With(TextFormats.Code)));
   }

   void ReadLink(LinkInline markdigLink, TextFormatting formatting)
   {
      var range = RangeOf(markdigLink);
      var content = new SourceRange(RangeOf(markdigLink.FirstChild!).Start, RangeOf(markdigLink.LastChild!).End);
      var link = new Link(TargetOf(markdigLink), opening: _markdown[range.Start..content.Start], closing: _markdown[content.End..range.End], DefinitionOf(markdigLink));

      _text.AddMarkup(range, content, new TextFormatting(TextFormats.None, link), () => ReadAll(markdigLink, formatting with { Link = link }));
      if(HasOnlyText(range)) AddDrawableLink(DrawableLinkOf(markdigLink, link), formatting);
   }

   ///<summary>Whether the link in <paramref name="range"/>, which has just been read, has text, and neither an image nor another link in it, such as <c>&lt;https://example.org></c>.</summary>
   bool HasOnlyText(SourceRange range) => !_text.HasAnObjectFrom(range.Start) && !string.IsNullOrWhiteSpace(_text.TextFrom(range.Start));

   ///<param name="markdigLink">The link, which has just been read.</param>
   ///<param name="link">What it was read as.</param>
   DrawableLink DrawableLinkOf(LinkInline markdigLink, Link link)
   {
      var markup = RangeOf(markdigLink);
      return new DrawableLink(link, _text.TextFrom(markup.Start), markup, MarkupOnOneLineOf(markdigLink)) { DefinitionRange = RangeOfTheDefinitionOf(markdigLink), Definition = link.Definition };
   }

   ///<summary>Tells that <paramref name="link"/>, whose text has just been read, is written in the text, and shows it in place of that text where the application draws it.</summary>
   void AddDrawableLink(DrawableLink link, TextFormatting formatting)
   {
      _text.AddObject(link);
      if(!IsForReading && Dialect.Objects.Include(link)) _text.PutInPlaceOfItsText(link, formatting); // In a text that is only read, the view decides that.
   }

   ///<summary>Where the link or the image leads.</summary>
   static string TargetOf(LinkInline link) => link.GetDynamicUrl?.Invoke() ?? link.Url ?? "";

   ///<summary>Where the markdown defines what <paramref name="link"/> leads to, when that's elsewhere. Null otherwise.</summary>
   SourceRange? RangeOfTheDefinitionOf(LinkInline link) => link.Reference is { Span.IsEmpty: false } reference ? new SourceRange(reference.Span.Start, Math.Min(reference.Span.End + 1, _markdown.Length)) : null;

   ///<summary>The markdown in <see cref="RangeOfTheDefinitionOf"/>.</summary>
   string? DefinitionOf(LinkInline link) => RangeOfTheDefinitionOf(link) is {} range ? _markdown[range.Start..range.End] : null;

   InlineImage ImageOf(LinkInline markdigImage)
   {
      var markup = RangeOf(markdigImage);
      return new InlineImage(TargetOf(markdigImage), DescriptionOf(markdigImage), markup, MarkupOnOneLineOf(markdigImage)) { DefinitionRange = RangeOfTheDefinitionOf(markdigImage), Definition = DefinitionOf(markdigImage) };
   }

   static string DescriptionOf(LinkInline markdigImage) => string.Concat(markdigImage.Descendants<Inline>().Select(AsPlainText));

   ///<summary>All of the markup of <paramref name="linkOrImage"/>, with a space for each line break in it, and for the backslash or the spaces that make a hard one of that.</summary>
   string MarkupOnOneLineOf(LinkInline linkOrImage)
   {
      var range = RangeOf(linkOrImage);
      if(_markdown.EndOfLineAt(range.Start) >= range.End) return _markdown[range.Start..range.End];

      var endsOfLinesAfterABackslash = linkOrImage.Descendants<LineBreakInline>().Where(it => it.IsBackslash).Select(it => _markdown.EndOfLineAt(RangeOf(it).Start)).ToHashSet();
      var text = "";
      var start = range.Start;
      for(var endOfLine = _markdown.EndOfLineAt(start); endOfLine < range.End; endOfLine = _markdown.EndOfLineAt(start))
      {
         text += _markdown[start..(endsOfLinesAfterABackslash.Contains(endOfLine) ? endOfLine - 1 : endOfLine)].TrimEnd(' ', '\t') + " ";
         start = _containers.StartOfTextOnTheLineAfter(_markdown, endOfLine);
      }

      return text + _markdown[start..range.End];
   }

   void ReadImage(InlineImage image, TextFormatting formatting)
   {
      _text.AddObject(image);

      if(IsForReading) AddAs(image.Description);
      else if(Dialect.Objects.Include(image)) AddAs(InlineObject.StandIn.ToString());
      else _text.AddSource(image.Markup, formatting with { IsShownAsSource = true });

      void AddAs(string shown)
      {
         foreach(var value in shown) _text.Add(value, image.Markup, formatting with { InlineObject = image });
      }
   }

   static string AsPlainText(Inline inline) => inline switch
   {
      LiteralInline literal => literal.Content.ToString(),
      CodeInline code => code.Content,
      HtmlEntityInline entity => entity.Transcoded.ToString(),
      AutolinkInline link => link.Url,
      DelimiterInline delimiter => delimiter.ToLiteral(),
      LineBreakInline => " ",
      _ => ""
   };

   void ReadAutolink(AutolinkInline autolink, TextFormatting formatting)
   {
      var range = RangeOf(autolink);
      var content = range.BetweenDelimiters(ofLength: 1);
      var target = autolink.IsEmail ? "mailto:" + autolink.Url : autolink.Url;
      var link = new Link(target, opening: "[", closing: $"]({target})"); // Written anew with another label, it has to be an ordinary link.

      _text.AddMarkup(range, content, new TextFormatting(TextFormats.None, link), () => ReadCharactersAlong(content, autolink.Url, formatting with { Link = link }));
      AddDrawableLink(new DrawableLink(link, autolink.Url, range, _markdown[range.Start..range.End]), formatting);
   }

   void ReadEntity(HtmlEntityInline entity, TextFormatting formatting)
   {
      foreach(var value in entity.Transcoded.ToString()) _text.Add(value, RangeOf(entity), formatting);
   }

   void ReadLineBreak(LineBreakInline lineBreak, TextFormatting formatting)
   {
      var endOfLine = _markdown.EndOfLineAt(RangeOf(lineBreak).Start);
      var startOfTheSpaces = _text.StartOfTheSpacesBefore(endOfLine); // Markdig leaves some spaces at the end of a line in the text, and others not.

      if(lineBreak.IsHard)
         _text.AddLineBreak(lineBreak.IsBackslash ? endOfLine - 1 : startOfTheSpaces, formatting);
      else
      {
         _text.AddSpacesBeforeTheEndOfTheLine(startOfTheSpaces);
         _text.AddLineBreak(endOfLine, formatting);
      }
   }

   ///<summary>Finds each char of <paramref name="text"/> in the markdown in <paramref name="range"/>. What there is between them is the backslashes of escaped chars, and, in code of several lines, the line breaks, which code shows as spaces.</summary>
   void ReadCharactersAlong(SourceRange range, string text, TextFormatting formatting)
   {
      var offset = text.StartsWith(' ', StringComparison.Ordinal) || text.StartsWith('\t', StringComparison.Ordinal) ? range.Start : _markdown.SkipSpaces(range.Start); // Markdig takes the spaces around the text of a cell away, but not from its range.
      foreach(var value in text)
      {
         var end = EndOf(value);
         _text.Add(value, new SourceRange(offset, end), formatting);
         offset = end;
      }

      int EndOf(char value)
      {
         if(!formatting.Has(TextFormats.Code)) return _markdown[offset] == value ? offset + 1 : offset + 2;

         var isALineBreak = value == ' ' && offset == _markdown.EndOfLineAt(offset);
         return isALineBreak ? _containers.StartOfTextOnTheLineAfter(_markdown, offset) : _markdown.IndexOf(value, offset, StringComparison.Ordinal) + 1;
      }
   }
}
