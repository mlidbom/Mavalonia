using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Writing;

///<summary>A char to write as markdown.</summary>
///<param name="Value">What is to be shown.</param>
///<param name="Formatting">How it is to look.</param>
///<param name="Markdown">What it is written as, formatting apart. In code, every char is written as it is, and an image as its markup everywhere.</param>
readonly partial record struct FormattedChar(char Value, TextFormatting Formatting, string Markdown)
{
   const string SpecialCharacters = @"\`*_~[]<>&|";

   internal static FormattedChar Typed(char value, TextFormatting formatting) => new(value, formatting, value.ToString());

   internal static FormattedChar In(RenderedMarkdown rendered, RenderedChar renderedChar) =>
      new(renderedChar.Value, renderedChar.Formatting, renderedChar.ShownImage?.MarkupOnOneLine ?? rendered.Source[renderedChar.Source.Start..renderedChar.Source.End]);

   ///<summary>Whether it's an image, which nothing but its markup shows.</summary>
   internal bool IsAnImage => Value == InlineImage.StandIn && Formatting.Image is not null;

   internal bool IsWhiteSpace => char.IsWhiteSpace(Value);
   internal bool IsLineBreak => Value == '\n';

   ///<summary>Whether it's a space or a tab that is not code, and is written as it is, not as an entity such as <c>&amp;#32;</c>. Markdown doesn't show one everywhere.<br/>
   /// It does show one in the label of a link, even when that is the first or the last that is shown of a line or a cell: what is at the edge there is the link's markup.</summary>
   internal bool IsPlainSpace => Markdown is " " or "\t" && !IsCode && Formatting.Link is null;

   internal bool IsCode => Formatting.Has(TextFormats.Code);

   ///<summary>Whether bold and the like are seen on it: not on white space, nor on an image.</summary>
   internal bool ShowsItsFormats => !IsWhiteSpace && !IsAnImage;

   ///<summary>The char with <paramref name="format"/> too. An image isn't given any: none shows on it, and as code it would be its markup.</summary>
   internal FormattedChar With(TextFormats format) => IsAnImage ? this : this with { Formatting = Formatting.With(format) };

   internal FormattedChar Without(TextFormats format) => this with { Formatting = Formatting.Without(format), Markdown = IsCode && format == TextFormats.Code ? Value.ToString() : Markdown };

   ///<summary>The char, written as it is shown.</summary>
   internal FormattedChar WrittenAsItIs => IsAnImage ? this : this with { Markdown = Value.ToString() };

   ///<summary>The char, formatted as <paramref name="formatting"/> says, as if a person had just typed it. An image stays the image that it is.</summary>
   internal FormattedChar AsIfTyped(TextFormatting formatting) => IsAnImage ? this with { Formatting = formatting with { Image = Formatting.Image } } : Typed(Value, formatting);

   ///<summary>The char, escaped if it could be taken for markup inside a block.</summary>
   internal FormattedChar WrittenEscaped => IsAnImage ? WithItsPipesEscaped : SpecialCharacters.Contains(Value, StringComparison.Ordinal) ? this with { Markdown = @"\" + Value } : this;

   ///<summary>The char, escaped whatever it is, as far as markdown lets it be.</summary>
   internal FormattedChar WrittenEscapedIfPunctuation => IsAnImage ? WithItsPipesEscaped : IsPunctuationThatCanBeEscaped ? this with { Markdown = @"\" + Value } : this;

   ///<summary>The image, with the pipes in its markup escaped, which would otherwise end the cell of a table that it's in.</summary>
   internal FormattedChar WithItsPipesEscaped => this with { Markdown = PipeThatIsNotEscaped().Replace(Markdown, @"\|") };

   [GeneratedRegex(@"(?<!\\)\|")]
   private static partial Regex PipeThatIsNotEscaped();

   internal bool IsBackslashLineBreak => IsLineBreak && Markdown.StartsWith('\\', StringComparison.Ordinal);

   ///<summary>The line break, written with a backslash before it, so that it's one also on a line with nothing else on it.</summary>
   internal FormattedChar WrittenAsAHardLineBreak => IsBackslashLineBreak ? this : this with { Markdown = @"\" + Markdown.TrimStart(' ', '\t') };

   ///<summary>The line break, without the backslash or the spaces that make a hard one of it.</summary>
   internal FormattedChar WrittenAsASoftLineBreak => this with { Markdown = Markdown.TrimStart('\\', ' ', '\t') };

   ///<summary>Whether a backslash before it, outside code and a <see cref="PathOnWindows"/>, is an escape, and isn't shown.</summary>
   internal bool IsPunctuationThatCanBeEscaped => char.IsAscii(Value) && (char.IsPunctuation(Value) || char.IsSymbol(Value));

   internal bool IsEscaped => Markdown.Length == 2 && Markdown[0] == '\\' && Markdown[1] == Value;
}
