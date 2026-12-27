using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>Text to write as markdown, inside a block.</summary>
partial class FormattedText
{
   internal static readonly FormattedText Empty = new([]);

   internal FormattedText(IReadOnlyList<FormattedChar> chars) => Chars = chars;

   internal static FormattedText Typed(string text, TextFormatting formatting) => new([..text.Select(it => FormattedChar.Typed(it, formatting))]);

   ///<summary>Several chars may stand for the same markdown, such as those of an image's description. It is written once.</summary>
   internal static FormattedText Of(RenderedMarkdown rendered, RenderedBlock block)
   {
      if(block is AlertTitle) return Typed(block.Text.Value, TextFormatting.None); // A part of its markdown, such as NO of [!NOTE], isn't what is shown.

      var chars = block.Text.Chars;
      return new FormattedText([..chars.Select((it, index) => index > 0 && chars[index - 1].Source == it.Source ? FormattedChar.In(rendered, it) with { Markdown = "" } : FormattedChar.In(rendered, it))]);
   }

   ///<summary>The text that <paramref name="markdown"/> shows by itself, in a paragraph or in a cell, with the white space around it that isn't shown. Null when that isn't all that it shows, such as when it's a list.</summary>
   ///<param name="markdown">The markdown.</param>
   ///<param name="inACell">Whether it's in a cell of a table.</param>
   ///<param name="dialect">What it's read as.</param>
   internal static FormattedText? ShownBy(string markdown, bool inACell, MarkdownDialect dialect)
   {
      var (before, after) = inACell ? ("| ", " |\n|---|") : ("", "");
      var rendered = RenderedMarkdown.Of(before + markdown + after, dialect);
      if(rendered.Blocks is not [Paragraph or TableCell] || rendered.Blocks[0] is not { Containers.Count: 0, Text.Source: var shown } block) return null;

      return Typed(rendered.Source[before.Length..shown.Start], TextFormatting.None)
            .Followed(by: Of(rendered, block))
            .Followed(by: Typed(rendered.Source[shown.End..(before.Length + markdown.Length)], TextFormatting.None));
   }

   ///<summary>The text in <paramref name="range"/>, which must be in one block.</summary>
   internal static FormattedText In(RenderedRange range) => Of(range.Rendered, range.Start.Block)[range.Start.Index..range.End.Index];

   internal IReadOnlyList<FormattedChar> Chars { get; }

   ///<summary>The chars as a string.</summary>
   internal string Value => field ??= new([..Chars.Select(it => it.Value)]);

   internal int Length => Chars.Count;

   ///<summary>Whether there is nothing in it but white space, if anything.</summary>
   internal bool IsWhiteSpace => Chars.All(it => it.IsWhiteSpace);

   internal int LengthWithoutLineBreaksAtItsEnd => Value.TrimEnd('\n').Length;

   internal FormattedText this[Range range] => new([..Chars.Take(range)]);

   internal FormattedText Followed(FormattedText by) => new([..Chars, ..by.Chars]);

   internal FormattedText Select(Func<FormattedChar, FormattedChar> change) => new([..Chars.Select(change)]);
   FormattedText Select(Func<FormattedChar, int, FormattedChar> change) => new([..Chars.Select(change)]);

   internal FormattedText WithoutFormatting => Select(it => it.AsIfTyped(TextFormatting.None));
   internal FormattedText WithoutBold => Without(TextFormats.Bold);

   internal FormattedText With(TextFormats format) => Select(it => it.With(format));

   ///<summary>The text as it's formatted inside markup that gives <paramref name="formatting"/>.</summary>
   internal FormattedText Inside(TextFormatting formatting) => Select(it => it with { Formatting = it.With(formatting.Formats).Formatting with { Link = it.Formatting.Link ?? formatting.Link } });

   ///<summary>The text without <paramref name="format"/>. In what was code, what could be taken for markup is escaped.</summary>
   internal FormattedText Without(TextFormats format)
   {
      var text = Select(it => it.Without(format));
      var escaped = text.WithMarkupEscapedOutsidePaths;
      return Select((it, index) => (it.IsCode && format == TextFormats.Code ? escaped : text).Chars[index]);
   }

   ///<summary>The text as it would be had a person just typed it: without the escapes it was written with.</summary>
   internal FormattedText AsIfTyped => Select(it => it.AsIfTyped(it.Formatting));

   ///<summary>The text as <paramref name="block"/> shows it: markdown shows no white space at the start of a line, nor at either end of a cell, nor in a paragraph without anything else.</summary>
   internal FormattedText WithoutWhiteSpaceThatIsNotShownIn(RenderedBlock block) => block switch
   {
      TableCell => WithoutPlainSpacesAtItsStart.WithoutPlainSpacesAtItsEnd,
      Paragraph when Chars.All(it => it.Markdown is " " or "\t") => Empty,
      Paragraph or Heading => WithoutPlainSpacesAtTheStartOfItsLines,
      _ => this
   };

   internal FormattedText WithoutPlainSpacesAtItsStart => new([..Chars.SkipWhile(it => it.IsPlainSpace)]);
   FormattedText WithoutPlainSpacesAtItsEnd => new([..Chars.Reverse().SkipWhile(it => it.IsPlainSpace).Reverse()]);

   ///<summary>The label of a link isn't at the start of the line, even when it's the first that is shown there: its opening is.</summary>
   FormattedText WithoutPlainSpacesAtTheStartOfItsLines
   {
      get
      {
         var shown = new List<FormattedChar>();
         foreach(var formattedChar in Chars)
            if(!formattedChar.IsPlainSpace || formattedChar.Formatting.Link is not null || shown is [.., { IsLineBreak: false }]) shown.Add(formattedChar);

         return new FormattedText(shown);
      }
   }

   ///<summary>The text without the white space at its start and its end.</summary>
   internal FormattedText Trimmed => new([..Chars.SkipWhile(it => it.IsWhiteSpace).Reverse().SkipWhile(it => it.IsWhiteSpace).Reverse()]);

   ///<summary>What is before, between and after the chars that <paramref name="isASeparator"/> says are separators.</summary>
   internal IReadOnlyList<FormattedText> SplitAt(Func<FormattedChar, bool> isASeparator)
   {
      var parts = new List<FormattedText>();
      var start = 0;
      foreach(var (index, formattedChar) in Chars.Index())
         if(isASeparator(formattedChar))
         {
            parts.Add(this[start..index]);
            start = index + 1;
         }

      return [..parts, this[start..]];
   }

   ///<summary>The text without formatting, written as markdown.</summary>
   internal string MarkdownWithoutFormatting => string.Concat(Chars.Select(it => it.Markdown));

   ///<summary>Whether the text looks like <paramref name="other"/>. White space looks the same in bold and italic, so for it only the formats that show on it count: see <see cref="TextFormatting.LooksTheSameOnWhiteSpaceAs"/>. None shows on an image.</summary>
   internal bool LooksLike(RenderedText other) => Length == other.Length && Chars.Zip(other.Chars).All(it => LookAlike(it.First, it.Second));

   static bool LookAlike(FormattedChar one, RenderedChar other) => one.Value == other.Value && one switch
   {
      { IsWhiteSpace: true } => one.Formatting.LooksTheSameOnWhiteSpaceAs(other.Formatting),
      { IsAnImage: true } => one.Formatting.LooksTheSameOnAnImageAs(other.Formatting),
      _ => one.Formatting.LooksLike(other.Formatting)
   };
}
