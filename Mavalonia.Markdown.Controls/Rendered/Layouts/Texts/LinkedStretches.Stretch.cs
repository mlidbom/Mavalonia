namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

partial class LinkedStretches
{
   ///<summary>Chars of the text of a block that are shown as a link.</summary>
   ///<param name="Start">The index of the first of them.</param>
   ///<param name="End">The index of the char after the last of them.</param>
   ///<param name="Underline">How they are underlined.</param>
   internal readonly record struct Stretch(int Start, int End, LinkUnderline Underline)
   {
      ///<summary>What of it isn't covered by <paramref name="other"/>: itself, the part before or after <paramref name="other"/>, both, or nothing.</summary>
      internal IEnumerable<Stretch> Outside(Stretch other)
      {
         if(other.Start > Start) yield return this with { End = Math.Min(End, other.Start) };
         if(other.End < End) yield return this with { Start = Math.Max(Start, other.End) };
      }

      ///<summary>Whether <paramref name="next"/> starts where it ends, underlined as it is, so that the two are drawn as one.</summary>
      internal bool IsContinuedBy(Stretch next) => next.Start == End && next.Underline == Underline;
   }
}
