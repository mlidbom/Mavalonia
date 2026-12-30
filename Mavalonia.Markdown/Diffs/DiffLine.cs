using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Diffs;

///<param name="Kind">Whether the line was removed, was added, or is on both sides of the change.</param>
///<param name="Text">The line itself, without the sign before it.</param>
///<param name="Start">The index of the first char of <paramref name="Text"/> in the code that the diff was read from.</param>
readonly record struct DiffLine(DifferenceKind Kind, string Text, int Start)
{
   ///<summary>The index after that of the last char of <see cref="Text"/>.</summary>
   internal int End => Start + Text.Length;

   internal bool IsChanged => Kind != DifferenceKind.Unchanged;

   ///<summary>Whether the char at <paramref name="index"/> of the code is in the line, or is the sign before it or the line break after it. Only of a line that <see cref="IsChanged"/>, as others may have no sign.</summary>
   internal bool Contains(int index) => index >= Start - 1 && index <= End;
}
