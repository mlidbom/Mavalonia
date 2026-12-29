using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.SpellChecking;

///<summary>A word of a <see cref="CheckableText"/>, which starts at the char at <paramref name="Start"/>.</summary>
readonly record struct WordInText(int Start, string Text)
{
   ///<summary>The same word in <paramref name="block"/>, whose text it was found in.</summary>
   internal CheckableWord In(RenderedBlock block) => new(Text, new PartOfABlock(block, Start, Start + Text.Length));
}
