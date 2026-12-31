using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.SpellChecking;

///<summary>A word of a markdown text whose spelling can be checked.</summary>
///<param name="Text">The word as it's shown, without any markup inside it, such as that of a word that is partly bold.</param>
///<param name="Part">Where it's shown.</param>
readonly record struct CheckableWord(string Text, PartOfABlock Part)
{
   ///<summary>The markdown that it's shown from, with any markup inside it.</summary>
   internal SourceRange Range => new(Part.Block.Text.Chars[Part.Start].Source.Start, Part.Block.Text.Chars[Part.End - 1].Source.End);

   ///<summary>Whether <paramref name="selected"/>, in what is rendered, is some or all of the word and nothing else, or, where nothing is selected, the caret is seen in the word or at either end of it.</summary>
   internal bool IsAt(RenderedRange selected) => Touches(selected.Start) && Touches(selected.End);

   bool Touches(RenderedPosition position) => position.Block == Part.Block && Part.Start <= position.Index && position.Index <= Part.End;

   ///<summary>Whether <paramref name="selected"/>, in the markdown, is some or all of the word and nothing else, or, where nothing is selected, the caret is in the word or at either end of it. Beyond any markup around the word, it isn't.</summary>
   internal bool IsAt(SourceRange selected) => Range.Touches(selected.Start) && Range.Touches(selected.End);
}
